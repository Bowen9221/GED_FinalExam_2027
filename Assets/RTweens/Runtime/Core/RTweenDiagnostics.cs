using System.Collections.Generic;
using UnityEngine;

namespace RG.Tweening
{
    /// <summary>
    /// Global configuration for RTween. Set these once at startup (before creating animations).
    /// </summary>
    public static class RTweenConfig
    {
        const int DefaultMaxActiveTweens = 1000;

        static int maxActiveTweens = DefaultMaxActiveTweens;
        static bool warnOnZeroDuration = true;
        static bool manualUpdate;

        /// <summary>
        /// Hard cap on simultaneous tweens. Creating more than this logs an error and returns an inactive handle
        /// instead of degrading the frame rate silently.
        /// </summary>
        public static int MaxActiveTweens
        {
            get => maxActiveTweens;
            set => maxActiveTweens = value > 0 ? value : DefaultMaxActiveTweens;
        }

        /// <summary>Log a warning when an animation is created with a non-positive duration.</summary>
        public static bool WarnOnZeroDuration
        {
            get => warnOnZeroDuration;
            set => warnOnZeroDuration = value;
        }

        /// <summary>
        /// Stops the engine from advancing on its own so the caller drives time with <see cref="RTween.Tick(float)"/>.
        /// </summary>
        /// <remarks>
        /// Useful for deterministic simulation, replays, scrubbing and headless tests: the exact delta of every step
        /// is under your control instead of coming from the player loop. Set it back to <c>false</c> to let Unity
        /// drive the tweens again.
        /// </remarks>
        public static bool ManualUpdate
        {
            get => manualUpdate;
            set
            {
                manualUpdate = value;

                // Changing the mode re-arms the "ticking while the player loop is running" warning, so a caller
                // that switches back and forth still gets told when they make that mistake again.
                TweenEngine.ExistingInstance?.ResetManualTickWarning();
            }
        }

        /// <summary>
        /// Pre-allocates internal tween states, sequence builders and timeline lists so that the first animations
        /// of a level do not allocate. Call this once during startup with the peak tween count of your game.
        /// </summary>
        public static void PreWarmPool(int capacity)
        {
            TweenDataPool.Prewarm(capacity);
            TweenSequencePool.Prewarm(capacity);
            SequenceItemListPool.Prewarm(capacity);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            maxActiveTweens = DefaultMaxActiveTweens;
            warnOnZeroDuration = true;
            manualUpdate = false;
        }
    }

    /// <summary>
    /// Read-only snapshot of one running animation, used by the RTween Debugger window and by custom tooling.
    /// </summary>
    public struct RTweenInfo
    {
        /// <summary>Handle that can be passed back to <c>RTween.Pause</c>, <c>Resume</c> or <c>Kill</c>.</summary>
        public TweenHandle Handle;

        public int Id;

        /// <summary>Name of the animated property, for example <c>Position</c> or <c>Fade</c>.</summary>
        public string Type;
        public Object Target;
        public float Duration;
        public float Elapsed;
        public float Delay;
        public float TotalDuration;
        public float Progress;
        public float InterpolationFactor;
        public EaseType Ease;
        public int RepeatCount;
        public int CycleIndex;
        public RepeatType RepeatType;
        public bool IsPaused;
        public bool IsInSequence;
        public UpdateType UpdateType;
        public float TimeScale;
        public bool UseUnscaledTime;

        /// <summary>True when the animation loops forever.</summary>
        public bool IsInfinite => RepeatCount == -1;

        /// <summary>Human readable summary of the repetition configuration.</summary>
        public string RepeatLabel
        {
            get
            {
                if (RepeatCount == -1) return "\u221e";
                if (RepeatCount > 0) return $"\u00d7{CycleIndex + 1}/{RepeatCount + 1}";
                return string.Empty;
            }
        }
    }
}
