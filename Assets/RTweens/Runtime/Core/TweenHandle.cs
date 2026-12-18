using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RG.Tweening
{
    /// <summary>
    /// Lightweight handle to a running tween. Returned by every <c>RTween</c> method; use it to control,
    /// query or await the animation.
    /// </summary>
    /// <remarks>
    /// The struct is a value type holding an id and an engine reference, so storing and passing it around
    /// never allocates. A handle becomes inactive as soon as the tween finishes or is killed.
    /// </remarks>
    [Serializable]
    public struct TweenHandle : IEquatable<TweenHandle>
    {
        internal int id;
        internal TweenEngine engine;

        // ---------------------------------------------------------------- state

        /// <summary>True while the tween is still running (not completed and not killed).</summary>
        public readonly bool IsActive
        {
            get
            {
                if (engine == null) return false;
                return engine.IsActive(id);
            }
        }

        /// <summary>Alias of <see cref="IsActive"/>.</summary>
        public readonly bool IsAlive => IsActive;

        /// <summary>Total lifetime of the tween in seconds, including delay and end delay.</summary>
        public readonly float Duration
        {
            get
            {
                if (engine == null) return 0f;
                return engine.GetDuration(id);
            }
        }

        /// <summary>Time elapsed since the tween started, including its delay.</summary>
        public readonly float ElapsedTime
        {
            get
            {
                if (engine == null) return 0f;
                return engine.GetElapsedTime(id);
            }
        }

        /// <summary>
        /// Normalized progress of the whole tween in the <c>0..1</c> range, including delay and end delay.
        /// Setting it scrubs the animation to that point.
        /// </summary>
        public readonly float Progress
        {
            get
            {
                if (engine == null) return 0f;
                return engine.GetProgress(id);
            }
        }

        /// <summary>Normalized progress of the current cycle in the <c>0..1</c> range.</summary>
        public readonly float InterpolationFactor
        {
            get
            {
                if (engine == null) return 0f;
                return engine.GetInterpolationFactor(id);
            }
        }

        /// <summary>Number of extra repeats of this tween. <c>-1</c> means it loops forever.</summary>
        public readonly int RepeatCount
        {
            get
            {
                if (engine == null) return 0;
                return engine.GetRepeatCount(id);
            }
        }

        /// <summary>True while the tween is paused. Can also be set.</summary>
        public readonly bool IsPaused
        {
            get
            {
                if (engine == null) return false;
                return engine.GetIsPaused(id);
            }
        }

        /// <summary>
        /// Per-tween time scale. <c>1</c> is normal speed, <c>2</c> is double speed, a negative value plays the
        /// animation backwards and <c>0</c> freezes it.
        /// </summary>
        public readonly float TimeScale
        {
            get
            {
                if (engine == null) return 1f;
                return engine.GetTimeScale(id);
            }
        }

        // ---------------------------------------------------------------- configuration

        /// <summary>Sets the easing function.</summary>
        public readonly TweenHandle SetEase(EaseType ease)
        {
            if (engine != null)
                engine.SetEase(id, ease);

            return this;
        }

        /// <summary>Sets a custom easing curve. Takes precedence over <see cref="SetEase(EaseType)"/>.</summary>
        public readonly TweenHandle SetEase(AnimationCurve curve)
        {
            if (engine != null)
                engine.SetEase(id, curve);

            return this;
        }

        /// <summary>Sets the delay in seconds before the tween starts.</summary>
        public readonly TweenHandle SetDelay(float delay)
        {
            if (engine != null)
                engine.SetDelay(id, delay);

            return this;
        }

        /// <summary>Sets an extra delay after the last cycle, before <c>OnComplete</c> is invoked.</summary>
        public readonly TweenHandle SetEndDelay(float endDelay)
        {
            if (engine != null)
                engine.SetEndDelay(id, endDelay);

            return this;
        }

        /// <summary>
        /// Sets repeat behaviour. <paramref name="count"/> is the number of <b>extra</b> plays:
        /// <c>0</c> plays once, <c>2</c> plays three times and <c>-1</c> loops forever.
        /// </summary>
        public readonly TweenHandle SetRepeat(int count, RepeatType repeatType = RepeatType.Restart)
        {
            if (engine != null)
                engine.SetRepeat(id, count, repeatType);

            return this;
        }

        /// <summary>Chooses which Unity update phase drives this tween.</summary>
        public readonly TweenHandle SetUpdateType(UpdateType updateType)
        {
            if (engine != null)
                engine.SetUpdateType(id, updateType);

            return this;
        }

        /// <summary>Makes the tween ignore <c>Time.timeScale</c> (useful for paused menus).</summary>
        public readonly TweenHandle SetUseUnscaledTime(bool useUnscaledTime = true)
        {
            if (engine != null)
                engine.SetUseUnscaledTime(id, useUnscaledTime);

            return this;
        }

        /// <summary>
        /// Sets a per-tween time scale. Negative values play the animation backwards, <c>0</c> freezes it.
        /// </summary>
        public readonly TweenHandle SetTimeScale(float timeScale)
        {
            if (engine != null)
                engine.SetTimeScale(id, timeScale);

            return this;
        }

        /// <summary>Jumps the animation to <paramref name="progress"/> (0..1) of its total duration.</summary>
        public readonly TweenHandle SetProgress(float progress)
        {
            if (engine != null)
                engine.SetProgress(id, progress);

            return this;
        }

        /// <summary>Jumps the animation to <paramref name="elapsedTime"/> seconds since it started.</summary>
        public readonly TweenHandle SetElapsedTime(float elapsedTime)
        {
            if (engine != null)
                engine.SetElapsedTime(id, elapsedTime);

            return this;
        }

        // ---------------------------------------------------------------- callbacks

        /// <summary>Invoked once when the tween starts (after its delay).</summary>
        public readonly TweenHandle OnStart(Action callback)
        {
            if (engine != null)
                engine.SetOnStart(id, callback);

            return this;
        }

        /// <summary>Invoked every frame while the animated value is updated.</summary>
        public readonly TweenHandle OnUpdate(Action callback)
        {
            if (engine != null)
                engine.SetOnUpdate(id, callback);

            return this;
        }

        /// <summary>Invoked once when every cycle of the tween has finished.</summary>
        public readonly TweenHandle OnComplete(Action callback)
        {
            if (engine != null)
                engine.SetOnComplete(id, callback);

            return this;
        }

        /// <summary>
        /// Invoked when the tween is removed without completing: killed explicitly, cleared by
        /// <see cref="RTween.KillAll()"/>, or dropped because its target was destroyed.
        /// </summary>
        /// <remarks>
        /// <c>OnKill</c> and <c>OnComplete</c> are mutually exclusive - a tween that finished never reports a kill.
        /// Use it to undo whatever the animation was driving (hide an impact effect, unlock input, restore a
        /// material) when it is cut short.
        /// </remarks>
        public readonly TweenHandle OnKill(Action callback)
        {
            if (engine != null)
                engine.SetOnKill(id, callback);

            return this;
        }

        // ---------------------------------------------------------------- control

        /// <summary>
        /// Rewinds the tween to its first frame and re-arms its callbacks, so the same handle can play again without
        /// allocating a replacement.
        /// </summary>
        /// <remarks>
        /// The start value is applied immediately, <c>OnStart</c>/<c>OnComplete</c> are armed again, and a paused
        /// tween is resumed. A sequence restarts from its first step; callback steps placed at time 0 run again as
        /// part of the restart.
        /// </remarks>
        public readonly void Restart()
        {
            if (engine != null)
                engine.Restart(id);
        }

        /// <summary>
        /// Moves the cursor to <paramref name="elapsedTime"/> seconds, applies the value and pauses the tween.
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="SetElapsedTime"/>, scrubbing mutes the tween's start/update/complete callbacks, so
        /// previewing a point on the timeline never triggers the animation's own side effects. The value is written
        /// normally, and custom value tweens (<c>RTween.Value</c>, <c>RTween.Custom</c>) still feed their callback.
        /// Call <see cref="Resume"/> to continue playing from the scrubbed position.
        /// </remarks>
        public readonly void Scrub(float elapsedTime)
        {
            if (engine != null)
                engine.Scrub(id, elapsedTime);
        }

        /// <summary>Stops the tween. When <paramref name="complete"/> is true it snaps to the end value first.</summary>
        public readonly void Kill(bool complete = false)
        {
            if (engine != null)
                engine.Kill(this, complete);
        }

        /// <summary>Instantly finishes the tween, applying its end value.</summary>
        public readonly void Complete()
        {
            if (engine != null)
                engine.Kill(this, true);
        }

        /// <summary>Pauses the tween. Time spent paused does not count towards its duration.</summary>
        public readonly void Pause()
        {
            if (engine != null)
                engine.Pause(this);
        }

        /// <summary>Resumes a paused tween.</summary>
        public readonly void Resume()
        {
            if (engine != null)
                engine.Resume(this);
        }

        // ---------------------------------------------------------------- settings helpers

        /// <summary>Applies a serializable <see cref="RTweenSettings"/> block to this tween.</summary>
        public readonly TweenHandle Configure(RTweenSettings settings)
        {
            if (engine == null) return this;

            if (settings.easeCurve != null)
                SetEase(settings.easeCurve);
            else if (settings.ease != EaseType.OutQuad)
                SetEase(settings.ease);

            if (settings.delay != 0f) SetDelay(settings.delay);
            if (settings.endDelay != 0f) SetEndDelay(settings.endDelay);
            if (settings.repeatCount != 0) SetRepeat(settings.repeatCount, settings.repeatType);
            if (settings.updateType != UpdateType.Update) SetUpdateType(settings.updateType);
            if (settings.useUnscaledTime) SetUseUnscaledTime(true);

            float scale = settings.ResolvedTimeScale;
            if (scale != 1f) SetTimeScale(scale);

            return this;
        }

        /// <summary>Applies a serializable <see cref="RTweenSettings{T}"/> block to this tween.</summary>
        public readonly TweenHandle Configure<T>(RTweenSettings<T> settings)
        {
            if (engine == null) return this;

            if (settings.easeCurve != null)
                SetEase(settings.easeCurve);
            else if (settings.ease != EaseType.OutQuad)
                SetEase(settings.ease);

            if (settings.delay != 0f) SetDelay(settings.delay);
            if (settings.endDelay != 0f) SetEndDelay(settings.endDelay);
            if (settings.repeatCount != 0) SetRepeat(settings.repeatCount, settings.repeatType);
            if (settings.updateType != UpdateType.Update) SetUpdateType(settings.updateType);
            if (settings.useUnscaledTime) SetUseUnscaledTime(true);

            float scale = settings.ResolvedTimeScale;
            if (scale != 1f) SetTimeScale(scale);

            return this;
        }

        // ---------------------------------------------------------------- async / coroutine

        /// <summary>
        /// Enables <c>await</c> on this handle without allocating a Task.
        /// </summary>
        /// <example>
        /// <code>
        /// await RTween.Move(transform, target, 1f);
        /// </code>
        /// </example>
        public readonly TweenAwaiter GetAwaiter()
        {
            return new TweenAwaiter(this);
        }

        /// <summary>
        /// Returns a <see cref="CustomYieldInstruction"/> so the tween can be awaited from a coroutine
        /// without allocating a <c>WaitForSeconds</c>.
        /// </summary>
        /// <example>
        /// <code>
        /// yield return RTween.Move(transform, target, 1f).AsYieldInstruction();
        /// </code>
        /// </example>
        public readonly RTweenYieldInstruction AsYieldInstruction()
        {
            return new RTweenYieldInstruction(this);
        }

        // ---------------------------------------------------------------- equality

        public readonly bool Equals(TweenHandle other)
        {
            return id == other.id && ReferenceEquals(engine, other.engine);
        }

        public readonly override bool Equals(object obj)
        {
            return obj is TweenHandle other && Equals(other);
        }

        public readonly override int GetHashCode()
        {
            unchecked
            {
                int hash = id;
                if (engine != null) hash = (hash * 397) ^ engine.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(TweenHandle left, TweenHandle right) => left.Equals(right);

        public static bool operator !=(TweenHandle left, TweenHandle right) => !left.Equals(right);

        public readonly override string ToString()
        {
            return IsActive ? $"TweenHandle(#{id}, active)" : $"TweenHandle(#{id}, inactive)";
        }
    }

    /// <summary>
    /// Zero-allocation awaiter for <see cref="TweenHandle"/>. Completed continuations are forwarded to the
    /// tween's completion callback instead of the thread pool, so this works on every platform - including WebGL.
    /// </summary>
    public struct TweenAwaiter : INotifyCompletion
    {
        readonly TweenHandle handle;

        public TweenAwaiter(TweenHandle handle)
        {
            this.handle = handle;
        }

        public readonly bool IsCompleted => !handle.IsActive;

        public readonly void OnCompleted(Action continuation)
        {
            if (continuation == null) return;

            if (!handle.IsActive)
            {
                continuation();
            }
            else
            {
                handle.OnComplete(continuation);
            }
        }

        public readonly void GetResult() { }
    }

    /// <summary>
    /// Coroutine yield instruction that waits for an <see cref="TweenHandle"/> to finish.
    /// </summary>
    public sealed class RTweenYieldInstruction : CustomYieldInstruction
    {
        readonly TweenHandle handle;

        public RTweenYieldInstruction(TweenHandle handle)
        {
            this.handle = handle;
        }

        /// <summary>The handle being awaited.</summary>
        public TweenHandle Handle => handle;

        public override bool keepWaiting => handle.IsActive;
    }
}
