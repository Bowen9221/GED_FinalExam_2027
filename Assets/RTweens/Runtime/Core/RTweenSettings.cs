using System;
using UnityEngine;

namespace RG.Tweening
{
    /// <summary>
    /// Serializable animation settings that can be tweaked from the Inspector and passed to any
    /// <c>RTween</c> method without touching code.
    /// </summary>
    /// <example>
    /// <code>
    /// [SerializeField] RTweenSettings&lt;float&gt; slideSettings;
    ///
    /// void Open() => RTween.UIMoveY(panel, slideSettings);
    /// </code>
    /// </example>
    [Serializable]
    public struct RTweenSettings
    {
        [Tooltip("Animation duration in seconds.")]
        public float duration;

        [Tooltip("Delay in seconds before the animation starts.")]
        public float delay;

        [Tooltip("Extra delay after the last cycle before OnComplete is invoked.")]
        public float endDelay;

        [Tooltip("Easing used when no custom curve is set.")]
        public EaseType ease;

        [Tooltip("Optional custom easing curve. Takes precedence over 'ease'.")]
        public AnimationCurve easeCurve;

        [Tooltip("Number of extra repeats. 0 = play once, -1 = loop forever.")]
        public int repeatCount;

        [Tooltip("How the animation behaves when it repeats.")]
        public RepeatType repeatType;

        [Tooltip("Which Unity update phase drives the animation.")]
        public UpdateType updateType;

        [Tooltip("Ignore Time.timeScale.")]
        public bool useUnscaledTime;

        [Tooltip("Per-animation time scale. 1 = normal speed, negative plays backwards. 0 is treated as 1.")]
        public float timeScale;

        public RTweenSettings(float duration,
                              float delay = 0f,
                              EaseType ease = EaseType.OutQuad,
                              int repeatCount = 0,
                              RepeatType repeatType = RepeatType.Restart,
                              UpdateType updateType = UpdateType.Update,
                              bool useUnscaledTime = false,
                              float timeScale = 1f,
                              float endDelay = 0f)
        {
            this.duration = duration;
            this.delay = delay;
            this.endDelay = endDelay;
            this.ease = ease;
            this.easeCurve = null;
            this.repeatCount = repeatCount;
            this.repeatType = repeatType;
            this.updateType = updateType;
            this.useUnscaledTime = useUnscaledTime;
            this.timeScale = timeScale;
        }

        /// <summary>Settings with sane defaults for <paramref name="duration"/> seconds.</summary>
        public static RTweenSettings Default(float duration = 1f)
        {
            return new RTweenSettings(duration);
        }

        public bool HasCustomEase => easeCurve != null;
        public bool IsInfinite => repeatCount == -1;
        public float ResolvedTimeScale => timeScale == 0f ? 1f : timeScale;
    }

    /// <summary>
    /// Serializable animation settings carrying typed <c>startValue</c>/<c>endValue</c>, tweakable from the Inspector.
    /// </summary>
    [Serializable]
    public struct RTweenSettings<T>
    {
        [Tooltip("Target value of the animation.")]
        public T endValue;

        [Tooltip("When enabled, 'startValue' is used instead of the target's current value.")]
        public bool hasStartValue;

        [Tooltip("Explicit start value of the animation.")]
        public T startValue;

        public float duration;
        public float delay;
        public float endDelay;
        public EaseType ease;
        public AnimationCurve easeCurve;
        public int repeatCount;
        public RepeatType repeatType;
        public UpdateType updateType;
        public bool useUnscaledTime;
        public float timeScale;

        public RTweenSettings(T endValue,
                              float duration,
                              float delay = 0f,
                              EaseType ease = EaseType.OutQuad,
                              int repeatCount = 0,
                              RepeatType repeatType = RepeatType.Restart,
                              UpdateType updateType = UpdateType.Update,
                              bool useUnscaledTime = false,
                              float timeScale = 1f,
                              float endDelay = 0f)
        {
            this.endValue = endValue;
            this.startValue = default;
            this.hasStartValue = false;
            this.duration = duration;
            this.delay = delay;
            this.endDelay = endDelay;
            this.ease = ease;
            this.easeCurve = null;
            this.repeatCount = repeatCount;
            this.repeatType = repeatType;
            this.updateType = updateType;
            this.useUnscaledTime = useUnscaledTime;
            this.timeScale = timeScale;
        }

