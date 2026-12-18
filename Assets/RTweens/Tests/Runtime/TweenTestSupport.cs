using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Shared plumbing for the RTween test suite. Derive test fixtures from this class.
    /// </summary>
    /// <remarks>
    /// RTween advances its animations inside <c>MonoBehaviour.Update</c>, so plain unit tests cannot drive it.
    /// These helpers run assertions inside a Unity coroutine while the engine's own Update loop ticks the tweens,
    /// and <see cref="RunWithCleanup"/> makes "no active tween survives the test" a leak check for every test.
    /// </remarks>
    public abstract class TweenTestBase
    {
        /// <summary>Epsilon for float comparisons that passed through the tween evaluator.</summary>
        protected const float TimeEpsilon = 0.06f;

        [SetUp]
        public void BaseSetUp()
        {
            RTween.KillAll();
            RTweenConfig.WarnOnZeroDuration = false;
            RTweenConfig.MaxActiveTweens = 1000;
            // Frame-driven tests rely on the engine advancing itself; the manual-stepping fixture flips this on
            // (and restores it) so the two styles never interfere.
            RTweenConfig.ManualUpdate = false;
        }

        protected static void AssertAreApproximatelyEqual(float expected, float actual, float tolerance = TimeEpsilon)
        {
            Assert.That(actual, Is.EqualTo(expected).Within(tolerance));
        }

        protected static void AssertAreApproximatelyEqual(float expected, float actual, float tolerance, string message)
        {
            Assert.That(actual, Is.EqualTo(expected).Within(tolerance), message);
        }

        protected static void AssertIsAlmostOne(float value, float tolerance = TimeEpsilon)
        {
            Assert.That(value, Is.EqualTo(1f).Within(tolerance));
        }

        protected static void AssertIsAlmostOne(float value, float tolerance, string message)
        {
            Assert.That(value, Is.EqualTo(1f).Within(tolerance), message);
        }

        protected static void AssertIsAlmostZero(float value, float tolerance = TimeEpsilon)
        {
            Assert.That(value, Is.EqualTo(0f).Within(tolerance));
        }

        protected static void AssertIsAlmostZero(float value, float tolerance, string message)
        {
            Assert.That(value, Is.EqualTo(0f).Within(tolerance), message);
        }

        /// <summary>
        /// Runs <paramref name="onTick"/> once per frame for at least <paramref name="seconds"/> of unscaled time
        /// while the engine's Update loop advances the tweens, then runs <paramref name="onEnd"/> once.
        /// </summary>
        protected static IEnumerator RunForSeconds(float seconds, Action onTick = null, Action onEnd = null)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                onTick?.Invoke();
            }

            onEnd?.Invoke();
        }

        /// <summary>
        /// Measures the managed bytes <paramref name="body"/> allocates on the calling thread.
        /// </summary>
        /// <remarks>
        /// Unity's own player loop allocates on the main thread every frame, so a meaningful "zero allocation"
        /// assertion can only cover a block that runs without a frame boundary (never a coroutine yield).
        /// The body runs twice: once to warm the pools and JIT the code, once to be measured. The body must
        /// therefore be idempotent and must release whatever it creates, otherwise the second run would grow the
        /// engine's collections and allocate by itself.
        /// </remarks>
        protected static long MeasureAllocations(Action body)
        {
            body();
            long before = GC.GetAllocatedBytesForCurrentThread();
            body();
            return GC.GetAllocatedBytesForCurrentThread() - before;
        }

        /// <summary>
        /// Steps the test body through a coroutine and afterwards verifies that the test left nothing running
        /// (no surviving tweens), which doubles as a leak check for every test.
        /// </summary>
        protected static IEnumerator RunWithCleanup(IEnumerator body)
        {
            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "a previous test leaked tweens into this one");

            while (body.MoveNext())
            {
                yield return body.Current;
            }

            RTween.KillAll();

            // The engine removes tweens during its own Update; one frame later the books must be balanced.
            yield return null;
            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the test left tweens running");
        }
    }
}
