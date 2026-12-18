using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RG.Tweening
{
    /// <summary>
    /// Component for building animations in the Inspector without writing any code.
    /// </summary>
    /// <remarks>
    /// Every entry in <see cref="animations"/> is a fully independent tween: pick a target, an animation type,
    /// a duration and an easing, then decide when it should play. Turn on <see cref="useSequence"/> to play all
    /// enabled animations one after another instead of all at once.
    /// </remarks>
    public class RTweenAnimator : MonoBehaviour
    {
        [Serializable]
        public class TweenAnimation
        {
            public string name = "New Animation";
            public bool enabled = true;
            public AnimationType animationType = AnimationType.Move;
            public PlayMode playMode = PlayMode.OnEnable;

            [Header("Timing")]
            public float duration = 1f;
            public float delay = 0f;
            public EaseType easeType = EaseType.OutQuad;

            [Header("Repeat")]
            public int repeatCount = 0;
            public RepeatType repeatType = RepeatType.Restart;

            [Header("Playback")]
            [Tooltip("Which Unity update phase drives this animation.")]
            public UpdateType updateType = UpdateType.Update;

            [Tooltip("Ignore Time.timeScale, so the animation keeps running while the game is paused.")]
            public bool useUnscaledTime = false;

            [Header("Target")]
            public Component customTarget;

            [Header("Vector3 Values")]
            public Vector3 vector3Value;
            public bool useFromValue = false;
            public Vector3 fromVector3Value;

            [Header("Vector2 Values")]
            public Vector2 vector2Value;
            public Vector2 fromVector2Value;

            [Header("Float Values")]
            public float floatValue;
            public float fromFloatValue;

            [Header("Color/Alpha Values (Auto-detects component)")]
            public Color colorValue = Color.white;
            public Color fromColorValue = Color.white;

            [Header("Rotation Values")]
            public Vector3 rotationValue;
            public Vector3 fromRotationValue;

            [Header("Jump Settings")]
            public float jumpPower = 1f;
            public int numJumps = 1;

            [Header("Events")]
            public UnityEngine.Events.UnityEvent onStart;
            public UnityEngine.Events.UnityEvent onUpdate;
            public UnityEngine.Events.UnityEvent onComplete;

            [HideInInspector]
            public TweenHandle handle;
        }

        public enum AnimationType
        {
            Move, MoveX, MoveY, MoveZ,
            LocalMove, LocalMoveX, LocalMoveY, LocalMoveZ,
            Rotation, LocalRotation,
            RotationEuler, LocalRotationEuler,
            Scale, ScaleX, ScaleY, ScaleZ,
            Jump,
            UIMove, UIMoveX, UIMoveY,
            SizeDelta,
            CanvasGroupAlpha,
            Color, Alpha,
            MaterialColor, MaterialAlpha,
            CameraFOV, CameraOrthoSize,
            AudioVolume, AudioPitch,
            LightIntensity, LightColor
        }

        public enum PlayMode
        {
            OnEnable,
            OnStart,
            Manual,
            OnTriggerEnter,
            OnCollisionEnter,
            OnMouseDown
        }

        [Header("Animations")]
        public List<TweenAnimation> animations = new List<TweenAnimation>();

        [Header("Sequence Settings")]
        [Tooltip("Play the enabled animations one after another instead of all at once.")]
        public bool useSequence = false;

        [Tooltip("Start the OnEnable animations automatically.")]
        public bool autoPlay = true;

        TweenSequence sequence;
        bool hasPlayedOnEnable;

        void OnEnable()
        {
            KillAllActiveHandles();

            for (int i = 0; i < animations.Count; i++)
            {
                animations[i].handle = default;
            }

            hasPlayedOnEnable = false;

            if (autoPlay)
            {
                PlayAnimations(PlayMode.OnEnable);
                hasPlayedOnEnable = true;
            }
        }

        void Start()
        {
            PlayAnimations(PlayMode.OnStart);
        }

        void OnTriggerEnter(Collider other) => PlayAnimations(PlayMode.OnTriggerEnter);
        void OnTriggerEnter2D(Collider2D other) => PlayAnimations(PlayMode.OnTriggerEnter);
        void OnCollisionEnter(Collision collision) => PlayAnimations(PlayMode.OnCollisionEnter);
        void OnCollisionEnter2D(Collision2D collision) => PlayAnimations(PlayMode.OnCollisionEnter);
        void OnMouseDown() => PlayAnimations(PlayMode.OnMouseDown);

        /// <summary>Plays every enabled animation, regardless of its play mode.</summary>
        public void Play()
        {
            if (useSequence)
            {
                KillAllActiveHandles();
                sequence = RTween.Sequence();
                foreach (TweenAnimation anim in animations)
                {
                    if (!anim.enabled) continue;

                    TweenHandle handle = CreateTween(anim);
                    if (handle.IsActive) sequence.Add(handle);
                }
                sequence.Play();
            }
            else
            {
                foreach (TweenAnimation anim in animations)
                {
                    if (anim.enabled) CreateTween(anim);
                }
            }
        }

        /// <summary>Plays a single animation by index.</summary>
        public void PlayAnimation(int index)
        {
            if (index < 0 || index >= animations.Count) return;

            TweenAnimation anim = animations[index];
            if (!anim.enabled) return;

            if (anim.handle.IsActive) anim.handle.Kill();
            CreateTween(anim);
        }

        /// <summary>Plays a single animation by name.</summary>
        public void PlayAnimation(string animationName)
        {
            for (int i = 0; i < animations.Count; i++)
            {
                if (animations[i].name != animationName) continue;

                PlayAnimation(i);
                return;
            }
        }

        /// <summary>Stops every animation started by this component.</summary>
        public void Stop()
        {
            KillAllActiveHandles();
        }

        /// <summary>Stops a single animation by index.</summary>
        public void StopAnimation(int index)
        {
            if (index < 0 || index >= animations.Count) return;

            TweenHandle handle = animations[index].handle;
            if (handle.IsActive) handle.Kill();
        }

        /// <summary>Pauses every running animation of this component.</summary>
        public void Pause()
        {
            foreach (TweenAnimation anim in animations)
            {
                if (anim.handle.IsActive) anim.handle.Pause();
            }
        }

        /// <summary>Resumes every paused animation of this component.</summary>
        public void Resume()
        {
            foreach (TweenAnimation anim in animations)
            {
                if (anim.handle.IsActive) anim.handle.Resume();
            }
        }

        void KillAllActiveHandles()
        {
            foreach (TweenAnimation anim in animations)
            {
                if (anim.handle.IsActive) anim.handle.Kill();
            }

            sequence = null;
        }

        void PlayAnimations(PlayMode mode)
        {
            if (useSequence)
            {
                // Avoid replaying the OnEnable pass that OnEnable() already handled.
                if (mode == PlayMode.OnEnable && hasPlayedOnEnable) return;

                sequence = RTween.Sequence();
                foreach (TweenAnimation anim in animations)
                {
                    if (!anim.enabled || anim.playMode != mode) continue;

                    TweenHandle handle = CreateTween(anim);
                    if (handle.IsActive) sequence.Add(handle);
                }
                sequence.Play();
            }
            else
            {
                foreach (TweenAnimation anim in animations)
                {
                    if (anim.enabled && anim.playMode == mode) CreateTween(anim);
                }
            }
        }

        TweenHandle CreateTween(TweenAnimation anim)
        {
            Component target = anim.customTarget != null ? anim.customTarget : GetTargetComponent(anim.animationType);

            if (target == null)
            {
                Debug.LogWarning($"RTweenAnimator: no valid target for {anim.animationType} on {gameObject.name}.", this);
                return default;
            }

            bool hasFromValue = anim.useFromValue;
            bool hasFromRotation = hasFromValue && (anim.animationType == AnimationType.Rotation || anim.animationType == AnimationType.LocalRotation ||
                                                    anim.animationType == AnimationType.RotationEuler || anim.animationType == AnimationType.LocalRotationEuler);

            Transform tr = target as Transform;
            RectTransform rect = target as RectTransform;
            Light light = target as Light;
            Camera camera = target as Camera;
            AudioSource audio = target as AudioSource;
            CanvasGroup canvasGroup = target as CanvasGroup;
            float duration = anim.duration;

            TweenHandle handle = default;

            // Start values are passed straight to RTween instead of being written to the target up front, so a
            // delayed animation no longer snaps to its 'from' value before it starts.
            switch (anim.animationType)
            {
                case AnimationType.Move:
                    handle = hasFromValue ? RTween.Move(tr, anim.fromVector3Value, anim.vector3Value, duration) : RTween.Move(tr, anim.vector3Value, duration);
                    break;
                case AnimationType.MoveX:
                    handle = hasFromValue ? RTween.MoveX(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.MoveX(tr, anim.floatValue, duration);
                    break;
                case AnimationType.MoveY:
                    handle = hasFromValue ? RTween.MoveY(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.MoveY(tr, anim.floatValue, duration);
                    break;
                case AnimationType.MoveZ:
                    handle = hasFromValue ? RTween.MoveZ(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.MoveZ(tr, anim.floatValue, duration);
                    break;
                case AnimationType.LocalMove:
                    handle = hasFromValue ? RTween.LocalMove(tr, anim.fromVector3Value, anim.vector3Value, duration) : RTween.LocalMove(tr, anim.vector3Value, duration);
                    break;
                case AnimationType.LocalMoveX:
                    handle = hasFromValue ? RTween.LocalMoveX(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.LocalMoveX(tr, anim.floatValue, duration);
                    break;
                case AnimationType.LocalMoveY:
                    handle = hasFromValue ? RTween.LocalMoveY(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.LocalMoveY(tr, anim.floatValue, duration);
                    break;
                case AnimationType.LocalMoveZ:
                    handle = hasFromValue ? RTween.LocalMoveZ(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.LocalMoveZ(tr, anim.floatValue, duration);
                    break;
                case AnimationType.Rotation:
                    handle = hasFromRotation
                        ? RTween.Rotation(tr, Quaternion.Euler(anim.fromRotationValue), Quaternion.Euler(anim.rotationValue), duration)
                        : RTween.Rotation(tr, Quaternion.Euler(anim.rotationValue), duration);
                    break;
                case AnimationType.LocalRotation:
                    handle = hasFromRotation
                        ? RTween.LocalRotation(tr, Quaternion.Euler(anim.fromRotationValue), Quaternion.Euler(anim.rotationValue), duration)
                        : RTween.LocalRotation(tr, Quaternion.Euler(anim.rotationValue), duration);
                    break;
                case AnimationType.RotationEuler:
                    handle = hasFromRotation
                        ? RTween.EulerRotation(tr, anim.fromRotationValue, anim.rotationValue, duration)
                        : RTween.EulerRotation(tr, anim.rotationValue, duration);
                    break;
                case AnimationType.LocalRotationEuler:
                    handle = hasFromRotation
                        ? RTween.LocalEulerRotation(tr, anim.fromRotationValue, anim.rotationValue, duration)
                        : RTween.LocalEulerRotation(tr, anim.rotationValue, duration);
                    break;
                case AnimationType.Scale:
                    handle = hasFromValue ? RTween.Scale(tr, anim.fromVector3Value, anim.vector3Value, duration) : RTween.Scale(tr, anim.vector3Value, duration);
                    break;
                case AnimationType.ScaleX:
                    handle = hasFromValue ? RTween.ScaleX(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.ScaleX(tr, anim.floatValue, duration);
                    break;
                case AnimationType.ScaleY:
                    handle = hasFromValue ? RTween.ScaleY(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.ScaleY(tr, anim.floatValue, duration);
                    break;
                case AnimationType.ScaleZ:
                    handle = hasFromValue ? RTween.ScaleZ(tr, anim.fromFloatValue, anim.floatValue, duration) : RTween.ScaleZ(tr, anim.floatValue, duration);
                    break;
                case AnimationType.Jump:
                    handle = hasFromValue
                        ? RTween.Jump(tr, anim.fromVector3Value, anim.vector3Value, anim.jumpPower, anim.numJumps, duration)
                        : RTween.Jump(tr, anim.vector3Value, anim.jumpPower, anim.numJumps, duration);
                    break;
                case AnimationType.UIMove:
                    handle = hasFromValue ? RTween.UIMove(rect, anim.fromVector2Value, anim.vector2Value, duration) : RTween.UIMove(rect, anim.vector2Value, duration);
                    break;
                case AnimationType.UIMoveX:
                    handle = hasFromValue ? RTween.UIMoveX(rect, anim.fromFloatValue, anim.floatValue, duration) : RTween.UIMoveX(rect, anim.floatValue, duration);
                    break;
                case AnimationType.UIMoveY:
                    handle = hasFromValue ? RTween.UIMoveY(rect, anim.fromFloatValue, anim.floatValue, duration) : RTween.UIMoveY(rect, anim.floatValue, duration);
                    break;
                case AnimationType.SizeDelta:
                    handle = hasFromValue ? RTween.SizeDelta(rect, anim.fromVector2Value, anim.vector2Value, duration) : RTween.SizeDelta(rect, anim.vector2Value, duration);
                    break;
                case AnimationType.CanvasGroupAlpha:
                    handle = hasFromValue ? RTween.Alpha(canvasGroup, anim.fromFloatValue, anim.floatValue, duration) : RTween.Alpha(canvasGroup, anim.floatValue, duration);
                    break;
                case AnimationType.Color:
                    handle = CreateColorTween(target, anim, hasFromValue, duration);
                    break;
                case AnimationType.Alpha:
                    handle = CreateAlphaTween(target, anim, hasFromValue, duration);
                    break;
                case AnimationType.MaterialColor:
                    {
                        Material material = GetMaterial(target);
                        handle = hasFromValue
                            ? RTween.Color(material, anim.fromColorValue, anim.colorValue, duration)
                            : RTween.Color(material, anim.colorValue, duration);
                        break;
                    }
                case AnimationType.MaterialAlpha:
                    {
                        Material material = GetMaterial(target);
                        handle = hasFromValue
                            ? RTween.Alpha(material, anim.fromFloatValue, anim.floatValue, duration)
                            : RTween.Alpha(material, anim.floatValue, duration);
                        break;
                    }
                case AnimationType.CameraFOV:
                    handle = hasFromValue ? RTween.FieldOfView(camera, anim.fromFloatValue, anim.floatValue, duration) : RTween.FieldOfView(camera, anim.floatValue, duration);
                    break;
                case AnimationType.CameraOrthoSize:
                    handle = hasFromValue ? RTween.OrthographicSize(camera, anim.fromFloatValue, anim.floatValue, duration) : RTween.OrthographicSize(camera, anim.floatValue, duration);
                    break;
                case AnimationType.AudioVolume:
                    handle = hasFromValue ? RTween.Volume(audio, anim.fromFloatValue, anim.floatValue, duration) : RTween.Volume(audio, anim.floatValue, duration);
                    break;
                case AnimationType.AudioPitch:
                    handle = hasFromValue ? RTween.Pitch(audio, anim.fromFloatValue, anim.floatValue, duration) : RTween.Pitch(audio, anim.floatValue, duration);
                    break;
                case AnimationType.LightIntensity:
                    handle = hasFromValue ? RTween.Intensity(light, anim.fromFloatValue, anim.floatValue, duration) : RTween.Intensity(light, anim.floatValue, duration);
                    break;
                case AnimationType.LightColor:
                    handle = hasFromValue
                        ? RTween.Color(light, anim.fromColorValue, anim.colorValue, duration)
                        : RTween.Color(light, anim.colorValue, duration);
                    break;
            }

            if (!handle.IsActive) return handle;

            handle.SetEase(anim.easeType)
                  .SetDelay(anim.delay)
                  .SetRepeat(anim.repeatCount, anim.repeatType)
                  .SetUpdateType(anim.updateType)
                  .SetUseUnscaledTime(anim.useUnscaledTime);

            if (anim.onStart != null && anim.onStart.GetPersistentEventCount() > 0)
                handle.OnStart(anim.onStart.Invoke);

            if (anim.onUpdate != null && anim.onUpdate.GetPersistentEventCount() > 0)
                handle.OnUpdate(anim.onUpdate.Invoke);

            if (anim.onComplete != null && anim.onComplete.GetPersistentEventCount() > 0)
                handle.OnComplete(anim.onComplete.Invoke);

            anim.handle = handle;
            return handle;
        }

        static Material GetMaterial(Component target)
        {
            Renderer renderer = target as Renderer;
            return renderer != null ? renderer.material : null;
        }

        TweenHandle CreateColorTween(Component target, TweenAnimation anim, bool hasFromValue, float duration)
        {
            Color from = anim.fromColorValue;
            Color to = anim.colorValue;

            if (target is Image image)
                return hasFromValue ? RTween.Color(image, from, to, duration) : RTween.Color(image, to, duration);
            if (target is Text text)
                return hasFromValue ? RTween.Color(text, from, to, duration) : RTween.Color(text, to, duration);
            if (target is TMP_Text tmp)
                return hasFromValue ? RTween.Color(tmp, from, to, duration) : RTween.Color(tmp, to, duration);
            if (target is SpriteRenderer sprite)
                return hasFromValue ? RTween.Color(sprite, from, to, duration) : RTween.Color(sprite, to, duration);
            if (target is Light light)
                return hasFromValue ? RTween.Color(light, from, to, duration) : RTween.Color(light, to, duration);
            if (target is Renderer renderer)
            {
                Material material = renderer.material;
                return hasFromValue ? RTween.Color(material, from, to, duration) : RTween.Color(material, to, duration);
            }

            Debug.LogWarning($"RTweenAnimator: no color component found on {target.name}.", target);
            return default;
        }

        TweenHandle CreateAlphaTween(Component target, TweenAnimation anim, bool hasFromValue, float duration)
        {
            float from = anim.fromFloatValue;
            float to = anim.floatValue;

            if (target is Image image)
                return hasFromValue ? RTween.Alpha(image, from, to, duration) : RTween.Alpha(image, to, duration);
            if (target is Text text)
                return hasFromValue ? RTween.Alpha(text, from, to, duration) : RTween.Alpha(text, to, duration);
            if (target is TMP_Text tmp)
                return hasFromValue ? RTween.Alpha(tmp, from, to, duration) : RTween.Alpha(tmp, to, duration);
            if (target is SpriteRenderer sprite)
                return hasFromValue ? RTween.Alpha(sprite, from, to, duration) : RTween.Alpha(sprite, to, duration);
            if (target is CanvasGroup canvasGroup)
                return hasFromValue ? RTween.Alpha(canvasGroup, from, to, duration) : RTween.Alpha(canvasGroup, to, duration);
            if (target is Renderer renderer)
            {
                Material material = renderer.material;
                return hasFromValue ? RTween.Alpha(material, from, to, duration) : RTween.Alpha(material, to, duration);
            }

            Debug.LogWarning($"RTweenAnimator: no alpha component found on {target.name}.", target);
            return default;
        }

        Component GetTargetComponent(AnimationType type)
        {
            switch (type)
            {
                case AnimationType.Move:
                case AnimationType.MoveX:
                case AnimationType.MoveY:
                case AnimationType.MoveZ:
                case AnimationType.LocalMove:
                case AnimationType.LocalMoveX:
                case AnimationType.LocalMoveY:
                case AnimationType.LocalMoveZ:
                case AnimationType.Rotation:
                case AnimationType.LocalRotation:
                case AnimationType.RotationEuler:
                case AnimationType.LocalRotationEuler:
                case AnimationType.Scale:
                case AnimationType.ScaleX:
                case AnimationType.ScaleY:
                case AnimationType.ScaleZ:
                case AnimationType.Jump:
                    return transform;

                case AnimationType.UIMove:
                case AnimationType.UIMoveX:
                case AnimationType.UIMoveY:
                case AnimationType.SizeDelta:
                    return GetComponent<RectTransform>();

                case AnimationType.CanvasGroupAlpha:
                    return GetComponent<CanvasGroup>();

                case AnimationType.Color:
                case AnimationType.Alpha:
                    {
                        Component component = GetComponent<Image>();
                        if (component == null) component = GetComponent<Text>();
                        if (component == null) component = GetComponent<TMP_Text>();
                        if (component == null) component = GetComponent<SpriteRenderer>();
                        if (component == null) component = GetComponent<Renderer>();
                        if (component == null) component = GetComponent<CanvasGroup>();
                        return component;
                    }

                case AnimationType.MaterialColor:
                case AnimationType.MaterialAlpha:
                    return GetComponent<Renderer>();

                case AnimationType.CameraFOV:
                case AnimationType.CameraOrthoSize:
                    return GetComponent<Camera>();

                case AnimationType.AudioVolume:
                case AnimationType.AudioPitch:
                    return GetComponent<AudioSource>();

                case AnimationType.LightIntensity:
                case AnimationType.LightColor:
                    return GetComponent<Light>();

                default:
                    return null;
            }
        }
    }
}