        /// <summary>
        /// Returns a copy that animates from <paramref name="startValue"/> when <paramref name="toEndValue"/> is
        /// true, and from the current value towards <paramref name="startValue"/> when it is false.
        /// </summary>
        /// <remarks>Handy for open/close or show/hide toggles that keep no direction state of their own.</remarks>
        public RTweenSettings<T> ForDirection(bool toEndValue)
        {
            RTweenSettings<T> copy = this;
            copy.startValue = toEndValue ? startValue : endValue;
            copy.endValue = toEndValue ? endValue : startValue;
            copy.hasStartValue = true;
            return copy;
        }

        /// <summary>Returns a copy with an explicit start value.</summary>
        public RTweenSettings<T> WithStartValue(T value)
        {
            RTweenSettings<T> copy = this;
            copy.startValue = value;
            copy.hasStartValue = true;
            return copy;
        }

        /// <summary>Returns a copy with extra repeats.</summary>
        public RTweenSettings<T> WithRepeat(int count, RepeatType type = RepeatType.Restart)
        {
            RTweenSettings<T> copy = this;
            copy.repeatCount = count;
            copy.repeatType = type;
            return copy;
        }

        /// <summary>Returns a copy that ignores <c>Time.timeScale</c>.</summary>
        public RTweenSettings<T> WithUnscaledTime(bool enabled = true)
        {
            RTweenSettings<T> copy = this;
            copy.useUnscaledTime = enabled;
            return copy;
        }

        /// <summary>Returns a copy driven by the given update phase.</summary>
        public RTweenSettings<T> WithUpdateType(UpdateType type)
        {
            RTweenSettings<T> copy = this;
            copy.updateType = type;
            return copy;
        }

        /// <summary>Returns a copy that uses a custom easing curve.</summary>
        public RTweenSettings<T> WithEase(AnimationCurve curve)
        {
            RTweenSettings<T> copy = this;
            copy.easeCurve = curve;
            return copy;
        }

        public bool HasCustomEase => easeCurve != null;
        public bool IsInfinite => repeatCount == -1;
        public float ResolvedTimeScale => timeScale == 0f ? 1f : timeScale;
    }

    /// <summary>
    /// Serializable shake/punch settings, tweakable from the Inspector.
    /// </summary>
    [Serializable]
    public struct RShakeSettings
    {
        [Tooltip("Amplitude per axis (units for position, degrees for rotation, scale factor for scale).")]
        public Vector3 strength;

        [Tooltip("Duration of the effect in seconds.")]
        public float duration;

        [Tooltip("Shakes per second. Higher values give a sharper, more nervous shake.")]
        public float frequency;

        [Tooltip("0 = all axes shake together, 1 = each axis shakes independently.")]
        public float randomness;

        [Tooltip("Fade the effect out towards the end.")]
        public bool enableFalloff;

        [Tooltip("Easing of the falloff.")]
        public EaseType falloffEase;

        [Tooltip("Easing applied between shake samples.")]
        public EaseType easeBetweenShakes;

        [Tooltip("Ignore Time.timeScale.")]
        public bool useUnscaledTime;

        public RShakeSettings(Vector3 strength, float duration, float frequency = 10f, float randomness = 1f,
                              bool enableFalloff = true, EaseType falloffEase = EaseType.Linear,
                              EaseType easeBetweenShakes = EaseType.OutQuad, bool useUnscaledTime = false)
        {
            this.strength = strength;
            this.duration = duration;
            this.frequency = frequency;
            this.randomness = randomness;
            this.enableFalloff = enableFalloff;
            this.falloffEase = falloffEase;
            this.easeBetweenShakes = easeBetweenShakes;
            this.useUnscaledTime = useUnscaledTime;
        }

        public RShakeSettings(Vector3 strength, float duration, float frequency, float randomness, bool enableFalloff)
            : this(strength, duration, frequency, randomness, enableFalloff, EaseType.Linear, EaseType.OutQuad, false)
        {
        }
    }
}
