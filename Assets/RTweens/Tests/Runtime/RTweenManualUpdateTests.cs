using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Deterministic stepping through <see cref="RTweenConfig.ManualUpdate"/> and <see cref="RTween.Tick(float)"/>.
    /// </summary>
    /// <remarks>
    /// Every test here is synchronous - no frame is ever yielded - so Unity's player loop cannot advance a tween
    /// behind the test's back. That is what makes the exact-value assertions below safe.
    /// </remarks>
    public class RTweenManualUpdateTests : TweenTestBase
    {
        GameObject NewTarget(string name)
        {
            GameObject go = new GameObject(name);
            go.hideFlags = HideFlags.HideAndDontSave;
            return go;
        }

        [SetUp]
        public void SetUpManual()
        {
            // Runs after TweenTestBase.BaseSetUp, which restores the automatic loop for the other fixtures.
            RTweenConfig.ManualUpdate = true;
        }

        [TearDown]
        public void TearDownManual()
        {
            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the manual test left tweens running");
            RTween.KillAll();
            RTweenConfig.ManualUpdate = false;
        }

        // ---------------------------------------------------------------- stepping

        [Test]
        public void Manual_NothingAdvancesUntilTickIsCalled()
        {
            GameObject target = NewTarget("ManualIdle");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(5f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            Assert.That(tween.IsActive, Is.True);
            AssertAreApproximatelyEqual(0f, tween.Progress, 0.0001f);
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.0001f);

            tween.Kill();
        }

        [Test]
        public void Manual_TickAdvancesExactlyTheGivenDelta()
        {
            GameObject target = NewTarget("ManualExact");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(5f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            RTween.Tick(0.5f);
            AssertAreApproximatelyEqual(0.5f, tween.Progress, 0.0001f);
            AssertAreApproximatelyEqual(2.5f, target.transform.position.x, 0.0001f);
            Assert.That(tween.IsActive, Is.True, "half way through a 1s tween it must still be running");

            RTween.Tick(0.5f);
            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(5f, target.transform.position.x, 0.0001f);
        }

        [Test]
        public void Manual_ManyEqualStepsAccumulateWithoutDrift()
        {
            GameObject target = NewTarget("ManualSteps");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            for (int i = 0; i < 30; i++) RTween.Tick(1f / 60f);

            AssertAreApproximatelyEqual(0.5f, tween.Progress, 0.001f);
            Assert.That(tween.IsActive, Is.True);

            for (int i = 0; i < 30; i++) RTween.Tick(1f / 60f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.001f);
        }

        [Test]
        public void Manual_CompletionFiresOnTheTickThatFinishesTheTween()
        {
            GameObject target = NewTarget("ManualComplete");
            int completions = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.5f)
                .SetEase(EaseType.Linear)
                .OnComplete(() => completions++);

            RTween.Tick(0.25f);
            Assert.That(completions, Is.EqualTo(0), "the tween completed before its duration elapsed");

            RTween.Tick(0.25f);
            Assert.That(completions, Is.EqualTo(1), "the tween did not complete on the finishing tick");
            Assert.That(tween.IsActive, Is.False);

            RTween.Tick(1f);
            Assert.That(completions, Is.EqualTo(1), "a finished tween fired its completion twice");
        }

        // ---------------------------------------------------------------- time sources

        [Test]
        public void Manual_ScaledAndUnscaledDeltasAreIndependent()
        {
            GameObject scaledTarget = NewTarget("ManualScaled");
            GameObject unscaledTarget = NewTarget("ManualUnscaled");

            TweenHandle scaled = RTween.Move(scaledTarget.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);
            TweenHandle unscaled = RTween.Move(unscaledTarget.transform, new Vector3(1f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .SetUseUnscaledTime();

            // Only the unscaled clock moves.
            RTween.Tick(0f, 0.25f);
            AssertAreApproximatelyEqual(0f, scaled.Progress, 0.0001f, "a zero scaled delta still advanced a scaled tween");
            AssertAreApproximatelyEqual(0.25f, unscaled.Progress, 0.0001f);

            // Only the scaled clock moves.
            RTween.Tick(0.5f, 0f);
            AssertAreApproximatelyEqual(0.5f, scaled.Progress, 0.0001f);
            AssertAreApproximatelyEqual(0.25f, unscaled.Progress, 0.0001f, "a zero unscaled delta still advanced an unscaled tween");
            Assert.That(scaled.IsActive, Is.True);
            Assert.That(unscaled.IsActive, Is.True);

            RTween.KillAll();
        }

        [Test]
        public void Manual_TimeScaleMultipliesTheTickDelta()
        {
            GameObject target = NewTarget("ManualTimeScale");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .SetTimeScale(2f);

            RTween.Tick(0.25f);
            AssertAreApproximatelyEqual(0.5f, tween.Progress, 0.0001f);

            RTween.Tick(0.25f);
            Assert.That(tween.IsActive, Is.False, "a 2x tween should finish after 0.5s of ticks");
        }

        // ---------------------------------------------------------------- phases

        [Test]
        public void Manual_PhaseTickOnlyAdvancesThatPhase()
        {
            GameObject target = NewTarget("ManualPhase");
            TweenHandle late = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .SetUpdateType(UpdateType.LateUpdate);

            RTween.Tick(UpdateType.Update, 0.5f, 0.5f);
            AssertAreApproximatelyEqual(0f, late.Progress, 0.0001f, "an Update tick advanced a LateUpdate tween");

            RTween.Tick(UpdateType.LateUpdate, 0.5f, 0.5f);
            AssertAreApproximatelyEqual(0.5f, late.Progress, 0.0001f);

            late.Kill();
        }

        [Test]
        public void Manual_TickAdvancesEveryPhaseExactlyOnce()
        {
            GameObject a = NewTarget("ManualPhaseA");
            GameObject b = NewTarget("ManualPhaseB");
            GameObject c = NewTarget("ManualPhaseC");

            TweenHandle update = RTween.Move(a.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear).SetUpdateType(UpdateType.Update);
            TweenHandle late = RTween.Move(b.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear).SetUpdateType(UpdateType.LateUpdate);
            TweenHandle fixedStep = RTween.Move(c.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear).SetUpdateType(UpdateType.FixedUpdate);

            RTween.Tick(0.5f);

            // Half a second into a one second tween: every phase moved once. A phase advanced twice would sit at
            // the end value and be finished, so the IsActive checks below are the real assertion.
            AssertAreApproximatelyEqual(0.5f, update.Progress, 0.0001f);
            AssertAreApproximatelyEqual(0.5f, late.Progress, 0.0001f);
            AssertAreApproximatelyEqual(0.5f, fixedStep.Progress, 0.0001f);
            Assert.That(update.IsActive, Is.True, "the Update phase advanced twice");
            Assert.That(late.IsActive, Is.True, "the LateUpdate phase advanced twice");
            Assert.That(fixedStep.IsActive, Is.True, "the FixedUpdate phase advanced twice");

            RTween.KillAll();
        }

        // ---------------------------------------------------------------- misc

        [Test]
        public void Manual_DelayedCallFiresOnTheTickThatCrossesItsDelay()
        {
            int fired = 0;
            RTween.DelayedCall(0.5f, () => fired++);

            RTween.Tick(0.25f);
            Assert.That(fired, Is.EqualTo(0));

            RTween.Tick(0.25f);
            Assert.That(fired, Is.EqualTo(1));

            RTween.Tick(1f);
            Assert.That(fired, Is.EqualTo(1), "the delayed call fired twice");
        }

        [Test]
        public void Manual_TickingDoesNotAllocate()
        {
            GameObject target = NewTarget("ManualAlloc");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 100f).SetEase(EaseType.Linear);

            long allocated = MeasureAllocations(() => RTween.Tick(1f / 60f));

            Assert.That(tween.IsActive, Is.True);
            Assert.That(allocated, Is.EqualTo(0), $"ticking the engine allocated {allocated} bytes");

            tween.Kill();
        }

        [Test]
        public void Manual_TickingWhileAutomaticWarnsAndStillAdvances()
        {
            // Also re-arms the one-time warning, so this test does not depend on the order it runs in.
            RTweenConfig.ManualUpdate = false;

            GameObject target = NewTarget("ManualAutoWarn");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            LogAssert.Expect(LogType.Warning, new Regex("ManualUpdate is false"));
            RTween.Tick(0.5f);
            RTween.Tick(0.5f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.0001f);
        }
    }
}
