using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
// Aliased on purpose: UnityEngine.UIElements also defines Image and Slider, which would clash with uGUI.
using VisualElement = UnityEngine.UIElements.VisualElement;

namespace RG.Tweening
{
    /// <summary>
    /// Single driver of every RTween animation. One instance lives for the whole session
    /// (it is created on demand and marked <c>DontDestroyOnLoad</c>).
    /// </summary>
    /// <remarks>
    /// The engine keeps a dictionary of pooled <see cref="TweenData"/> states and updates them from
    /// Update/LateUpdate/FixedUpdate depending on each tween's <see cref="UpdateType"/>. The per-frame loop
    /// allocates nothing: it uses the struct enumerator of the dictionary, reusable buffers and deferred
    /// callbacks.
    /// </remarks>
    internal class TweenEngine : MonoBehaviour
    {
        const int MAX_TWEENS_WARNING = 200;
        const int MAX_TWEENS_CRITICAL = 500;
        const float LEAK_CHECK_INTERVAL = 5f;
        const float LEAK_THRESHOLD_SECONDS = 300f;

        static TweenEngine instance;

        public static TweenEngine Instance
        {
            get
            {
                if (instance != null) return instance;

                instance = FindAnyObjectByType<TweenEngine>();
                if (instance == null)
                {
                    GameObject go = new GameObject("[RTween Engine]");
                    instance = go.AddComponent<TweenEngine>();
                    DontDestroyOnLoad(go);
                }

                return instance;
            }
        }

        /// <summary>The live engine, or <c>null</c> when no animation has been created yet. Never creates one.</summary>
        internal static TweenEngine ExistingInstance => instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
        }

        readonly Dictionary<int, TweenData> activeTweens = new Dictionary<int, TweenData>(256);
        readonly List<int> toRemove = new List<int>(64);
        readonly List<int> removalBuffer = new List<int>(64);
        readonly List<Action> pendingCallbacks = new List<Action>(64);

        int nextId = 1;
        int maxActiveTweens;
        bool isProcessing;
        bool hasShownWarning;
        bool hasShownCritical;
        bool hasShownInfiniteSequenceWarning;
        bool hasShownManualTickWarning;
        float lastLeakCheckTime;
        bool isGloballyPaused;
        bool suppressCallbacks;
        long totalCreated;
        long totalCompleted;

        // ==================================================================== diagnostics

        public int ActiveTweenCount => activeTweens.Count;
        public int MaxActiveTweens => maxActiveTweens;
        public int PooledTweenCount => TweenDataPool.Count;

        /// <summary>True between <see cref="PauseAll"/> and the next <see cref="ResumeAll"/>.</summary>
        public bool IsPaused => isGloballyPaused;

        /// <summary>Number of animations created since the engine was loaded. Diagnostic counter, never reset.</summary>
        public long TotalCreated => totalCreated;

        /// <summary>Number of animations that ran to completion (kills are not counted). Diagnostic counter, never reset.</summary>
        public long TotalCompleted => totalCompleted;

        public int PausedTweenCount
        {
            get
            {
                int count = 0;
                foreach (KeyValuePair<int, TweenData> pair in activeTweens)
                {
                    if (pair.Value.isPaused) count++;
                }
                return count;
            }
        }

