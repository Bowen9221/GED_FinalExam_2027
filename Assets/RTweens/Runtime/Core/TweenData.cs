using System;
using System.Collections.Generic;
using UnityEngine;

namespace RG.Tweening
{
    /// <summary>
    /// Mutable state of a single running tween. Instances are pooled through <see cref="TweenDataPool"/>.
    /// </summary>
    /// <remarks>
    /// Concrete typed fields are used instead of <c>object</c> values so that animating Vector3/Vector2/float/
    /// Quaternion/Color/Rect never boxes.
    /// </remarks>
    internal class TweenData
    {
        // ---------------------------------------------------------------- target
        public object target;
        public UnityEngine.Object unityTarget;
        public bool isUnityObject;

        // ---------------------------------------------------------------- typed values
        public float startFloat;
        public float endFloat;

        public Vector2 startVector2;
        public Vector2 endVector2;

        public Vector3 startVector3;
        public Vector3 endVector3;

        public Vector4 startVector4;
        public Vector4 endVector4;

        public Quaternion startQuaternion;
        public Quaternion endQuaternion;

        public Color startColor;
        public Color endColor;

        public Rect startRect;
        public Rect endRect;

        public int startInt;
        public int endInt;

        /// <summary>True when the caller supplied an explicit start value instead of reading the current one.</summary>
        public bool hasStartValue;

        // ---------------------------------------------------------------- timing
        public float duration;
        public float elapsedTotal;
        public float delay;
        public float endDelay;
        public float timeScale = 1f;
        public bool useUnscaledTime;
        public UpdateType updateType;

        // ---------------------------------------------------------------- behaviour
        public TweenType type;
        public EaseType ease = EaseType.OutQuad;
        public AnimationCurve customEaseCurve;

        /// <summary>Number of extra repeats. 0 = play once, -1 = loop forever.</summary>
        public int repeatCount;
        public RepeatType repeatType;

        public bool isPaused;
        public bool isStarted;
        public bool completeFired;
        /// <summary>True once the kill callback was fired, so a tween is never reported as killed twice.</summary>
        public bool killFired;

        // ---------------------------------------------------------------- callbacks
        public Action onStart;
        public Action onUpdate;
        public Action onComplete;
        /// <summary>Invoked when the tween is removed without completing (killed, cleared or its target destroyed).</summary>
        public Action onKill;

        public Action<float> floatCallback;
        public Action<Vector2> vector2Callback;
        public Action<Vector3> vector3Callback;
        public Action<Vector4> vector4Callback;
        public Action<Color> colorCallback;
        public Action<Quaternion> quaternionCallback;
        public Action<Rect> rectCallback;

        // ---------------------------------------------------------------- sequences
        public bool isInSequence;
        public bool isSequence;
        public int sequenceId = -1;
        public List<TweenSequence.SequenceItem> sequenceItems;

        // ---------------------------------------------------------------- jump
        public float jumpPower;
        public int numJumps;

        // ---------------------------------------------------------------- shake / punch
        public Vector3 shakeStrength;
        public float shakeFrequency;
        public float shakeRandomness;
        public bool shakeFalloff;
        public EaseType shakeEaseBetween;
        public EaseType shakeFalloffEase;
        public int shakeSeed;
        public float punchElasticity = 1f;
        public Vector3 shakeBaseVector3;
        public Vector2 shakeBaseVector2;
        public Quaternion shakeBaseQuaternion;

        // ---------------------------------------------------------------- material property block
        public int propertyId;
        public MaterialPropertyValueType propertyValueType;
        public float propStartFloat;
        public float propEndFloat;
        public Color propStartColor;
        public Color propEndColor;
        public Vector4 propStartVector;
        public Vector4 propEndVector;
        public Renderer propertyRenderer;
        public MaterialPropertyBlock propertyBlock;

        // ---------------------------------------------------------------- diagnostics
        public float creationTime;

        public void Reset()
        {
            target = null;
            unityTarget = null;
            isUnityObject = false;

            startFloat = 0f;
            endFloat = 0f;

            startVector2 = Vector2.zero;
            endVector2 = Vector2.zero;

            startVector3 = Vector3.zero;
            endVector3 = Vector3.zero;

            startVector4 = Vector4.zero;
            endVector4 = Vector4.zero;

            startQuaternion = Quaternion.identity;
            endQuaternion = Quaternion.identity;

            startColor = Color.clear;
            endColor = Color.clear;

            startRect = default;
            endRect = default;

            startInt = 0;
            endInt = 0;

            hasStartValue = false;

            duration = 0f;
            elapsedTotal = 0f;
            delay = 0f;
            endDelay = 0f;
            timeScale = 1f;
            useUnscaledTime = false;
            updateType = UpdateType.Update;

            type = default;
            ease = EaseType.OutQuad;
            customEaseCurve = null;

            repeatCount = 0;
            repeatType = RepeatType.Restart;

            isPaused = false;
            isStarted = false;
            completeFired = false;
            killFired = false;

            onStart = null;
            onUpdate = null;
            onComplete = null;
            onKill = null;

            floatCallback = null;
            vector2Callback = null;
            vector3Callback = null;
            vector4Callback = null;
            colorCallback = null;
            quaternionCallback = null;
            rectCallback = null;

            isInSequence = false;
            isSequence = false;
            sequenceId = -1;
            sequenceItems = null;

            jumpPower = 0f;
            numJumps = 0;

            shakeStrength = Vector3.zero;
            shakeFrequency = 0f;
            shakeRandomness = 0f;
            shakeFalloff = false;
            shakeEaseBetween = EaseType.OutQuad;
            shakeFalloffEase = EaseType.Linear;
            shakeSeed = 0;
            punchElasticity = 1f;
            shakeBaseVector3 = Vector3.zero;
            shakeBaseVector2 = Vector2.zero;
            shakeBaseQuaternion = Quaternion.identity;

            propertyId = 0;
            propertyValueType = MaterialPropertyValueType.Float;
            propStartFloat = 0f;
            propEndFloat = 0f;
            propStartColor = Color.clear;
            propEndColor = Color.clear;
            propStartVector = Vector4.zero;
            propEndVector = Vector4.zero;
            propertyRenderer = null;
            // propertyBlock is intentionally kept: it is re-used by the pool so material
            // property block animations stay allocation free after the first use.
            if (propertyBlock != null)
            {
                propertyBlock.Clear();
            }

            creationTime = 0f;
        }

        // ---------------------------------------------------------------- helpers

        /// <summary>Number of cycles this tween plays in total. <see cref="int.MaxValue"/> means infinite.</summary>
        public int TotalCycles => repeatCount == -1 ? int.MaxValue : repeatCount + 1;

        /// <summary>Duration of all cycles (excluding delay and end delay). Infinite for looping tweens.</summary>
        public float ActiveDuration
        {
            get
            {
                if (repeatCount == -1) return float.PositiveInfinity;
                return duration * (repeatCount + 1);
            }
        }

        /// <summary>Total lifetime including delay and end delay.</summary>
        public float TotalDuration
        {
            get
            {
                float active = ActiveDuration;
                if (float.IsPositiveInfinity(active)) return float.PositiveInfinity;
                return delay + active + endDelay;
            }
        }
    }
}
