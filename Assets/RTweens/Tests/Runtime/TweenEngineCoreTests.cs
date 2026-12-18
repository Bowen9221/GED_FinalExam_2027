using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Core engine behaviour: lifecycle, delays, time scale, repeats, easing and diagnostics.
    /// </summary>
    /// <remarks>
    /// Every test animates a <see cref="GameObject"/>'s position through <see cref="RTween.Move"/> and inspects
    /// the result through the <see cref="TweenHandle"/> API, so the public contract is what is under test.
    /// </remarks>
    public class TweenEngineCoreTests : TweenTestBase
    {
        GameObject NewTarget(string name)
        {
            GameObject go = new GameObject(name);
            go.hideFlags = HideFlags.HideAndDontSave;
            return go;
        }

        // ---------------------------------------------------------------- lifecycle

        [UnityTest]
        public IEnumerator Tween_CompletesAfterItsDuration_AndReachesTheEndValue()
        {
            yield return RunWithCleanup(CompletesAfterItsDuration());
        }

        IEnumerator CompletesAfterItsDuration()
        {
            GameObject target = NewTarget("MoveBasics");
            Vector3 end = new Vector3(10f, 0f, 0f);
            bool completed = false;

            TweenHandle tween = RTween.Move(target.transform, end, 0.3f)
                .SetEase(EaseType.Linear)
                .OnComplete(() => completed = true);

            Assert.That(tween.IsActive, Is.True, "a fresh tween must be active");
            AssertAreApproximatelyEqual(0.3f, tween.Duration);

            Assert.That(completed, Is.False, "OnComplete fired before the tween finished");
            yield return RunForSeconds(0.5f);

            Assert.That(completed, Is.True, "OnComplete never fired");
            Assert.That(tween.IsActive, Is.False, "the tween is still active after completing");
            AssertAreApproximatelyEqual(end.x, target.transform.position.x);
        }

        [UnityTest]
        public IEnumerator Tween_ProgressAndInterpolationFactor_StayInsideZeroToOne()
        {
            yield return RunWithCleanup(ProgressStaysInsideZeroToOne());
        }

        IEnumerator ProgressStaysInsideZeroToOne()
        {
            GameObject target = NewTarget("ProgressRange");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(4f, 0f, 0f), 0.4f);

            float lastProgress = 0f;
            bool monotonic = true;
            bool inRange = true;

            yield return RunForSeconds(0.2f, () =>
            {
                float progress = tween.Progress;
                if (progress < lastProgress - 0.02f) monotonic = false;
                if (progress < 0f || progress > 1f) inRange = false;
                lastProgress = progress;
            });

            Assert.That(inRange, Is.True, "progress left the 0..1 range");
            Assert.That(monotonic, Is.True, "progress went backwards while the tween advanced");
            Assert.That(target.transform.position.x, Is.GreaterThan(0f), "the tween never moved the target");
        }

        [UnityTest]
        public IEnumerator Tween_ProgressReflectsTimeElapsed()
        {
            yield return RunWithCleanup(ProgressReflectsTime());
        }

        IEnumerator ProgressReflectsTime()
        {
            GameObject target = NewTarget("ProgressValue");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(5f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.5f);

            // Half way through a linear tween, roughly half the distance is covered.
            AssertAreApproximatelyEqual(0.5f, tween.Progress);
            AssertAreApproximatelyEqual(2.5f, target.transform.position.x);
        }

        [UnityTest]
        public IEnumerator Tween_SetProgressScrubsTheValue()
        {
            yield return RunWithCleanup(ScrubsValue());
        }

        IEnumerator ScrubsValue()
        {
            GameObject target = NewTarget("Scrub");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(8f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            tween.SetProgress(0.75f);
            AssertAreApproximatelyEqual(0.75f, tween.Progress);
            AssertAreApproximatelyEqual(6f, target.transform.position.x);

            tween.SetProgress(0f);
            AssertAreApproximatelyEqual(0f, target.transform.position.x);

            tween.SetProgress(1f);
            AssertAreApproximatelyEqual(8f, target.transform.position.x);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Tween_WithStartValue_StartsFromTheGivenValue()
        {
            yield return RunWithCleanup(StartsFromGivenValue());
        }

        IEnumerator StartsFromGivenValue()
        {
            GameObject target = NewTarget("FromTo");
            target.transform.position = new Vector3(100f, 0f, 0f);

            TweenHandle tween = RTween.Move(target.transform, Vector3.zero, new Vector3(2f, 0f, 0f), 0.5f);

            // The first evaluated value comes from the explicit start, not from the object's current position.
            yield return RunForSeconds(0.1f);
            Assert.That(target.transform.position.x, Is.LessThan(1.5f), "the tween did not start from the explicit start value");

            yield return RunForSeconds(0.5f);
            AssertIsAlmostOne(tween.Progress);
            AssertAreApproximatelyEqual(2f, target.transform.position.x);
        }

        [UnityTest]
        public IEnumerator Tween_CanBeKilled()
        {
            yield return RunWithCleanup(KillStopsTheTween());
        }

        IEnumerator KillStopsTheTween()
        {
            GameObject target = NewTarget("Kill");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(6f, 0f, 0f), 1f);

            tween.Kill();
            Assert.That(tween.IsActive, Is.False, "the handle is still active after Kill");

            float xBefore = target.transform.position.x;
            yield return RunForSeconds(0.25f);
            AssertAreApproximatelyEqual(xBefore, target.transform.position.x, 0.001f);

            Assert.That(RTween.GetTweenCount(target.transform), Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Tween_KillWithComplete_JumpsToTheEndValue()
        {
            yield return RunWithCleanup(KillCompleteJumpsToEnd());
        }

        IEnumerator KillCompleteJumpsToEnd()
        {
            GameObject target = NewTarget("KillComplete");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(7f, 0f, 0f), 1f);

            tween.Kill(true);
            AssertAreApproximatelyEqual(7f, target.transform.position.x, 0.001f);
            Assert.That(tween.IsActive, Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Tween_CompleteFiresOnCompleteAndJumpsToTheEnd()
        {
            yield return RunWithCleanup(CompleteJumpsToEnd());
        }

        IEnumerator CompleteJumpsToEnd()
        {
            GameObject target = NewTarget("CompleteNow");
            bool completed = false;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(3f, 0f, 0f), 1f)
                .OnComplete(() => completed = true);

            tween.Complete();

            Assert.That(completed, Is.True, "Complete() did not fire OnComplete");
            AssertAreApproximatelyEqual(3f, target.transform.position.x, 0.001f);
            yield return null;
        }

        // ---------------------------------------------------------------- callbacks

        [UnityTest]
        public IEnumerator Tween_CallbacksFireInTheRightOrder()
        {
            yield return RunWithCleanup(CallbacksFireInTheRightOrder());
        }

        IEnumerator CallbacksFireInTheRightOrder()
        {
            GameObject target = NewTarget("CallbackOrder");
            int order = 0;
            int startOrder = -1;
            int updateOrder = -1;
            int completeOrder = -1;
            int updateCount = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.3f)
                .OnStart(() => startOrder = order++)
                .OnUpdate(() =>
                {
                    if (updateOrder < 0) updateOrder = order++;
                    updateCount++;
                })
                .OnComplete(() => completeOrder = order++);

            yield return RunForSeconds(0.5f);

            Assert.That(startOrder, Is.EqualTo(0), "OnStart did not fire first");
            Assert.That(updateOrder, Is.EqualTo(1), "OnUpdate did not fire between start and complete");
            Assert.That(completeOrder, Is.EqualTo(2), "OnComplete did not fire last");
            Assert.That(updateCount, Is.GreaterThan(0), "OnUpdate never fired");
        }

        // ---------------------------------------------------------------- delays

        [UnityTest]
        public IEnumerator Tween_StartDelayHoldsTheStartValue()
        {
            yield return RunWithCleanup(DelayHoldsStartValue());
        }

        IEnumerator DelayHoldsStartValue()
        {
            GameObject target = NewTarget("Delay");
            bool started = false;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(4f, 0f, 0f), 0.4f)
                .SetDelay(0.3f)
                .OnStart(() => started = true);

            yield return RunForSeconds(0.15f);

            Assert.That(started, Is.False, "OnStart fired during the delay");
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.001f);

            yield return RunForSeconds(0.6f);
            Assert.That(started, Is.True, "OnStart never fired");
            AssertAreApproximatelyEqual(4f, target.transform.position.x);
        }

        [UnityTest]
        public IEnumerator Tween_EndDelayDelaysTheCompletion()
        {
            yield return RunWithCleanup(EndDelayDelaysCompletion());
        }

        IEnumerator EndDelayDelaysCompletion()
        {
            GameObject target = NewTarget("EndDelay");
            bool completed = false;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(4f, 0f, 0f), 0.3f)
                .SetEndDelay(0.3f)
                .OnComplete(() => completed = true);

            // The value must be settled before the end delay passes, but the callback must wait for it.
            yield return RunForSeconds(0.4f);

            Assert.That(completed, Is.False, "OnComplete fired before the end delay elapsed");
            AssertAreApproximatelyEqual(4f, target.transform.position.x, 0.01f);

            yield return RunForSeconds(0.3f);
            Assert.That(completed, Is.True, "OnComplete never fired after the end delay");
        }

        // ---------------------------------------------------------------- time control

        [UnityTest]
        public IEnumerator Tween_TimeScaleSpeedsTheTweenUp()
        {
            yield return RunWithCleanup(TimeScaleSpeedsUp());
        }

        IEnumerator TimeScaleSpeedsUp()
        {
            GameObject target = NewTarget("TimeScale");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(5f, 0f, 0f), 1f)
                .SetTimeScale(3f)
                .SetEase(EaseType.Linear);

            // A 1s tween running at 3x must be finished long before one second of real time has passed.
            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False, "a 3x time scale did not finish a 1s tween within 0.4s");
            AssertAreApproximatelyEqual(5f, target.transform.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator Tween_NegativeTimeScaleRewindsToTheStart()
        {
            yield return RunWithCleanup(NegativeTimeScaleRewinds());
        }

        IEnumerator NegativeTimeScaleRewinds()
        {
            GameObject target = NewTarget("Rewind");
            bool completed = false;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(5f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .OnComplete(() => completed = true);

            yield return RunForSeconds(0.5f);
            AssertAreApproximatelyEqual(2.5f, target.transform.position.x, 0.3f);
            Assert.That(completed, Is.False, "the tween completed while running forwards");

            // A negative time scale rewinds the tween to its start value and then completes there, exactly like a
            // tween that ran past its end value.
            tween.SetTimeScale(-1f);
            yield return RunForSeconds(0.6f);

            Assert.That(tween.IsActive, Is.False, "a rewound tween never finished");
            Assert.That(completed, Is.True, "a rewound tween never fired OnComplete");
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.01f);
        }

        [UnityTest]
        public IEnumerator Tween_UnscaledTimeKeepsRunningWhenTheGameIsPaused()
        {
            yield return RunWithCleanup(UnscaledTimeKeepsRunning());
        }

        IEnumerator UnscaledTimeKeepsRunning()
        {
            GameObject target = NewTarget("Unscaled");
            float originalScale = Time.timeScale;

            try
            {
                // Pausing the game must freeze scaled tweens but not unscaled ones.
                Time.timeScale = 0f;

                TweenHandle scaled = RTween.Move(target.transform, new Vector3(10f, 0f, 0f), 0.3f);
                TweenHandle unscaled = RTween.Move(target.transform, new Vector3(-10f, 0f, 0f), 0.3f).SetUseUnscaledTime();

                float waited = 0f;
                while (unscaled.IsActive && waited < 3f)
                {
                    yield return null;
                    waited += Time.unscaledDeltaTime;
                }

                Assert.That(unscaled.IsActive, Is.False, "the unscaled tween was blocked while the game was paused");
                Assert.That(scaled.IsActive, Is.True, "the scaled tween must not advance while Time.timeScale is 0");
            }
            finally
            {
                Time.timeScale = originalScale;
            }
        }

        // ---------------------------------------------------------------- repeats

        [UnityTest]
        public IEnumerator Tween_RepeatRestartReturnsToTheStartEachCycle()
        {
            yield return RunWithCleanup(RepeatRestart());
        }

        IEnumerator RepeatRestart()
        {
            GameObject target = NewTarget("RepeatRestart");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(2f, 0f, 0f), 0.2f)
                .SetEase(EaseType.Linear)
                .SetRepeat(2, RepeatType.Restart); // 3 cycles total = 0.6s

            AssertAreApproximatelyEqual(0.6f, tween.Duration);

            yield return RunForSeconds(0.3f); // inside the second cycle
            Assert.That(tween.IsActive, Is.True, "the tween ended before all repeats ran");
            Assert.That(target.transform.position.x, Is.LessThan(1.2f), "the second cycle did not restart from the beginning");

            yield return RunForSeconds(0.5f);
            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(2f, target.transform.position.x);
        }

        [UnityTest]
        public IEnumerator Tween_RepeatYoyoMirrorsTheEasedValue()
        {
            yield return RunWithCleanup(RepeatYoyo());
        }

        IEnumerator RepeatYoyo()
        {
            GameObject target = NewTarget("RepeatYoyo");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(3f, 0f, 0f), 0.2f)
                .SetEase(EaseType.Linear)
                .SetRepeat(1, RepeatType.Yoyo); // 2 cycles: there and back

            yield return RunForSeconds(0.5f);

            Assert.That(tween.IsActive, Is.False);
            // A yoyo ends where it began.
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.01f);
        }

        [UnityTest]
        public IEnumerator Tween_RepeatIncrementalKeepsGrowing()
        {
            yield return RunWithCleanup(RepeatIncremental());
        }

        IEnumerator RepeatIncremental()
        {
            GameObject target = NewTarget("RepeatIncremental");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.2f)
                .SetEase(EaseType.Linear)
                .SetRepeat(1, RepeatType.Incremental); // 0->1, 1->2

            yield return RunForSeconds(0.5f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(2f, target.transform.position.x, 0.01f);
        }

        [UnityTest]
        public IEnumerator Tween_RepeatRewindPlaysTheSecondCycleBackwards()
        {
            yield return RunWithCleanup(RepeatRewind());
        }

        IEnumerator RepeatRewind()
        {
            GameObject target = NewTarget("RepeatRewind");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(2f, 0f, 0f), 0.2f)
                .SetEase(EaseType.Linear)
                .SetRepeat(1, RepeatType.Rewind); // 0->2, then backwards 2->0

            // Halfway into the second cycle the tween should be near the middle, moving towards the start.
            yield return RunForSeconds(0.3f);

            Assert.That(tween.IsActive, Is.True, "the rewind cycle finished too early");
            float midX = target.transform.position.x;
            Assert.That(midX, Is.GreaterThan(0.2f), "the rewind cycle started from the start value instead of the end value");
            Assert.That(midX, Is.LessThan(1.8f), "the rewind cycle is not moving back towards the start");

            yield return RunForSeconds(0.4f);
            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.01f);
        }

        [UnityTest]
        public IEnumerator Tween_InfiniteYoyoKeepsLooping()
        {
            yield return RunWithCleanup(InfiniteYoyo());
        }

        IEnumerator InfiniteYoyo()
        {
            GameObject target = NewTarget("Infinite");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.25f)
                .SetEase(EaseType.Linear)
                .SetRepeat(-1, RepeatType.Yoyo);

            Assert.That(tween.Duration, Is.EqualTo(float.PositiveInfinity), "an infinite tween reported a finite duration");

            float minX = float.MaxValue;
            float maxX = float.MinValue;

            yield return RunForSeconds(0.55f, () =>
            {
                float x = target.transform.position.x;
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
            });

            Assert.That(tween.IsActive, Is.True, "an infinite tween stopped by itself");
            Assert.That(maxX, Is.GreaterThan(0.8f), "the yoyo never reached the end value");
            Assert.That(minX, Is.LessThan(0.2f), "the yoyo never returned to the start value");
            Assert.That(tween.RepeatCount, Is.EqualTo(-1));
        }

        // ---------------------------------------------------------------- easing

        [Test]
        public void Easing_OutBackOvershootsButSettlesAtOne()
        {
            float overshoot = EaseProbe(EaseType.OutBack, 0.7f);
            Assert.That(overshoot, Is.GreaterThan(1f), "OutBack did not overshoot");

            float settled = EaseProbe(EaseType.OutBack, 1f);
            AssertIsAlmostOne(settled, 0.001f);
        }

        [Test]
        public void Easing_AllEaseTypesStartAtZeroAndEndAtOne()
        {
            // Key edge cases from every family; Bounce/Elastic have non-monotonic middles but pinned ends.
            EaseType[] eases =
            {
                EaseType.Linear,
                EaseType.InQuad, EaseType.OutQuad, EaseType.InOutQuad,
                EaseType.InCubic, EaseType.OutCubic,
                EaseType.InExpo, EaseType.OutExpo,
                EaseType.InCirc, EaseType.OutCirc,
                EaseType.InBack, EaseType.OutBack,
                EaseType.InElastic, EaseType.OutElastic,
                EaseType.InBounce, EaseType.OutBounce
            };

            foreach (EaseType ease in eases)
            {
                AssertIsAlmostZero(EaseProbe(ease, 0f), 0.001f);
                AssertIsAlmostOne(EaseProbe(ease, 1f), 0.001f);
            }
        }

        /// <summary>Animates a custom value with the given ease and returns the interpolated factor at <paramref name="t"/>.</summary>
        static float EaseProbe(EaseType ease, float t)
        {
            float captured = 0f;
            TweenHandle probe = RTween.Value(0f, 1f, 1f, v => captured = v);
            probe.SetEase(ease);
            probe.SetElapsedTime(Mathf.Clamp01(t));
            probe.Kill();
            return captured;
        }

        // ---------------------------------------------------------------- diagnostics

        [UnityTest]
        public IEnumerator Diagnostics_CountersTrackTheTweenLifecycle()
        {
            yield return RunWithCleanup(CountersTrackLifecycle());
        }

        IEnumerator CountersTrackLifecycle()
        {
            GameObject target = NewTarget("Diagnostics");

            long createdBefore = RTween.TotalCreated;
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.3f);

            Assert.That(RTween.ActiveTweenCount, Is.GreaterThanOrEqualTo(1));
            Assert.That(RTween.TotalCreated, Is.GreaterThan(createdBefore));
            Assert.That(RTween.MaxActiveTweens, Is.GreaterThanOrEqualTo(RTween.ActiveTweenCount));
            Assert.That(RTween.IsPaused, Is.False);

            RTween.Pause(tween);
            AssertIsAlmostOne((float)RTween.PausedTweenCount / RTween.ActiveTweenCount, 0.01f);

            yield return RunForSeconds(0.2f);
            Assert.That(tween.IsActive, Is.True, "a paused tween finished anyway");

            long completedBefore = RTween.TotalCompleted;
            RTween.Resume(tween);
            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False);
            Assert.That(RTween.TotalCompleted, Is.GreaterThan(completedBefore), "a completed tween was not counted");
        }

        [UnityTest]
        public IEnumerator Diagnostics_GetActiveTweensListsRunningTweens()
        {
            yield return RunWithCleanup(ListsRunningTweens());
        }

        IEnumerator ListsRunningTweens()
        {
            GameObject target = NewTarget("Snapshot");

            TweenHandle a = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.3f);
            TweenHandle b = RTween.Move(target.transform, new Vector3(0f, 1f, 0f), 0.4f);

            var buffer = new System.Collections.Generic.List<RTweenInfo>();
            RTween.GetActiveTweens(buffer);

            Assert.That(buffer.Count, Is.GreaterThanOrEqualTo(2));
            bool foundBoth = false;
            foreach (RTweenInfo info in buffer)
            {
                if (info.Handle == a || info.Handle == b) foundBoth = true;
                Assert.That(info.Duration, Is.GreaterThan(0f));
                Assert.That(info.Progress, Is.InRange(0f, 1f));
            }

            Assert.That(foundBoth, Is.True, "GetActiveTweens did not report both running tweens");
            Assert.That(RTween.GetTweenCount(target.transform), Is.GreaterThanOrEqualTo(2));

            b.Kill();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Diagnostics_GlobalPauseAndResumeWork()
        {
            yield return RunWithCleanup(GlobalPauseAndResume());
        }

        IEnumerator GlobalPauseAndResume()
        {
            GameObject target = NewTarget("GlobalPause");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.3f);

            RTween.PauseAll();
            Assert.That(RTween.IsPaused, Is.True);

            yield return RunForSeconds(0.2f);
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.001f);
            Assert.That(tween.IsActive, Is.True);

            RTween.ResumeAll();
            Assert.That(RTween.IsPaused, Is.False);

            yield return RunForSeconds(0.4f);
            Assert.That(tween.IsActive, Is.False, "the tween did not finish after ResumeAll");
        }

        // ---------------------------------------------------------------- configuration

        [Test]
        public void Config_MaxActiveTweensRejectsNewTweens()
        {
            int original = RTweenConfig.MaxActiveTweens;
            try
            {
                GameObject target = new GameObject("Limit");
                target.hideFlags = HideFlags.HideAndDontSave;

                RTweenConfig.MaxActiveTweens = 1;
                TweenHandle first = RTween.Move(target.transform, Vector3.up, 10f);
                Assert.That(first.IsActive, Is.True, "the first tween was rejected even though the limit was free");

                // Going over the limit is reported as an error, never thrown.
                LogAssert.Expect(LogType.Error, new Regex("reached the configured limit"));
                TweenHandle second = RTween.Move(target.transform, Vector3.up, 10f);
                Assert.That(second.IsActive, Is.False, "a tween was created beyond the configured limit");
            }
            finally
            {
                RTweenConfig.MaxActiveTweens = original;
                RTween.KillAll();
            }
        }

        [Test]
        public void Config_PrewarmPoolFillsThePool()
        {
            int before = RTween.PooledTweenCount;
            RTweenConfig.PreWarmPool(before + 16);

            Assert.That(RTween.PooledTweenCount, Is.GreaterThanOrEqualTo(before + 16));
        }

        [UnityTest]
        public IEnumerator Config_ZeroDurationTweenCompletesOnTheNextUpdate()
        {
            yield return RunWithCleanup(ZeroDurationCompletes());
        }

        IEnumerator ZeroDurationCompletes()
        {
            bool completed = false;
            TweenHandle tween = RTween.Value(0f, 1f, 0f, _ => { }).OnComplete(() => completed = true);

            Assert.That(completed, Is.False, "a zero duration tween completed before the engine ticked");
            Assert.That(tween.IsActive, Is.True);

            yield return RunForSeconds(0.05f);

            Assert.That(completed, Is.True, "a zero duration tween never completed");
            Assert.That(tween.IsActive, Is.False);
        }
    }
}