        public void FillDiagnostics(List<RTweenInfo> results)
        {
            if (results == null) return;

            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                TweenData data = pair.Value;
                results.Add(new RTweenInfo
                {
                    Handle = new TweenHandle { id = pair.Key, engine = this },
                    Id = pair.Key,
                    Type = data.type.ToString(),
                    Target = data.unityTarget,
                    Duration = data.duration,
                    Elapsed = data.elapsedTotal,
                    Delay = data.delay,
                    TotalDuration = data.TotalDuration,
                    Progress = GetProgress(pair.Key),
                    InterpolationFactor = GetInterpolationFactor(pair.Key),
                    Ease = data.customEaseCurve != null ? EaseType.Linear : data.ease,
                    RepeatCount = data.repeatCount,
                    CycleIndex = GetCycleIndex(data),
                    RepeatType = data.repeatType,
                    IsPaused = data.isPaused,
                    IsInSequence = data.isInSequence,
                    UpdateType = data.updateType,
                    TimeScale = data.timeScale,
                    UseUnscaledTime = data.useUnscaledTime
                });
            }
        }

        // ==================================================================== lifecycle

        void OnDestroy()
        {
            if (instance == this) instance = null;
            KillAll();
        }

        void Update()
        {
            if (RTweenConfig.ManualUpdate) return;

            ProcessTweens(Time.deltaTime, Time.unscaledDeltaTime, UpdateType.Update);

            if (Time.unscaledTime - lastLeakCheckTime > LEAK_CHECK_INTERVAL)
            {
                lastLeakCheckTime = Time.unscaledTime;
                CheckForSuspiciousTweens();
            }
        }

        void LateUpdate()
        {
            if (RTweenConfig.ManualUpdate) return;

            ProcessTweens(Time.deltaTime, Time.unscaledDeltaTime, UpdateType.LateUpdate);
        }

        void FixedUpdate()
        {
            if (RTweenConfig.ManualUpdate) return;

            ProcessTweens(Time.fixedDeltaTime, Time.fixedUnscaledDeltaTime, UpdateType.FixedUpdate);
        }

        // ==================================================================== manual stepping

        /// <summary>
        /// Advances one frame in the same order Unity would: FixedUpdate, Update, then LateUpdate.
        /// </summary>
        /// <remarks>
        /// Each pass only touches tweens whose <see cref="UpdateType"/> matches, so a tween is advanced exactly
        /// once per call no matter how many phases it spans.
        /// </remarks>
        public void TickAll(float deltaTime, float unscaledDeltaTime)
        {
            ProcessTweens(deltaTime, unscaledDeltaTime, UpdateType.FixedUpdate);
            ProcessTweens(deltaTime, unscaledDeltaTime, UpdateType.Update);
            ProcessTweens(deltaTime, unscaledDeltaTime, UpdateType.LateUpdate);
        }

        /// <summary>Advances the tweens of a single phase.</summary>
        public void Tick(UpdateType phase, float deltaTime, float unscaledDeltaTime)
        {
            ProcessTweens(deltaTime, unscaledDeltaTime, phase);
        }

        /// <summary>Warns once that manual ticking is fighting the automatic player loop.</summary>
        public void WarnManualTickWhileAutomatic()
        {
            if (hasShownManualTickWarning) return;

            hasShownManualTickWarning = true;
            Debug.LogWarning("RTween: RTween.Tick() was called while RTweenConfig.ManualUpdate is false. " +
                             "Tweens would advance twice per frame - enable RTweenConfig.ManualUpdate to drive time yourself.");
        }

        /// <summary>Re-arms the one-time warning. Called whenever the update mode changes.</summary>
        internal void ResetManualTickWarning()
        {
            hasShownManualTickWarning = false;
        }

        // ==================================================================== creation

        /// <summary>Base of every <c>CreateXxx</c> method: validates the target and grabs a pooled state.</summary>
        /// <param name="targetCanBeNull">Animations that carry their own values (custom tweens, delays) may have no target.</param>
        TweenData Begin(object target, TweenType type, float duration, bool targetCanBeNull = false)
        {
            if (!CheckTweenLimit()) return null;

            if (target == null && !targetCanBeNull)
            {
                Debug.LogError($"RTween: cannot start a {type} tween because the target is null.");
                return null;
            }

            if (target is UnityEngine.Object destroyedTarget && destroyedTarget == null)
            {
                Debug.LogError($"RTween: cannot start a {type} tween because the target has been destroyed.");
                return null;
            }

            if (duration <= 0f && type != TweenType.DelayedCall && RTweenConfig.WarnOnZeroDuration)
            {
                Debug.LogWarning($"RTween: {type} was created with a duration of {duration}. Zero and negative durations complete on the next update. Use RTween.DelayedCall() for delays.");
            }

            TweenData data = TweenDataPool.Get();
            data.target = target;
            data.type = type;
            data.duration = duration > 0f ? duration : 0f;
            data.creationTime = Time.unscaledTime;

            if (target is UnityEngine.Object targetObject)
            {
                data.unityTarget = targetObject;
                data.isUnityObject = true;
            }

            return data;
        }

        TweenHandle Register(TweenData data)
        {
            int id = nextId++;
            if (nextId <= 0) nextId = 1;

            data.sequenceId = -1;
            activeTweens[id] = data;
            totalCreated++;

            if (activeTweens.Count > maxActiveTweens) maxActiveTweens = activeTweens.Count;

            return new TweenHandle { id = id, engine = this };
        }

        // ---------------------------------------------------------------- current value readers

        static Vector3 GetCurrentVector3(object target, TweenType type)
        {
            Transform transform = target as Transform;
            switch (type)
            {
                case TweenType.Move:
                case TweenType.Jump:
                    return transform != null ? transform.position : Vector3.zero;
                case TweenType.LocalMove:
                    return transform != null ? transform.localPosition : Vector3.zero;
                case TweenType.Scale:
                    return transform != null ? transform.localScale : Vector3.zero;
                case TweenType.EulerRotation:
                    return transform != null ? transform.eulerAngles : Vector3.zero;
                case TweenType.LocalEulerRotation:
                    return transform != null ? transform.localEulerAngles : Vector3.zero;
                case TweenType.UIElementScale:
                    return VisualElementStyling.GetScale(target as VisualElement);
                default:
                    return Vector3.zero;
            }
        }

        static Vector2 GetCurrentVector2(object target, TweenType type)
        {
            switch (type)
            {
                case TweenType.ScrollRectNormalizedPosition:
                    {
                        ScrollRect scrollRect = target as ScrollRect;
                        if (scrollRect == null || scrollRect.content == null) return Vector2.zero;
                        return scrollRect.normalizedPosition;
                    }
                case TweenType.UIElementTranslation:
                    return VisualElementStyling.GetTranslate(target as VisualElement);
                case TweenType.UIElementSize:
                    return VisualElementStyling.GetSize(target as VisualElement);
                case TweenType.UIElementPosition:
                    return VisualElementStyling.GetPosition(target as VisualElement);
            }

            RectTransform rect = target as RectTransform;
            if (rect == null) return Vector2.zero;

            switch (type)
            {
                case TweenType.UIMove: return rect.anchoredPosition;
                case TweenType.SizeDelta: return rect.sizeDelta;
                case TweenType.UIOffsetMin: return rect.offsetMin;
                case TweenType.UIOffsetMax: return rect.offsetMax;
                case TweenType.UIPivot: return rect.pivot;
                default: return Vector2.zero;
            }
        }

        static float GetCurrentFloat(object target, TweenType type)
        {
            Transform transform = target as Transform;
            switch (type)
            {
                case TweenType.MoveX: return transform != null ? transform.position.x : 0f;
                case TweenType.MoveY: return transform != null ? transform.position.y : 0f;
                case TweenType.MoveZ: return transform != null ? transform.position.z : 0f;
                case TweenType.LocalMoveX: return transform != null ? transform.localPosition.x : 0f;
                case TweenType.LocalMoveY: return transform != null ? transform.localPosition.y : 0f;
                case TweenType.LocalMoveZ: return transform != null ? transform.localPosition.z : 0f;
                case TweenType.ScaleX: return transform != null ? transform.localScale.x : 0f;
                case TweenType.ScaleY: return transform != null ? transform.localScale.y : 0f;
                case TweenType.ScaleZ: return transform != null ? transform.localScale.z : 0f;
                case TweenType.MaterialAlpha:
                    {
                        Material material = target as Material;
                        return material != null ? material.color.a : 0f;
                    }
                case TweenType.SpriteAlpha:
                    {
                        SpriteRenderer sprite = target as SpriteRenderer;
                        return sprite != null ? sprite.color.a : 0f;
                    }
                case TweenType.ImageAlpha:
                case TweenType.ImageFillAmount:
                    {
                        Image image = target as Image;
                        if (image == null) return 0f;
                        return type == TweenType.ImageFillAmount ? image.fillAmount : image.color.a;
                    }
                case TweenType.TextAlpha:
                    {
                        Text text = target as Text;
                        return text != null ? text.color.a : 0f;
                    }
                case TweenType.TMPAlpha:
                    {
                        TMP_Text tmp = target as TMP_Text;
                        return tmp != null ? tmp.color.a : 0f;
                    }
                case TweenType.TMPFontSize:
                    {
                        TMP_Text tmp = target as TMP_Text;
                        return tmp != null ? tmp.fontSize : 0f;
                    }
                case TweenType.CanvasAlpha:
                    {
                        CanvasGroup canvasGroup = target as CanvasGroup;
                        return canvasGroup != null ? canvasGroup.alpha : 0f;
                    }
                case TweenType.UIMoveX:
                case TweenType.UIMoveY:
                    {
                        RectTransform rect = target as RectTransform;
                        if (rect == null) return 0f;
                        return type == TweenType.UIMoveX ? rect.anchoredPosition.x : rect.anchoredPosition.y;
                    }
                case TweenType.SizeDeltaX:
                case TweenType.SizeDeltaY:
                    {
                        RectTransform rect = target as RectTransform;
                        if (rect == null) return 0f;
                        return type == TweenType.SizeDeltaX ? rect.sizeDelta.x : rect.sizeDelta.y;
                    }
                case TweenType.SliderValue:
                    {
                        Slider slider = target as Slider;
                        return slider != null ? slider.value : 0f;
                    }
                case TweenType.CameraFOV:
                    {
                        Camera camera = target as Camera;
                        return camera != null ? camera.fieldOfView : 0f;
                    }
                case TweenType.CameraOrthoSize:
                    {
                        Camera camera = target as Camera;
                        return camera != null ? camera.orthographicSize : 0f;
                    }
                case TweenType.AudioVolume:
                    {
                        AudioSource audio = target as AudioSource;
                        return audio != null ? audio.volume : 0f;
                    }
                case TweenType.AudioPitch:
                    {
                        AudioSource audio = target as AudioSource;
                        return audio != null ? audio.pitch : 1f;
                    }
                case TweenType.LightIntensity:
                    {
                        Light light = target as Light;
                        return light != null ? light.intensity : 0f;
                    }
                case TweenType.UIElementOpacity:
                    return VisualElementStyling.GetOpacity(target as VisualElement);
                case TweenType.UIElementRotation:
                    return VisualElementStyling.GetRotation(target as VisualElement);
                default: return 0f;
            }
        }

        static Color GetCurrentColor(object target, TweenType type)
        {
            switch (type)
            {
                case TweenType.MaterialColor:
                    {
                        Material material = target as Material;
                        return material != null ? material.color : Color.white;
                    }
                case TweenType.SpriteColor:
                    {
                        SpriteRenderer sprite = target as SpriteRenderer;
                        return sprite != null ? sprite.color : Color.white;
                    }
                case TweenType.ImageColor:
                    {
                        Image image = target as Image;
                        return image != null ? image.color : Color.white;
                    }
                case TweenType.TextColor:
                    {
                        Text text = target as Text;
                        return text != null ? text.color : Color.white;
                    }
                case TweenType.TMPColor:
                    {
                        TMP_Text tmp = target as TMP_Text;
                        return tmp != null ? tmp.color : Color.white;
                    }
                case TweenType.LightColor:
                    {
                        Light light = target as Light;
                        return light != null ? light.color : Color.white;
                    }
                case TweenType.UIElementColor:
                    return VisualElementStyling.GetColor(target as VisualElement);
                case TweenType.UIElementBackgroundColor:
                    return VisualElementStyling.GetBackgroundColor(target as VisualElement);
                default: return Color.white;
            }
        }

        static Quaternion GetCurrentQuaternion(object target, TweenType type)
        {
            Transform transform = target as Transform;
            if (transform == null) return Quaternion.identity;

            switch (type)
            {
                case TweenType.Rotation: return transform.rotation;
                case TweenType.LocalRotation: return transform.localRotation;
                default: return Quaternion.identity;
            }
        }

        static int GetCurrentInt(object target, TweenType type)
        {
            switch (type)
            {
                case TweenType.TMPMaxVisibleCharacters:
                    {
                        TMP_Text tmp = target as TMP_Text;
                        return tmp != null ? tmp.maxVisibleCharacters : 0;
                    }
                default: return 0;
            }
        }

        public TweenHandle CreateVector3(object target, TweenType type, Vector3 endValue, float duration, bool hasStartValue = false, Vector3 startValue = default)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endVector3 = endValue;
            data.startVector3 = hasStartValue ? startValue : GetCurrentVector3(target, type);
            return Register(data);
        }

        public TweenHandle CreateVector2(object target, TweenType type, Vector2 endValue, float duration, bool hasStartValue = false, Vector2 startValue = default)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endVector2 = endValue;
            data.startVector2 = hasStartValue ? startValue : GetCurrentVector2(target, type);
            return Register(data);
        }

        public TweenHandle CreateVector4(object target, TweenType type, Vector4 endValue, float duration, bool hasStartValue = false, Vector4 startValue = default)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endVector4 = endValue;
            data.startVector4 = startValue;
            return Register(data);
        }

        public TweenHandle CreateFloat(object target, TweenType type, float endValue, float duration, bool hasStartValue = false, float startValue = 0f)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endFloat = endValue;
            data.startFloat = hasStartValue ? startValue : GetCurrentFloat(target, type);
            return Register(data);
        }

        public TweenHandle CreateInt(object target, TweenType type, int endValue, float duration, bool hasStartValue = false, int startValue = 0)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endInt = endValue;
            data.startInt = hasStartValue ? startValue : GetCurrentInt(target, type);
            return Register(data);
        }

        public TweenHandle CreateColor(object target, TweenType type, Color endValue, float duration, bool hasStartValue = false, Color startValue = default)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endColor = endValue;
            data.startColor = hasStartValue ? startValue : GetCurrentColor(target, type);
            return Register(data);
        }

        public TweenHandle CreateQuaternion(object target, TweenType type, Quaternion endValue, float duration, bool hasStartValue = false, Quaternion startValue = default)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endQuaternion = endValue.normalized;
            data.startQuaternion = hasStartValue ? startValue.normalized : GetCurrentQuaternion(target, type);
            return Register(data);
        }

        public TweenHandle CreateRect(object target, TweenType type, Rect endValue, float duration, bool hasStartValue = false, Rect startValue = default)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endRect = endValue;
            data.startRect = startValue;
            return Register(data);
        }

        public TweenHandle CreateJump(Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool hasStartValue = false, Vector3 startValue = default)
        {
            TweenData data = Begin(target, TweenType.Jump, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.endVector3 = endValue;
            data.startVector3 = hasStartValue ? startValue : target.position;
            data.jumpPower = jumpPower;
            data.numJumps = numJumps < 1 ? 1 : numJumps;
            return Register(data);
        }

        public TweenHandle CreateDelayedCall(float delay, Action callback, object target = null)
        {
            TweenData data = Begin(target, TweenType.DelayedCall, delay, targetCanBeNull: true);
            if (data == null) return default;

            data.onComplete = callback;
            return Register(data);
        }

        public TweenHandle CreateCustomFloat(float start, float end, float duration, Action<float> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomValue, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startFloat = start;
            data.endFloat = end;
            data.floatCallback = onUpdate;
            return Register(data);
        }

        public TweenHandle CreateCustomVector2(Vector2 start, Vector2 end, float duration, Action<Vector2> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomVector2, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startVector2 = start;
            data.endVector2 = end;
            data.vector2Callback = onUpdate;
            return Register(data);
        }

        public TweenHandle CreateCustomVector3(Vector3 start, Vector3 end, float duration, Action<Vector3> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomVector3, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startVector3 = start;
            data.endVector3 = end;
            data.vector3Callback = onUpdate;
            return Register(data);
        }

        public TweenHandle CreateCustomVector4(Vector4 start, Vector4 end, float duration, Action<Vector4> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomVector4, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startVector4 = start;
            data.endVector4 = end;
            data.vector4Callback = onUpdate;
            return Register(data);
        }

        public TweenHandle CreateCustomColor(Color start, Color end, float duration, Action<Color> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomColor, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startColor = start;
            data.endColor = end;
            data.colorCallback = onUpdate;
            return Register(data);
        }

        public TweenHandle CreateCustomQuaternion(Quaternion start, Quaternion end, float duration, Action<Quaternion> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomQuaternion, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startQuaternion = start.normalized;
            data.endQuaternion = end.normalized;
            data.quaternionCallback = onUpdate;
            return Register(data);
        }

        public TweenHandle CreateCustomRect(Rect start, Rect end, float duration, Action<Rect> onUpdate, object target = null)
        {
            TweenData data = Begin(target, TweenType.CustomRect, duration, targetCanBeNull: true);
            if (data == null) return default;

            data.hasStartValue = true;
            data.startRect = start;
            data.endRect = end;
            data.rectCallback = onUpdate;
            return Register(data);
        }

        // ==================================================================== material property blocks

        public TweenHandle CreateMaterialPropertyFloat(Renderer target, string propertyName, float endValue, float duration, bool hasStartValue = false, float startValue = 0f)
        {
            TweenData data = BeginMaterialProperty(target, propertyName, MaterialPropertyValueType.Float, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.propEndFloat = endValue;
            data.propStartFloat = hasStartValue ? startValue : GetPropertyFloat(data);
            return Register(data);
        }

        public TweenHandle CreateMaterialPropertyColor(Renderer target, string propertyName, Color endValue, float duration, bool hasStartValue = false, Color startValue = default)
        {
            TweenData data = BeginMaterialProperty(target, propertyName, MaterialPropertyValueType.Color, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.propEndColor = endValue;
            data.propStartColor = hasStartValue ? startValue : GetPropertyColor(data);
            return Register(data);
        }

        public TweenHandle CreateMaterialPropertyVector(Renderer target, string propertyName, Vector4 endValue, float duration, bool hasStartValue = false, Vector4 startValue = default)
        {
            TweenData data = BeginMaterialProperty(target, propertyName, MaterialPropertyValueType.Vector, duration);
            if (data == null) return default;

            data.hasStartValue = hasStartValue;
            data.propEndVector = endValue;
            data.propStartVector = hasStartValue ? startValue : GetPropertyVector(data);
            return Register(data);
        }

        TweenData BeginMaterialProperty(Renderer target, string propertyName, MaterialPropertyValueType valueType, float duration)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                Debug.LogError("RTween: material property name must not be null or empty.");
                return null;
            }

            TweenData data = Begin(target, valueType == MaterialPropertyValueType.Float
                ? TweenType.MaterialPropertyFloat
                : valueType == MaterialPropertyValueType.Color
                    ? TweenType.MaterialPropertyColor
                    : TweenType.MaterialPropertyVector, duration);
            if (data == null) return null;

            data.propertyRenderer = target;
            data.propertyId = Shader.PropertyToID(propertyName);
            data.propertyValueType = valueType;
            if (data.propertyBlock == null) data.propertyBlock = new MaterialPropertyBlock();
            target.GetPropertyBlock(data.propertyBlock);
            return data;
        }

        float GetPropertyFloat(TweenData data)
        {
            if (data.propertyBlock.isEmpty) return ReadMaterialFloat(data);
            return data.propertyBlock.GetFloat(data.propertyId);
        }

        Color GetPropertyColor(TweenData data)
        {
            if (data.propertyBlock.isEmpty) return ReadMaterialColor(data);
            return data.propertyBlock.GetColor(data.propertyId);
        }

        Vector4 GetPropertyVector(TweenData data)
        {
            if (data.propertyBlock.isEmpty) return ReadMaterialVector(data);
            return data.propertyBlock.GetVector(data.propertyId);
        }

        float ReadMaterialFloat(TweenData data)
        {
            Material material = GetSharedMaterial(data);
            return material != null && material.HasProperty(data.propertyId) ? material.GetFloat(data.propertyId) : 0f;
        }

        Color ReadMaterialColor(TweenData data)
        {
            Material material = GetSharedMaterial(data);
            return material != null && material.HasProperty(data.propertyId) ? material.GetColor(data.propertyId) : Color.white;
        }

        Vector4 ReadMaterialVector(TweenData data)
        {
            Material material = GetSharedMaterial(data);
            return material != null && material.HasProperty(data.propertyId) ? material.GetVector(data.propertyId) : Vector4.zero;
        }

        static Material GetSharedMaterial(TweenData data)
        {
            Renderer renderer = data.propertyRenderer;
            if (renderer == null) return null;
            return renderer.sharedMaterial;
        }

        // ==================================================================== effects

        public TweenHandle CreateShake(TweenType type, object target, Vector3 strength, float duration, float frequency,
                                       float randomness, bool enableFalloff, EaseType easeBetweenShakes, EaseType falloffEase,
                                       bool useUnscaledTime)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.ease = EaseType.Linear;
            data.shakeStrength = strength;
            data.shakeFrequency = frequency;
            data.shakeRandomness = Mathf.Clamp01(randomness);
            data.shakeFalloff = enableFalloff;
            data.shakeEaseBetween = easeBetweenShakes;
            data.shakeFalloffEase = falloffEase;
            data.shakeSeed = GenerateSeed();
            data.useUnscaledTime = useUnscaledTime;
            CaptureEffectBase(data, target, type);
            return Register(data);
        }

        public TweenHandle CreatePunch(TweenType type, object target, Vector3 punch, float duration, float frequency,
                                       float elasticity, bool useUnscaledTime)
        {
            TweenData data = Begin(target, type, duration);
            if (data == null) return default;

            data.ease = EaseType.Linear;
            data.shakeStrength = punch;
            data.shakeFrequency = frequency;
            data.punchElasticity = elasticity <= 0f ? 1f : elasticity;
            data.useUnscaledTime = useUnscaledTime;
            CaptureEffectBase(data, target, type);
            return Register(data);
        }

        void CaptureEffectBase(TweenData data, object target, TweenType type)
        {
            switch (type)
            {
                case TweenType.ShakePosition:
                case TweenType.ShakeLocalPosition:
                case TweenType.ShakeScale:
                case TweenType.PunchPosition:
                case TweenType.PunchLocalPosition:
                case TweenType.PunchScale:
                    {
                        Transform transform = target as Transform;
                        if (transform != null)
                        {
                            data.shakeBaseVector3 = type == TweenType.ShakePosition || type == TweenType.PunchPosition
                                ? transform.position
                                : type == TweenType.ShakeScale || type == TweenType.PunchScale
                                    ? transform.localScale
                                    : transform.localPosition;
                        }
                        break;
                    }
                case TweenType.ShakeRotation:
                case TweenType.PunchRotation:
                    {
                        Transform transform = target as Transform;
                        if (transform != null) data.shakeBaseQuaternion = transform.rotation;
                        break;
                    }
                case TweenType.ShakeLocalRotation:
                case TweenType.PunchLocalRotation:
                    {
                        Transform transform = target as Transform;
                        if (transform != null) data.shakeBaseQuaternion = transform.localRotation;
                        break;
                    }
                case TweenType.ShakeUIPosition:
                case TweenType.PunchUIPosition:
                    {
                        RectTransform rect = target as RectTransform;
                        if (rect != null) data.shakeBaseVector2 = rect.anchoredPosition;
                        break;
                    }
                case TweenType.ShakeUIElementPosition:
                case TweenType.PunchUIElementPosition:
                    data.shakeBaseVector2 = VisualElementStyling.GetTranslate(target as VisualElement);
                    break;
            }
        }

        static int GenerateSeed()
        {
            return UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        }

        // ==================================================================== sequences

        public TweenHandle CreateSequence(TweenSequence sequence, float totalDuration)
        {
            if (!CheckTweenLimit()) return default;

            TweenData data = TweenDataPool.Get();
            data.type = TweenType.Sequence;
            data.isSequence = true;
            data.duration = totalDuration > 0f ? totalDuration : 0f;
            data.ease = EaseType.Linear;
            data.creationTime = Time.unscaledTime;

            List<TweenSequence.SequenceItem> items = SequenceItemListPool.Get();
            List<TweenSequence.SequenceItem> source = sequence.items;
            for (int i = 0; i < source.Count; i++)
            {
                TweenSequence.SequenceItem item = source[i];
                item.hasStarted = false;
                item.hasFired = false;
                items.Add(item);
            }

            data.sequenceItems = items;
            TweenHandle handle = Register(data);

            for (int i = 0; i < items.Count; i++)
            {
                TweenSequence.SequenceItem item = items[i];
                if (item.type == TweenSequence.SequenceType.Callback) continue;

                AttachChild(item.handle, handle.id);

                float itemEnd = item.startTime + item.duration;
                if (itemEnd > data.duration) data.duration = itemEnd;
            }

            return handle;
        }

        /// <summary>Marks a child tween as owned by a sequence so it is driven by the sequence timeline.</summary>
        public void AttachChild(TweenHandle child, int sequenceId)
        {
            if (child.engine != this) return;
            if (!activeTweens.TryGetValue(child.id, out TweenData data)) return;

            data.isInSequence = true;
            data.sequenceId = sequenceId;
            data.elapsedTotal = 0f;
            data.isStarted = false;
            data.completeFired = false;
        }

        void DriveSequence(TweenData data, float time)
        {
            List<TweenSequence.SequenceItem> items = data.sequenceItems;
            if (items == null || items.Count == 0) return;
            if (time < data.delay) return;

            if (!data.isStarted)
            {
                data.isStarted = true;
                Enqueue(data.onStart);
            }

            float oneCycle = data.duration;
            int totalCycles = data.TotalCycles;
            float active = time - data.delay;

            int cycleIndex = 0;
            float localTime;
            if (oneCycle <= 0f)
            {
                localTime = 0f;
            }
            else
            {
                long cycle = (long)(active / oneCycle);
                if (cycle < 0) cycle = 0;
                if (cycle > totalCycles - 1) cycle = totalCycles - 1;
                cycleIndex = (int)cycle;
                localTime = active - cycleIndex * oneCycle;
            }

            if ((data.repeatType == RepeatType.Yoyo || data.repeatType == RepeatType.Rewind) && (cycleIndex & 1) == 1)
            {
                localTime = oneCycle - localTime;
            }

            if (oneCycle > 0f && (data.customEaseCurve != null || data.ease != EaseType.Linear))
            {
                localTime = EvaluateEase(data, Mathf.Clamp01(localTime / oneCycle)) * oneCycle;
            }

            int increment = data.repeatType == RepeatType.Incremental ? cycleIndex : 0;

            for (int i = 0; i < items.Count; i++)
            {
                TweenSequence.SequenceItem item = items[i];
                float itemTime = localTime - item.startTime;

                if (itemTime < 0f)
                {
                    if (item.hasStarted || item.hasFired || cycleIndex > 0)
                    {
                        if (item.type != TweenSequence.SequenceType.Callback)
                        {
                            DriveChild(item.handle, 0f, increment);
                        }

                        item.hasStarted = false;
                        item.hasFired = false;
                        items[i] = item;
                    }
                    continue;
                }

                if (item.type == TweenSequence.SequenceType.Callback)
                {
                    if (!item.hasFired)
                    {
                        // A preview must not consume the step: leaving hasFired false lets it fire for real later.
                        if (suppressCallbacks) continue;

                        item.hasFired = true;
                        items[i] = item;
                        Enqueue(item.callback);
                    }
                    continue;
                }

                if (!item.hasStarted)
                {
                    item.hasStarted = true;
                    items[i] = item;
                }

                DriveChild(item.handle, itemTime, increment);
            }
        }

        void DriveChild(TweenHandle handle, float time, int increment)
        {
            if (handle.engine != this) return;
            if (!activeTweens.TryGetValue(handle.id, out TweenData child)) return;
            if (child.isUnityObject && child.unityTarget == null) return;

            if (child.isSequence)
            {
                DriveSequence(child, time);
                return;
            }

            if (time < child.elapsedTotal)
            {
                // The parent is rewinding, so let the child's callbacks fire again on the next forward pass.
                child.completeFired = false;
                if (time < child.delay) child.isStarted = false;
            }

            child.elapsedTotal = time;
            ApplyAt(child, time, increment);
        }

        // ==================================================================== main loop

        void ProcessTweens(float scaledDeltaTime, float unscaledDeltaTime, UpdateType phase)
        {
            if (activeTweens.Count == 0) return;

            toRemove.Clear();
            pendingCallbacks.Clear();
            isProcessing = true;

            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                TweenData data = pair.Value;

                if (data.updateType != phase) continue;
                if (data.isInSequence) continue;

                if (data.isUnityObject && data.unityTarget == null)
                {
                    toRemove.Add(pair.Key);
                    continue;
                }

                if (data.isPaused) continue;

                float deltaTime = (data.useUnscaledTime ? unscaledDeltaTime : scaledDeltaTime) * data.timeScale;
                if (deltaTime == 0f) continue;

                bool finished = data.isSequence
                    ? AdvanceSequence(data, deltaTime)
                    : AdvanceTween(data, deltaTime);

                if (finished) toRemove.Add(pair.Key);
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                totalCompleted++;
                ReleaseTween(toRemove[i]);
            }

            isProcessing = false;

            // Callbacks only run once the tween list is stable, so they are free to create or kill tweens.
            for (int i = 0; i < pendingCallbacks.Count; i++)
            {
                InvokeSafely(pendingCallbacks[i]);
            }

            pendingCallbacks.Clear();
        }

        bool AdvanceTween(TweenData data, float deltaTime)
        {
            data.elapsedTotal += deltaTime;

            if (data.timeScale < 0f && data.elapsedTotal <= 0f)
            {
                // Rewound past its start: settle on the start value and treat it as finished, exactly like a
                // tween that ran past its end value.
                data.elapsedTotal = 0f;
                ApplyAt(data, 0f);
                RestoreEffectBase(data);
                FireComplete(data);
                return true;
            }

            if (ApplyAt(data, data.elapsedTotal)) return true;

            if (data.timeScale >= 0f)
            {
                float total = data.TotalDuration;
                if (!float.IsPositiveInfinity(total) && data.elapsedTotal >= total)
                {
                    ApplyAt(data, total);
                    return true;
                }
            }

            return false;
        }

        bool AdvanceSequence(TweenData data, float deltaTime)
        {
            data.elapsedTotal += deltaTime;

            if (data.timeScale < 0f && data.elapsedTotal <= 0f)
            {
                // Rewound past its start: settle on the first frame of the timeline and fire completion.
                data.elapsedTotal = 0f;
                DriveSequence(data, 0f);
                FireComplete(data);
                return true;
            }

            float total = data.TotalDuration;
            if (!float.IsPositiveInfinity(total) && data.elapsedTotal >= total)
            {
                DriveSequence(data, total);
                FireComplete(data);
                return true;
            }

            DriveSequence(data, data.elapsedTotal);
            return false;
        }

        /// <summary>
        /// Evaluates a tween at an absolute time (delay included) and applies the result.
        /// </summary>
        /// <returns>True when every cycle and the end delay have elapsed.</returns>
        bool ApplyAt(TweenData data, float time, int increment = 0)
        {
            if (time < data.delay) return false;

            if (!data.isStarted)
            {
                data.isStarted = true;
                Enqueue(data.onStart);
            }

            float active = time - data.delay;
            float activeDuration = data.ActiveDuration;

            if (activeDuration <= 0f)
            {
                Apply(data, active, 1f + increment);
                Enqueue(data.onUpdate);
                FireComplete(data);
                return true;
            }

            if (!float.IsPositiveInfinity(activeDuration) && active >= activeDuration)
            {
                Apply(data, activeDuration, ComputeK(data, activeDuration) + increment);
                Enqueue(data.onUpdate);
                RestoreEffectBase(data);

                if (active >= activeDuration + data.endDelay)
                {
                    FireComplete(data);
                    return true;
                }

                return false;
            }

            Apply(data, active, ComputeK(data, active) + increment);
            Enqueue(data.onUpdate);
            return false;
        }

        /// <summary>Maps a time inside the active part of the tween to the interpolation factor passed to <c>Apply</c>.</summary>
        float ComputeK(TweenData data, float active)
        {
            float duration = data.duration;
            if (duration <= 0f) return 1f;

            int totalCycles = data.TotalCycles;
            long cycle = (long)(active / duration);
            if (cycle < 0) cycle = 0;
            if (cycle >= totalCycles) cycle = totalCycles - 1;
            if (cycle > int.MaxValue - 1) cycle = int.MaxValue - 1;

            int cycleIndex = (int)cycle;
            float t = Mathf.Clamp01(active / duration - cycleIndex);
            float eased = EvaluateEase(data, t);

            switch (data.repeatType)
            {
                case RepeatType.Incremental:
                    return eased + cycleIndex;
                case RepeatType.Yoyo:
                    return (cycleIndex & 1) == 0 ? eased : 1f - eased;
                case RepeatType.Rewind:
                    return (cycleIndex & 1) == 0 ? eased : EvaluateEase(data, 1f - t);
                default:
                    return eased;
            }
        }

        float ComputeFinalK(TweenData data)
        {
            float duration = data.duration;
            if (duration <= 0f) return 1f;

            int lastCycle = data.TotalCycles - 1;
            float eased = EvaluateEase(data, 1f);

            switch (data.repeatType)
            {
                case RepeatType.Incremental:
                    return eased + lastCycle;
                case RepeatType.Yoyo:
                    return (lastCycle & 1) == 0 ? eased : 1f - eased;
                case RepeatType.Rewind:
                    return (lastCycle & 1) == 0 ? eased : EvaluateEase(data, 0f);
                default:
                    return eased;
            }
        }

        static float EvaluateEase(TweenData data, float t)
        {
            if (data.customEaseCurve != null) return data.customEaseCurve.Evaluate(t);
            return EaseFunctions.Ease(t, data.ease);
        }

        static int GetCycleIndex(TweenData data)
        {
            if (data.duration <= 0f) return 0;

            float active = data.elapsedTotal - data.delay;
            if (active <= 0f) return 0;

            int cycle = (int)(active / data.duration);
            int last = data.TotalCycles - 1;
            if (cycle > last) cycle = last;
            return cycle < 0 ? 0 : cycle;
        }

        void FireComplete(TweenData data)
        {
            if (data.completeFired) return;

            data.completeFired = true;
            Enqueue(data.onComplete);
        }

        /// <summary>
        /// Reports a tween that is being removed without having completed. Tweens that did complete are ignored,
        /// so <c>OnComplete</c> and <c>OnKill</c> are mutually exclusive for a single tween.
        /// </summary>
        void FireKill(TweenData data)
        {
            if (data.killFired || data.completeFired) return;

            data.killFired = true;
            Enqueue(data.onKill);
        }

        // ==================================================================== applying values

        void Apply(TweenData data, float activeTime, float k)
        {
            if (IsEffectType(data.type))
            {
                ApplyEffect(data, activeTime);
                return;
            }

            switch (data.type)
            {
                // ------------------------------------------------------------ transforms
                case TweenType.Move:
                    SetPosition(data, Vector3.LerpUnclamped(data.startVector3, data.endVector3, k));
                    break;
                case TweenType.LocalMove:
                    SetLocalPosition(data, Vector3.LerpUnclamped(data.startVector3, data.endVector3, k));
                    break;
                case TweenType.Scale:
                    SetLocalScale(data, Vector3.LerpUnclamped(data.startVector3, data.endVector3, k));
                    break;
                case TweenType.MoveX:
                case TweenType.MoveY:
                case TweenType.MoveZ:
                    {
                        Transform transform = data.target as Transform;
                        if (transform == null) break;
                        Vector3 position = transform.position;
                        float value = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        if (data.type == TweenType.MoveX) position.x = value;
                        else if (data.type == TweenType.MoveY) position.y = value;
                        else position.z = value;
                        transform.position = position;
                        break;
                    }
                case TweenType.LocalMoveX:
                case TweenType.LocalMoveY:
                case TweenType.LocalMoveZ:
                    {
                        Transform transform = data.target as Transform;
                        if (transform == null) break;
                        Vector3 position = transform.localPosition;
                        float value = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        if (data.type == TweenType.LocalMoveX) position.x = value;
                        else if (data.type == TweenType.LocalMoveY) position.y = value;
                        else position.z = value;
                        transform.localPosition = position;
                        break;
                    }
                case TweenType.ScaleX:
                case TweenType.ScaleY:
                case TweenType.ScaleZ:
                    {
                        Transform transform = data.target as Transform;
                        if (transform == null) break;
                        Vector3 scale = transform.localScale;
                        float value = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        if (data.type == TweenType.ScaleX) scale.x = value;
                        else if (data.type == TweenType.ScaleY) scale.y = value;
                        else scale.z = value;
                        transform.localScale = scale;
                        break;
                    }
                case TweenType.Rotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.rotation = Quaternion.SlerpUnclamped(data.startQuaternion, data.endQuaternion, k);
                        break;
                    }
                case TweenType.LocalRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localRotation = Quaternion.SlerpUnclamped(data.startQuaternion, data.endQuaternion, k);
                        break;
                    }
                case TweenType.EulerRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.eulerAngles = Vector3.LerpUnclamped(data.startVector3, data.endVector3, k);
                        break;
                    }
                case TweenType.LocalEulerRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localEulerAngles = Vector3.LerpUnclamped(data.startVector3, data.endVector3, k);
                        break;
                    }
                case TweenType.Jump:
                    {
                        Transform transform = data.target as Transform;
                        if (transform == null) break;
                        Vector3 position = Vector3.LerpUnclamped(data.startVector3, data.endVector3, k);
                        float jumpOffset = data.jumpPower * Mathf.Sin(Mathf.PI * k * data.numJumps);
                        transform.position = new Vector3(position.x, position.y + jumpOffset, position.z);
                        break;
                    }

                // ------------------------------------------------------------ materials
                case TweenType.MaterialColor:
                    {
                        Material material = data.target as Material;
                        if (material != null) material.color = Color.LerpUnclamped(data.startColor, data.endColor, k);
                        break;
                    }
                case TweenType.MaterialAlpha:
                    {
                        Material material = data.target as Material;
                        if (material == null) break;
                        Color color = material.color;
                        color.a = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        material.color = color;
                        break;
                    }
                case TweenType.MaterialPropertyFloat:
                case TweenType.MaterialPropertyColor:
                case TweenType.MaterialPropertyVector:
                    ApplyMaterialProperty(data, k);
                    break;

                // ------------------------------------------------------------ sprites / graphics
                case TweenType.SpriteColor:
                    {
                        SpriteRenderer sprite = data.target as SpriteRenderer;
                        if (sprite != null) sprite.color = Color.LerpUnclamped(data.startColor, data.endColor, k);
                        break;
                    }
                case TweenType.SpriteAlpha:
                    {
                        SpriteRenderer sprite = data.target as SpriteRenderer;
                        if (sprite == null) break;
                        Color color = sprite.color;
                        color.a = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        sprite.color = color;
                        break;
                    }
                case TweenType.ImageColor:
                    {
                        Image image = data.target as Image;
                        if (image != null) image.color = Color.LerpUnclamped(data.startColor, data.endColor, k);
                        break;
                    }
                case TweenType.ImageAlpha:
                    {
                        Image image = data.target as Image;
                        if (image == null) break;
                        Color color = image.color;
                        color.a = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        image.color = color;
                        break;
                    }
                case TweenType.ImageFillAmount:
                    {
                        Image image = data.target as Image;
                        if (image != null) image.fillAmount = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.TextColor:
                    {
                        Text text = data.target as Text;
                        if (text != null) text.color = Color.LerpUnclamped(data.startColor, data.endColor, k);
                        break;
                    }
                case TweenType.TextAlpha:
                    {
                        Text text = data.target as Text;
                        if (text == null) break;
                        Color color = text.color;
                        color.a = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        text.color = color;
                        break;
                    }
                case TweenType.TMPColor:
                    {
                        TMP_Text text = data.target as TMP_Text;
                        if (text != null) text.color = Color.LerpUnclamped(data.startColor, data.endColor, k);
                        break;
                    }
                case TweenType.TMPAlpha:
                    {
                        TMP_Text text = data.target as TMP_Text;
                        if (text == null) break;
                        Color color = text.color;
                        color.a = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        text.color = color;
                        break;
                    }
                case TweenType.TMPMaxVisibleCharacters:
                    {
                        TMP_Text text = data.target as TMP_Text;
                        if (text != null) text.maxVisibleCharacters = Mathf.RoundToInt(Mathf.LerpUnclamped(data.startInt, data.endInt, k));
                        break;
                    }
                case TweenType.TMPFontSize:
                    {
                        TMP_Text text = data.target as TMP_Text;
                        if (text != null) text.fontSize = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.CanvasAlpha:
                    {
                        CanvasGroup canvasGroup = data.target as CanvasGroup;
                        if (canvasGroup != null) canvasGroup.alpha = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }

                // ------------------------------------------------------------ UI layout
                case TweenType.UIMove:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.anchoredPosition = Vector2.LerpUnclamped(data.startVector2, data.endVector2, k);
                        break;
                    }
                case TweenType.UIMoveX:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect == null) break;
                        Vector2 position = rect.anchoredPosition;
                        position.x = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        rect.anchoredPosition = position;
                        break;
                    }
                case TweenType.UIMoveY:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect == null) break;
                        Vector2 position = rect.anchoredPosition;
                        position.y = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        rect.anchoredPosition = position;
                        break;
                    }
                case TweenType.SizeDelta:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.sizeDelta = Vector2.LerpUnclamped(data.startVector2, data.endVector2, k);
                        break;
                    }
                case TweenType.SizeDeltaX:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect == null) break;
                        Vector2 size = rect.sizeDelta;
                        size.x = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        rect.sizeDelta = size;
                        break;
                    }
                case TweenType.SizeDeltaY:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect == null) break;
                        Vector2 size = rect.sizeDelta;
                        size.y = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        rect.sizeDelta = size;
                        break;
                    }
                case TweenType.UIOffsetMin:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.offsetMin = Vector2.LerpUnclamped(data.startVector2, data.endVector2, k);
                        break;
                    }
                case TweenType.UIOffsetMax:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.offsetMax = Vector2.LerpUnclamped(data.startVector2, data.endVector2, k);
                        break;
                    }
                case TweenType.UIPivot:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.pivot = Vector2.LerpUnclamped(data.startVector2, data.endVector2, k);
                        break;
                    }

                // ------------------------------------------------------------ UI Toolkit
                case TweenType.UIElementOpacity:
                    VisualElementStyling.SetOpacity(data.target as VisualElement, Mathf.LerpUnclamped(data.startFloat, data.endFloat, k));
                    break;
                case TweenType.UIElementRotation:
                    VisualElementStyling.SetRotation(data.target as VisualElement, Mathf.LerpUnclamped(data.startFloat, data.endFloat, k));
                    break;
                case TweenType.UIElementScale:
                    VisualElementStyling.SetScale(data.target as VisualElement, Vector3.LerpUnclamped(data.startVector3, data.endVector3, k));
                    break;
                case TweenType.UIElementTranslation:
                    VisualElementStyling.SetTranslate(data.target as VisualElement, Vector2.LerpUnclamped(data.startVector2, data.endVector2, k));
                    break;
                case TweenType.UIElementSize:
                    VisualElementStyling.SetSize(data.target as VisualElement, Vector2.LerpUnclamped(data.startVector2, data.endVector2, k));
                    break;
                case TweenType.UIElementPosition:
                    VisualElementStyling.SetPosition(data.target as VisualElement, Vector2.LerpUnclamped(data.startVector2, data.endVector2, k));
                    break;
                case TweenType.UIElementColor:
                    VisualElementStyling.SetColor(data.target as VisualElement, Color.LerpUnclamped(data.startColor, data.endColor, k));
                    break;
                case TweenType.UIElementBackgroundColor:
                    VisualElementStyling.SetBackgroundColor(data.target as VisualElement, Color.LerpUnclamped(data.startColor, data.endColor, k));
                    break;
                case TweenType.SliderValue:
                    {
                        Slider slider = data.target as Slider;
                        if (slider != null) slider.value = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.ScrollRectNormalizedPosition:
                    {
                        ScrollRect scrollRect = data.target as ScrollRect;
                        if (scrollRect != null && scrollRect.content != null)
                        {
                            scrollRect.normalizedPosition = Vector2.LerpUnclamped(data.startVector2, data.endVector2, k);
                        }
                        break;
                    }

                // ------------------------------------------------------------ cameras / audio / lights
                case TweenType.CameraFOV:
                    {
                        Camera camera = data.target as Camera;
                        if (camera != null) camera.fieldOfView = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.CameraOrthoSize:
                    {
                        Camera camera = data.target as Camera;
                        if (camera != null) camera.orthographicSize = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.AudioVolume:
                    {
                        AudioSource audio = data.target as AudioSource;
                        if (audio != null) audio.volume = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.AudioPitch:
                    {
                        AudioSource audio = data.target as AudioSource;
                        if (audio != null) audio.pitch = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.LightIntensity:
                    {
                        Light light = data.target as Light;
                        if (light != null) light.intensity = Mathf.LerpUnclamped(data.startFloat, data.endFloat, k);
                        break;
                    }
                case TweenType.LightColor:
                    {
                        Light light = data.target as Light;
                        if (light != null) light.color = Color.LerpUnclamped(data.startColor, data.endColor, k);
                        break;
                    }

                // ------------------------------------------------------------ custom values
                case TweenType.CustomValue:
                    InvokeSafely(data.floatCallback, Mathf.LerpUnclamped(data.startFloat, data.endFloat, k));
                    break;
                case TweenType.CustomVector2:
                    InvokeSafely(data.vector2Callback, Vector2.LerpUnclamped(data.startVector2, data.endVector2, k));
                    break;
                case TweenType.CustomVector3:
                    InvokeSafely(data.vector3Callback, Vector3.LerpUnclamped(data.startVector3, data.endVector3, k));
                    break;
                case TweenType.CustomVector4:
                    InvokeSafely(data.vector4Callback, Vector4.LerpUnclamped(data.startVector4, data.endVector4, k));
                    break;
                case TweenType.CustomColor:
                    InvokeSafely(data.colorCallback, Color.LerpUnclamped(data.startColor, data.endColor, k));
                    break;
                case TweenType.CustomQuaternion:
                    InvokeSafely(data.quaternionCallback, Quaternion.SlerpUnclamped(data.startQuaternion, data.endQuaternion, k));
                    break;
                case TweenType.CustomRect:
                    InvokeSafely(data.rectCallback, LerpRect(data.startRect, data.endRect, k));
                    break;
            }
        }

        static Rect LerpRect(Rect start, Rect end, float k)
        {
            return new Rect(
                Mathf.LerpUnclamped(start.x, end.x, k),
                Mathf.LerpUnclamped(start.y, end.y, k),
                Mathf.LerpUnclamped(start.width, end.width, k),
                Mathf.LerpUnclamped(start.height, end.height, k));
        }

        void ApplyMaterialProperty(TweenData data, float k)
        {
            Renderer renderer = data.propertyRenderer;
            if (renderer == null) return;

            MaterialPropertyBlock block = data.propertyBlock;
            if (block == null) return;

            renderer.GetPropertyBlock(block);

            switch (data.propertyValueType)
            {
                case MaterialPropertyValueType.Float:
                    block.SetFloat(data.propertyId, Mathf.LerpUnclamped(data.propStartFloat, data.propEndFloat, k));
                    break;
                case MaterialPropertyValueType.Color:
                    block.SetColor(data.propertyId, Color.LerpUnclamped(data.propStartColor, data.propEndColor, k));
                    break;
                case MaterialPropertyValueType.Vector:
                    block.SetVector(data.propertyId, Vector4.LerpUnclamped(data.propStartVector, data.propEndVector, k));
                    break;
            }

            renderer.SetPropertyBlock(block);
        }

        void SetPosition(TweenData data, Vector3 value)
        {
            Transform transform = data.target as Transform;
            if (transform != null) transform.position = value;
        }

        void SetLocalPosition(TweenData data, Vector3 value)
        {
            Transform transform = data.target as Transform;
            if (transform != null) transform.localPosition = value;
        }

        void SetLocalScale(TweenData data, Vector3 value)
        {
            Transform transform = data.target as Transform;
            if (transform != null) transform.localScale = value;
        }

        // ==================================================================== shake / punch

        static bool IsEffectType(TweenType type)
        {
            switch (type)
            {
                case TweenType.ShakePosition:
                case TweenType.ShakeLocalPosition:
                case TweenType.ShakeRotation:
                case TweenType.ShakeLocalRotation:
                case TweenType.ShakeScale:
                case TweenType.ShakeUIPosition:
                case TweenType.ShakeUIElementPosition:
                case TweenType.PunchPosition:
                case TweenType.PunchLocalPosition:
                case TweenType.PunchRotation:
                case TweenType.PunchLocalRotation:
                case TweenType.PunchScale:
                case TweenType.PunchUIPosition:
                case TweenType.PunchUIElementPosition:
                    return true;
                default:
                    return false;
            }
        }

        void ApplyEffect(TweenData data, float time)
        {
            float duration = data.duration;
            float normalized = duration > 0f ? Mathf.Clamp01(time / duration) : 1f;
            float strength = EffectStrength(data, normalized, time);

            switch (data.type)
            {
                case TweenType.ShakePosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.position = data.shakeBaseVector3 + Vector3.Scale(data.shakeStrength * strength, SampleShake(data, time));
                        break;
                    }
                case TweenType.ShakeLocalPosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localPosition = data.shakeBaseVector3 + Vector3.Scale(data.shakeStrength * strength, SampleShake(data, time));
                        break;
                    }
                case TweenType.ShakeScale:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localScale = data.shakeBaseVector3 + Vector3.Scale(data.shakeStrength * strength, SampleShake(data, time));
                        break;
                    }
                case TweenType.ShakeRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.rotation = data.shakeBaseQuaternion * Quaternion.Euler(Vector3.Scale(data.shakeStrength * strength, SampleShake(data, time)));
                        break;
                    }
                case TweenType.ShakeLocalRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localRotation = data.shakeBaseQuaternion * Quaternion.Euler(Vector3.Scale(data.shakeStrength * strength, SampleShake(data, time)));
                        break;
                    }
                case TweenType.ShakeUIPosition:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect == null) break;
                        Vector3 noise = SampleShake(data, time);
                        rect.anchoredPosition = data.shakeBaseVector2 + new Vector2(data.shakeStrength.x * strength * noise.x, data.shakeStrength.y * strength * noise.y);
                        break;
                    }
                case TweenType.PunchPosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.position = data.shakeBaseVector3 + data.shakeStrength * strength;
                        break;
                    }
                case TweenType.PunchLocalPosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localPosition = data.shakeBaseVector3 + data.shakeStrength * strength;
                        break;
                    }
                case TweenType.PunchScale:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localScale = data.shakeBaseVector3 + data.shakeStrength * strength;
                        break;
                    }
                case TweenType.PunchRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.rotation = data.shakeBaseQuaternion * Quaternion.Euler(data.shakeStrength * strength);
                        break;
                    }
                case TweenType.PunchLocalRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localRotation = data.shakeBaseQuaternion * Quaternion.Euler(data.shakeStrength * strength);
                        break;
                    }
                case TweenType.PunchUIPosition:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.anchoredPosition = data.shakeBaseVector2 + new Vector2(data.shakeStrength.x, data.shakeStrength.y) * strength;
                        break;
                    }
                case TweenType.ShakeUIElementPosition:
                    {
                        Vector3 noise = SampleShake(data, time);
                        Vector2 offset = new Vector2(data.shakeStrength.x * strength * noise.x, data.shakeStrength.y * strength * noise.y);
                        VisualElementStyling.SetTranslate(data.target as VisualElement, data.shakeBaseVector2 + offset);
                        break;
                    }
                case TweenType.PunchUIElementPosition:
                    {
                        Vector2 offset = new Vector2(data.shakeStrength.x, data.shakeStrength.y) * strength;
                        VisualElementStyling.SetTranslate(data.target as VisualElement, data.shakeBaseVector2 + offset);
                        break;
                    }
            }
        }

        /// <summary>Amplitude multiplier at the given point of the effect.</summary>
        static float EffectStrength(TweenData data, float normalized, float time)
        {
            bool isPunch = data.type == TweenType.PunchPosition || data.type == TweenType.PunchLocalPosition ||
                           data.type == TweenType.PunchScale || data.type == TweenType.PunchRotation ||
                           data.type == TweenType.PunchLocalRotation || data.type == TweenType.PunchUIPosition ||
                           data.type == TweenType.PunchUIElementPosition;

            if (isPunch)
            {
                float frequency = data.shakeFrequency > 0f ? data.shakeFrequency : 10f;
                float decay = Mathf.Pow(Mathf.Max(0f, 1f - normalized), data.punchElasticity <= 0f ? 1f : data.punchElasticity);
                return Mathf.Cos(time * frequency * Mathf.PI * 2f) * decay;
            }

            if (!data.shakeFalloff) return 1f;

            float falloff = 1f - EaseFunctions.Ease(normalized, data.shakeFalloffEase);
            return falloff < 0f ? 0f : falloff;
        }

        /// <summary>
        /// Frame-rate independent shake noise: values are sampled at <c>frequency</c> samples per second and
        /// interpolated with <c>easeBetweenShakes</c>, so the shake looks the same at any frame rate.
        /// </summary>
        static Vector3 SampleShake(TweenData data, float time)
        {
            float frequency = data.shakeFrequency > 0f ? data.shakeFrequency : 10f;
            float scaled = time * frequency;

            int sample = (int)scaled;
            if (sample < 0)
            {
                sample = 0;
                scaled = 0f;
            }

            float blend = EaseFunctions.Ease(Mathf.Clamp01(scaled - sample), data.shakeEaseBetween);
            Vector3 from = NoiseVector(data.shakeSeed, sample, data.shakeRandomness);
            Vector3 to = NoiseVector(data.shakeSeed, sample + 1, data.shakeRandomness);
            return Vector3.Lerp(from, to, blend);
        }

        static Vector3 NoiseVector(int seed, int sample, float randomness)
        {
            float shared = Hash(seed, sample, 0);
            float x = Mathf.Lerp(shared, Hash(seed, sample, 1), randomness);
            float y = Mathf.Lerp(shared, Hash(seed, sample, 2), randomness);
            float z = Mathf.Lerp(shared, Hash(seed, sample, 3), randomness);
            return new Vector3(x, y, z);
        }

        /// <summary>Deterministic hash in the <c>-1..1</c> range. No allocations, no global random state.</summary>
        static float Hash(int seed, int index, int channel)
        {
            unchecked
            {
                uint h = (uint)(seed * 374761393) + (uint)index * 1103515245u + (uint)channel * 2654435761u;
                h ^= h >> 13;
                h *= 1274126177u;
                h ^= h >> 16;
                return h / (float)uint.MaxValue * 2f - 1f;
            }
        }

        /// <summary>Puts the animated object back exactly where it was before the effect started.</summary>
        void RestoreEffectBase(TweenData data)
        {
            if (!IsEffectType(data.type)) return;

            switch (data.type)
            {
                case TweenType.ShakePosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.position = data.shakeBaseVector3;
                        break;
                    }
                case TweenType.ShakeLocalPosition:
                case TweenType.PunchLocalPosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localPosition = data.shakeBaseVector3;
                        break;
                    }
                case TweenType.PunchPosition:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.position = data.shakeBaseVector3;
                        break;
                    }
                case TweenType.ShakeScale:
                case TweenType.PunchScale:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localScale = data.shakeBaseVector3;
                        break;
                    }
                case TweenType.ShakeRotation:
                case TweenType.PunchRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.rotation = data.shakeBaseQuaternion;
                        break;
                    }
                case TweenType.ShakeLocalRotation:
                case TweenType.PunchLocalRotation:
                    {
                        Transform transform = data.target as Transform;
                        if (transform != null) transform.localRotation = data.shakeBaseQuaternion;
                        break;
                    }
                case TweenType.ShakeUIPosition:
                case TweenType.PunchUIPosition:
                    {
                        RectTransform rect = data.target as RectTransform;
                        if (rect != null) rect.anchoredPosition = data.shakeBaseVector2;
                        break;
                    }
                case TweenType.ShakeUIElementPosition:
                case TweenType.PunchUIElementPosition:
                    VisualElementStyling.SetTranslate(data.target as VisualElement, data.shakeBaseVector2);
                    break;
            }
        }

        // ==================================================================== callbacks

        void Enqueue(Action callback)
        {
            // Scrubbing and restarting drive tweens without reporting them, so no callback may slip through.
            if (callback == null || suppressCallbacks) return;

            if (isProcessing)
            {
                pendingCallbacks.Add(callback);
            }
            else
            {
                InvokeSafely(callback);
            }
        }

        static void InvokeSafely(Action callback)
        {
            if (callback == null) return;

            try
            {
                callback();
            }
            catch (Exception exception)
            {
                Debug.LogError($"RTween: an exception was thrown inside an animation callback and was contained so other tweens keep running.\n{exception}");
            }
        }

        static void InvokeSafely<T>(Action<T> callback, T value)
        {
            if (callback == null) return;

            try
            {
                callback(value);
            }
            catch (Exception exception)
            {
                Debug.LogError($"RTween: an exception was thrown inside a custom value callback and was contained so other tweens keep running.\n{exception}");
            }
        }

        // ==================================================================== removals

        void ReleaseTween(int id)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            activeTweens.Remove(id);

            if (data.isSequence)
            {
                ReleaseSequenceChildren(id);
            }

            RestoreEffectBase(data);

            // A tween that never completed is being killed, so report it before its state is recycled.
            FireKill(data);

            TweenDataPool.Release(data);
        }

        void ReleaseSequenceChildren(int sequenceId)
        {
            while (true)
            {
                int childId = -1;
                foreach (KeyValuePair<int, TweenData> pair in activeTweens)
                {
                    if (pair.Value.isInSequence && pair.Value.sequenceId == sequenceId)
                    {
                        childId = pair.Key;
                        break;
                    }
                }

                if (childId < 0) return;
                ReleaseTween(childId);
            }
        }

        // ==================================================================== public control

        public bool IsActive(int id)
        {
            return activeTweens.ContainsKey(id);
        }

        public float GetDuration(int id)
        {
            return activeTweens.TryGetValue(id, out TweenData data) ? data.TotalDuration : 0f;
        }

        /// <summary>
        /// Duration used to reserve room on a sequence timeline. Infinite children get a single cycle so that
        /// the timeline stays finite.
        /// </summary>
        public float GetTimelineDuration(int id)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return 0f;

            float active = data.ActiveDuration;
            if (float.IsPositiveInfinity(active))
            {
                if (!hasShownInfiniteSequenceWarning)
                {
                    hasShownInfiniteSequenceWarning = true;
                    Debug.LogWarning("RTween: an infinite tween was added to a sequence. Only its first cycle is reserved on the sequence timeline.");
                }
                return data.delay + data.duration;
            }

            return data.delay + active + data.endDelay;
        }

        public float GetElapsedTime(int id)
        {
            return activeTweens.TryGetValue(id, out TweenData data) ? data.elapsedTotal : 0f;
        }

        public float GetProgress(int id)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return 0f;

            float total = data.TotalDuration;
            if (float.IsPositiveInfinity(total))
            {
                float cycleLifetime = data.delay + data.duration;
                if (cycleLifetime <= 0f) return 0f;
                return Mathf.Clamp01(data.elapsedTotal % cycleLifetime / cycleLifetime);
            }

            return total <= 0f ? 1f : Mathf.Clamp01(data.elapsedTotal / total);
        }

        public float GetInterpolationFactor(int id)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return 0f;

            if (data.duration <= 0f) return 1f;

            float active = data.elapsedTotal - data.delay;
            if (active <= 0f) return 0f;

            return Mathf.Clamp01(active / data.duration - (int)(active / data.duration));
        }

        public float GetTimeScale(int id)
        {
            return activeTweens.TryGetValue(id, out TweenData data) ? data.timeScale : 1f;
        }

        public bool GetIsPaused(int id)
        {
            return activeTweens.TryGetValue(id, out TweenData data) && data.isPaused;
        }

        public int GetRepeatCount(int id)
        {
            return activeTweens.TryGetValue(id, out TweenData data) ? data.repeatCount : 0;
        }

        public void SetEase(int id, EaseType ease)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            data.ease = ease;
            data.customEaseCurve = null;
        }

        public void SetEase(int id, AnimationCurve curve)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.customEaseCurve = curve;
        }

        public void SetDelay(int id, float delay)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            data.delay = delay > 0f ? delay : 0f;
            if (data.elapsedTotal < data.delay) data.isStarted = false;
        }

        public void SetEndDelay(int id, float endDelay)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.endDelay = endDelay > 0f ? endDelay : 0f;
        }

        public void SetRepeat(int id, int count, RepeatType repeatType)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            data.repeatCount = count < -1 ? -1 : count;
            data.repeatType = repeatType;
        }

        public void SetUpdateType(int id, UpdateType updateType)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.updateType = updateType;
        }

        public void SetUseUnscaledTime(int id, bool useUnscaledTime)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.useUnscaledTime = useUnscaledTime;
        }

        public void SetTimeScale(int id, float timeScale)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.timeScale = timeScale;
        }

        public void SetProgress(int id, float progress)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            float total = data.TotalDuration;
            if (float.IsPositiveInfinity(total)) return;

            SetElapsedTime(id, total * Mathf.Clamp01(progress));
        }

        public void SetElapsedTime(int id, float elapsedTime)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            data.elapsedTotal = elapsedTime < 0f ? 0f : elapsedTime;
            Drive(data, data.elapsedTotal);
        }

        /// <summary>
        /// Moves the cursor to <paramref name="elapsedTime"/> without firing the tween's callbacks, and holds it
        /// there. Used for previewing and for timeline scrubbing, where the animation's completion logic must not
        /// run while the user drags the cursor.
        /// </summary>
        public void Scrub(int id, float elapsedTime)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            data.isPaused = true;
            data.elapsedTotal = elapsedTime < 0f ? 0f : elapsedTime;
            DriveSuppressingCallbacks(data, data.elapsedTotal);
        }

        /// <summary>
        /// Rewinds the tween to its first frame, re-arms <c>OnStart</c>/<c>OnComplete</c> so it can play again, and
        /// re-applies the start value.
        /// </summary>
        public void Restart(int id)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;

            data.elapsedTotal = 0f;
            data.completeFired = false;
            data.isPaused = false;

            if (data.isSequence)
            {
                ResetSequenceItems(data);
                DriveSuppressingCallbacks(data, 0f);
            }
            else
            {
                // Snap to the start value now instead of waiting a frame. Applying at the delay means the active
                // part of the tween starts at its start value even when a start delay is configured.
                DriveSuppressingCallbacks(data, data.delay);
            }

            // The start callback must be free to fire again when the tween actually begins.
            data.isStarted = false;
        }

        /// <summary>Evaluates the tween at an absolute time, applying the result.</summary>
        void Drive(TweenData data, float time)
        {
            if (data.isSequence)
            {
                DriveSequence(data, time);
            }
            else
            {
                ApplyAt(data, time);
            }
        }

        /// <summary>
        /// Same as <see cref="Drive"/>, but every callback is muted for that evaluation and the tween's
        /// callback-armed state is restored afterwards, so a preview leaves the animation as it found it.
        /// </summary>
        void DriveSuppressingCallbacks(TweenData data, float time)
        {
            if (time < 0f) time = 0f;

            bool wasStarted = data.isStarted;
            bool wasCompleteFired = data.completeFired;

            suppressCallbacks = true;
            try
            {
                Drive(data, time);
            }
            finally
            {
                suppressCallbacks = false;
            }

            data.isStarted = wasStarted;
            data.completeFired = wasCompleteFired;
        }

        /// <summary>Clears the per-item played flags of a sequence so every step can run again.</summary>
        void ResetSequenceItems(TweenData data)
        {
            List<TweenSequence.SequenceItem> items = data.sequenceItems;
            if (items == null) return;

            for (int i = 0; i < items.Count; i++)
            {
                TweenSequence.SequenceItem item = items[i];
                item.hasStarted = false;
                item.hasFired = false;
                items[i] = item;
            }
        }

        public void SetOnComplete(int id, Action callback)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.onComplete = callback;
        }

        public void SetOnKill(int id, Action callback)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.onKill = callback;
        }

        public void SetOnUpdate(int id, Action callback)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.onUpdate = callback;
        }

        public void SetOnStart(int id, Action callback)
        {
            if (!activeTweens.TryGetValue(id, out TweenData data)) return;
            data.onStart = callback;
        }

        public void Kill(TweenHandle handle, bool complete)
        {
            if (!activeTweens.TryGetValue(handle.id, out TweenData data)) return;

            if (complete) CompleteNow(data);
            ReleaseTween(handle.id);
        }

        void CompleteNow(TweenData data)
        {
            if (data.isSequence)
            {
                float total = data.TotalDuration;
                DriveSequence(data, float.IsPositiveInfinity(total) ? data.delay + data.duration : total);
            }
            else
            {
                if (!data.isStarted)
                {
                    data.isStarted = true;
                    Enqueue(data.onStart);
                }

                float active = data.ActiveDuration;
                float finalTime = float.IsPositiveInfinity(active) ? data.duration : active;
                Apply(data, finalTime, float.IsPositiveInfinity(active) ? 1f : ComputeFinalK(data));
                RestoreEffectBase(data);
            }

            FireComplete(data);

            // The tween is about to be released, so flush the queued callbacks right away.
            if (isProcessing && pendingCallbacks.Count > 0)
            {
                FlushPendingCallbacks();
            }
        }

        void FlushPendingCallbacks()
        {
            bool wasProcessing = isProcessing;
            isProcessing = false;

            for (int i = 0; i < pendingCallbacks.Count; i++)
            {
                InvokeSafely(pendingCallbacks[i]);
            }

            pendingCallbacks.Clear();
            isProcessing = wasProcessing;
        }

        public void Kill(object target, bool complete)
        {
            if (target == null) return;

            removalBuffer.Clear();
            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                if (ReferenceEquals(pair.Value.target, target) || ReferenceEquals(pair.Value.unityTarget, target))
                {
                    removalBuffer.Add(pair.Key);
                }
            }

            for (int i = 0; i < removalBuffer.Count; i++)
            {
                if (complete && activeTweens.TryGetValue(removalBuffer[i], out TweenData data)) CompleteNow(data);
                ReleaseTween(removalBuffer[i]);
            }
        }

        public int GetTweenCount(object target)
        {
            if (target == null) return 0;

            int count = 0;
            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                if (ReferenceEquals(pair.Value.target, target) || ReferenceEquals(pair.Value.unityTarget, target)) count++;
            }
            return count;
        }

        public void KillAll()
        {
            removalBuffer.Clear();
            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                removalBuffer.Add(pair.Key);
            }

            for (int i = 0; i < removalBuffer.Count; i++)
            {
                ReleaseTween(removalBuffer[i]);
            }

            activeTweens.Clear();
            pendingCallbacks.Clear();
            isGloballyPaused = false;
        }

        public void Pause(TweenHandle handle)
        {
            if (activeTweens.TryGetValue(handle.id, out TweenData data)) data.isPaused = true;
        }

        public void Resume(TweenHandle handle)
        {
            if (activeTweens.TryGetValue(handle.id, out TweenData data)) data.isPaused = false;
        }

        public void PauseAll()
        {
            isGloballyPaused = true;

            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                pair.Value.isPaused = true;
            }
        }

        public void ResumeAll()
        {
            isGloballyPaused = false;

            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                pair.Value.isPaused = false;
            }
        }

        // ==================================================================== guards

        bool CheckTweenLimit()
        {
            int count = activeTweens.Count;
            int limit = RTweenConfig.MaxActiveTweens;

            if (count >= limit)
            {
                Debug.LogError($"RTween: reached the configured limit of {limit} simultaneous tweens. The new tween was not created. Raise RTweenConfig.MaxActiveTweens or kill unused tweens.");
                return false;
            }

            if (count >= MAX_TWEENS_CRITICAL && !hasShownCritical)
            {
                hasShownCritical = true;
                Debug.LogWarning($"RTween: {count} tweens are running at the same time. Consider using sequences and killing unused tweens.");
            }
            else if (count >= MAX_TWEENS_WARNING && !hasShownWarning)
            {
                hasShownWarning = true;
                Debug.LogWarning($"RTween: {count} tweens are running at the same time.");
            }

            if (count < MAX_TWEENS_WARNING)
            {
                hasShownWarning = false;
                hasShownCritical = false;
            }
            else if (count < MAX_TWEENS_CRITICAL)
            {
                hasShownCritical = false;
            }

            return true;
        }

        void CheckForSuspiciousTweens()
        {
            int suspicious = 0;
            float now = Time.unscaledTime;

            foreach (KeyValuePair<int, TweenData> pair in activeTweens)
            {
                TweenData data = pair.Value;
                if (data.repeatCount == -1) continue;
                if (now - data.creationTime > LEAK_THRESHOLD_SECONDS) suspicious++;
            }

            if (suspicious > 0)
            {
                Debug.LogWarning($"RTween: {suspicious} tween(s) have been active for more than {LEAK_THRESHOLD_SECONDS / 60f} minutes. Check that you are not leaking infinite tweens or forgetting to kill them.");
            }
        }
    }
}
