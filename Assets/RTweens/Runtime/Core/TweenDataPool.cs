using System.Collections.Generic;
using UnityEngine;

namespace RG.Tweening
{
    /// <summary>
    /// Zero-allocation object pools used by the runtime. All pools are cleared on subsystem registration
    /// so that domain reloads / play mode restarts never leak state.
    /// </summary>
    internal static class TweenDataPool
    {
        static readonly Stack<TweenData> pool = new Stack<TweenData>(256);

        /// <summary>Number of pooled (reusable) TweenData instances. Used by the debugger window.</summary>
        public static int Count => pool.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetPool()
        {
            pool.Clear();
        }

        public static TweenData Get()
        {
            return pool.Count > 0 ? pool.Pop() : new TweenData();
        }

        /// <summary>Allocates up to <paramref name="count"/> states ahead of time so runtime creation never allocates.</summary>
        public static void Prewarm(int count)
        {
            for (int i = pool.Count; i < count; i++)
            {
                pool.Push(new TweenData());
            }
        }

        public static void Release(TweenData data)
        {
            if (data == null) return;

            if (data.sequenceItems != null)
            {
                SequenceItemListPool.Release(data.sequenceItems);
            }

            data.Reset();
            pool.Push(data);
        }
    }

    /// <summary>Pool for the <see cref="TweenSequence.SequenceItem"/> lists held by sequence tweens.</summary>
    internal static class SequenceItemListPool
    {
        static readonly Stack<List<TweenSequence.SequenceItem>> pool = new Stack<List<TweenSequence.SequenceItem>>(32);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetPool()
        {
            pool.Clear();
        }

        public static List<TweenSequence.SequenceItem> Get()
        {
            return pool.Count > 0 ? pool.Pop() : new List<TweenSequence.SequenceItem>(8);
        }

        /// <summary>Allocates up to <paramref name="count"/> lists ahead of time so runtime creation never allocates.</summary>
        public static void Prewarm(int count)
        {
            for (int i = pool.Count; i < count; i++)
            {
                pool.Push(new List<TweenSequence.SequenceItem>(8));
            }
        }

        public static void Release(List<TweenSequence.SequenceItem> list)
        {
            if (list == null) return;

            list.Clear();
            pool.Push(list);
        }
    }

    /// <summary>Pool for sequence builders so that creating sequences allocates no GC.</summary>
    internal static class TweenSequencePool
    {
        static readonly Stack<TweenSequence> pool = new Stack<TweenSequence>(32);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetPool()
        {
            pool.Clear();
        }

        public static TweenSequence Get()
        {
            return pool.Count > 0 ? pool.Pop() : new TweenSequence();
        }

        /// <summary>Allocates up to <paramref name="count"/> builders ahead of time so runtime creation never allocates.</summary>
        public static void Prewarm(int count)
        {
            for (int i = pool.Count; i < count; i++)
            {
                pool.Push(new TweenSequence());
            }
        }

        public static void Release(TweenSequence sequence)
        {
            if (sequence == null) return;

            sequence.ResetBuilder();
            pool.Push(sequence);
        }
    }
}
