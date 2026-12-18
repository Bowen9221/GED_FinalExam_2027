using System;
using System.Collections.Generic;
using UnityEngine;

namespace RG.Tweening
{
    /// <summary>
    /// Fluent builder for chaining multiple tweens with precise timing control.
    /// </summary>
    /// <remarks>
    /// A sequence is a <b>one-shot</b> object: build it, call <see cref="Play"/>, and don't touch it again.
    /// Builders are recycled internally (so creating sequences allocates no GC), which means holding on to a
    /// builder after <see cref="Play"/> and calling <see cref="Add"/> on it again leads to undefined behaviour.
    /// </remarks>
    /// <example>
    /// <code>
    /// RTween.Sequence()
    ///     .Add(RTween.Move(transform, Vector3.up * 2, 0.5f))
    ///     .Wait(0.2f)
    ///     .Add(RTween.Scale(transform, Vector3.one * 1.5f, 0.3f))
    ///     .Call(() => Debug.Log("Sequence step!"))
    ///     .Play();
    /// </code>
    /// </example>
    public class TweenSequence
    {
        internal readonly List<SequenceItem> items = new List<SequenceItem>(8);
        float currentTime;
        bool isPlaying;

        /// <summary>Duration of all items added so far, in seconds.</summary>
        public float TotalDuration => currentTime;

        /// <summary>Count of items in this sequence.</summary>
        public int Count => items.Count;

        /// <summary>
        /// Appends <paramref name="tween"/> so it starts when everything before it has finished.
        /// </summary>
        public TweenSequence Add(TweenHandle tween)
        {
            if (GuardPlayed()) return this;

            float duration = SequenceDuration(tween);
            items.Add(new SequenceItem
            {
                handle = tween,
                startTime = currentTime,
                duration = duration,
                type = SequenceType.Add
            });
            currentTime += duration;
            return this;
        }

        /// <summary>
        /// Advances the sequence timeline by <paramref name="interval"/> seconds without playing anything.
        /// </summary>
        public TweenSequence Wait(float interval)
        {
            if (GuardPlayed()) return this;

            if (interval < 0f) interval = 0f;
            currentTime += interval;
            return this;
        }

        /// <summary>
        /// Invokes <paramref name="callback"/> at the current point of the sequence timeline.
        /// </summary>
        public TweenSequence Call(Action callback)
        {
            if (GuardPlayed()) return this;

            items.Add(new SequenceItem
            {
                callback = callback,
                startTime = currentTime,
                type = SequenceType.Callback
            });
            return this;
        }

        /// <summary>
        /// Plays <paramref name="tween"/> at the same time as the previously added item (parallel).
        /// </summary>
        public TweenSequence With(TweenHandle tween)
        {
            if (GuardPlayed()) return this;

            float startTime = currentTime;
            if (items.Count > 0)
            {
                // Group with the item that was added last instead of with the end of the timeline.
                startTime = LastGroupStartTime();
            }

            float duration = SequenceDuration(tween);
            items.Add(new SequenceItem
            {
                handle = tween,
                startTime = startTime,
                duration = duration,
                type = SequenceType.With
            });
            currentTime = Mathf.Max(currentTime, startTime + duration);
            return this;
        }

        /// <summary>
        /// Plays <paramref name="tween"/> at the absolute <paramref name="time"/> of the sequence timeline.
        /// </summary>
        public TweenSequence At(float time, TweenHandle tween)
        {
            if (GuardPlayed()) return this;

            if (time < 0f) time = 0f;
            float duration = SequenceDuration(tween);
            items.Add(new SequenceItem
            {
                handle = tween,
                startTime = time,
                duration = duration,
                type = SequenceType.At
            });
            currentTime = Mathf.Max(currentTime, time + duration);
            return this;
        }

        /// <summary>
        /// Invokes <paramref name="callback"/> at the absolute <paramref name="time"/> of the sequence timeline.
        /// </summary>
        public TweenSequence CallAt(float time, Action callback)
        {
            if (GuardPlayed()) return this;

            if (time < 0f) time = 0f;
            items.Add(new SequenceItem
            {
                callback = callback,
                startTime = time,
                type = SequenceType.Callback
            });
            currentTime = Mathf.Max(currentTime, time);
            return this;
        }

        /// <summary>
        /// Starts this sequence and returns a <see cref="TweenHandle"/> to control it.
        /// </summary>
        public TweenHandle Play()
        {
            if (isPlaying)
            {
                Debug.LogWarning("RTween: this TweenSequence has already been played. Sequences are one-shot - create a new one with RTween.Sequence().");
                return default;
            }

            TweenHandle handle = TweenEngine.Instance.CreateSequence(this, currentTime);
            isPlaying = true;
            TweenSequencePool.Release(this);
            return handle;
        }

        float LastGroupStartTime()
        {
            return items[items.Count - 1].startTime;
        }

        bool GuardPlayed()
        {
            if (!isPlaying) return false;

            Debug.LogWarning("RTween: cannot modify a TweenSequence after Play(). Create a new sequence with RTween.Sequence().");
            return true;
        }

        static float SequenceDuration(TweenHandle tween)
        {
            if (tween.engine == null) return 0f;
            return tween.engine.GetTimelineDuration(tween.id);
        }

        internal void ResetBuilder()
        {
            items.Clear();
            currentTime = 0f;
            isPlaying = false;
        }

        /// <summary>
        /// One entry of a sequence timeline. Time values are absolute within the sequence.
        /// </summary>
        internal struct SequenceItem
        {
            public TweenHandle handle;
            public Action callback;
            public float startTime;
            public float duration;
            public SequenceType type;
            public bool hasStarted;
            public bool hasFired;
        }

        internal enum SequenceType
        {
            Add,
            With,
            At,
            Callback
        }
    }
}
