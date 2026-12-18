using NUnit.Framework;
using UnityEngine;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Replay and scrub helpers: <see cref="TweenHandle.Restart"/> rewinds a live tween so it can run again, and
    /// <see cref="TweenHandle.Scrub"/> previews any point of the timeline without firing the tween's callbacks.
    /// </summary>
    /// <remarks>
    /// Every test steps manually, so a scrub or restart is the only thing that can move a value.
    /// </remarks>
    public class RTweenReplayScrubTests : TweenTestBase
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
            RTweenConfig.ManualUpdate = true;
        }

        [TearDown]
        public void TearDownManual()
        {
            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the test left tweens running");
            RTween.KillAll();
            RTweenConfig.ManualUpdate = false;
        }

        // ---------------------------------------------------------------- restart

        [Test]
        public void Restart_ReplaysFromTheBeginning()
        {
            GameObject target = NewTarget("RestartFromStart");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            RTween.Tick(0.75f);
            AssertAreApproximatelyEqual(0.75f, tween.Progress, 0.0001f);

            tween.Restart();

            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.0001f, "Restart did not snap back to the start value");
            AssertAreApproximatelyEqual(0f, tween.Progress, 0.0001f);
            Assert.That(tween.IsActive, Is.True);

            RTween.Tick(0.25f);
            AssertAreApproximatelyEqual(0.25f, tween.Progress, 0.0001f, "the replayed tween did not run from the beginning");

            tween.Kill();
        }

        [Test]
        public void Restart_ReFiresOnStart()
        {
            GameObject target = NewTarget("RestartOnStart");
            int starts = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).OnStart(() => starts++);

            RTween.Tick(0.25f);
            Assert.That(starts, Is.EqualTo(1));

            tween.Restart();
            RTween.Tick(0.25f);

            Assert.That(starts, Is.EqualTo(2), "OnStart did not fire again after Restart");

            tween.Kill();
        }

        [Test]
        public void Restart_ReArmsCompletionAfterScrubbingToTheEnd()
        {
            GameObject target = NewTarget("RestartCompletion");
            int completions = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .OnComplete(() => completions++);

            tween.Scrub(1f);
            Assert.That(completions, Is.EqualTo(0), "scrubbing to the end must not fire OnComplete");

            tween.Restart();
            Assert.That(tween.IsActive, Is.True);
            Assert.That(tween.IsPaused, Is.False, "Restart should resume a scrubbed tween");

            RTween.Tick(1f);
            Assert.That(completions, Is.EqualTo(1), "the replayed tween never completed");
        }

        [Test]
        public void Restart_ReplaysASequenceFromItsFirstStep()
        {
            GameObject target = NewTarget("RestartSequence");
            int calls = 0;

            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, Vector3.zero, new Vector3(1f, 0f, 0f), 0.2f).SetEase(EaseType.Linear))
                .Call(() => calls++)
                .Add(RTween.Move(target.transform, new Vector3(1f, 0f, 0f), Vector3.zero, 0.2f).SetEase(EaseType.Linear))
                .Play();

            RTween.Tick(0.3f);
            Assert.That(calls, Is.EqualTo(1), "the callback step did not run on the first pass");

            sequence.Restart();

            Assert.That(calls, Is.EqualTo(1), "the callback ran again during the restart instead of when its time came");
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.001f, "the sequence did not rewind its first step");

            RTween.Tick(0.3f);
            Assert.That(calls, Is.EqualTo(2), "the callback did not run again after the sequence restarted");

            RTween.KillAll();
        }

        [Test]
        public void Restart_OnAFinishedTweenIsSafeButDoesNothing()
        {
            GameObject target = NewTarget("RestartFinished");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            RTween.Tick(1f);
            Assert.That(tween.IsActive, Is.False);

            // A tween that finished has been released and pooled, so it cannot be restarted - only ignored.
            Assert.That(() => tween.Restart(), Throws.Nothing);
            Assert.That(tween.IsActive, Is.False);
        }

        // ---------------------------------------------------------------- scrub

        [Test]
        public void Scrub_MovesTheValueWithoutFiringCallbacks()
        {
            GameObject target = NewTarget("ScrubQuiet");
            int starts = 0;
            int updates = 0;
            int completions = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .OnStart(() => starts++)
                .OnUpdate(() => updates++)
                .OnComplete(() => completions++);

            tween.Scrub(0.5f);

            AssertAreApproximatelyEqual(0.5f, target.transform.position.x, 0.0001f);
            Assert.That(starts, Is.EqualTo(0), "scrubbing fired OnStart");
            Assert.That(updates, Is.EqualTo(0), "scrubbing fired OnUpdate");
            Assert.That(completions, Is.EqualTo(0), "scrubbing fired OnComplete");

            tween.Kill();
        }

        [Test]
        public void Scrub_HoldsTheTweenInPlace()
        {
            GameObject target = NewTarget("ScrubHold");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            tween.Scrub(0.25f);
            Assert.That(tween.IsPaused, Is.True, "scrubbing should hold the tween still");

            RTween.Tick(0.5f);

            AssertAreApproximatelyEqual(0.25f, target.transform.position.x, 0.0001f, "a scrubbed tween kept advancing");
            AssertAreApproximatelyEqual(0.25f, tween.Progress, 0.0001f);

            tween.Kill();
        }

        [Test]
        public void Scrub_ResumeContinuesFromTheScrubbedPosition()
        {
            GameObject target = NewTarget("ScrubResume");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            tween.Scrub(0.75f);
            tween.Resume();

            RTween.Tick(0.25f);

            Assert.That(tween.IsActive, Is.False, "the resumed tween did not reach its end");
            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.0001f);
        }

        [Test]
        public void Scrub_ToTheEndAppliesTheEndValueWithoutCompleting()
        {
            GameObject target = NewTarget("ScrubEnd");
            int completions = 0;

            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f)
                .SetEase(EaseType.Linear)
                .OnComplete(() => completions++);

            tween.Scrub(1f);

            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.0001f);
            Assert.That(completions, Is.EqualTo(0), "scrubbing must not fire OnComplete");
            Assert.That(tween.IsActive, Is.True, "scrubbing must not remove the tween");

            tween.Kill();
        }

        [Test]
        public void Scrub_FeedsCustomValueTweens()
        {
            float sampled = -1f;
            TweenHandle tween = RTween.Value(0f, 10f, 1f, v => sampled = v).SetEase(EaseType.Linear);

            tween.Scrub(0.3f);
            AssertAreApproximatelyEqual(3f, sampled, 0.0001f, "the custom value callback did not receive the scrubbed value");

            tween.Scrub(0.8f);
            AssertAreApproximatelyEqual(8f, sampled, 0.0001f);

            tween.Kill();
        }

        [Test]
        public void Scrub_OnAFinishedTweenIsSafe()
        {
            GameObject target = NewTarget("ScrubFinished");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            RTween.Tick(1f);
            Assert.That(tween.IsActive, Is.False);

            Assert.That(() => tween.Scrub(0.5f), Throws.Nothing);
            Assert.That(tween.IsActive, Is.False);
        }

        [Test]
        public void Scrub_DoesNotAllocate()
        {
            GameObject target = NewTarget("ScrubAlloc");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            long allocated = MeasureAllocations(() => tween.Scrub(0.5f));

            Assert.That(allocated, Is.EqualTo(0), $"scrubbing allocated {allocated} bytes");

            tween.Kill();
        }

        [Test]
        public void Scrub_StaticWrapperMatchesTheHandleMethods()
        {
            GameObject target = NewTarget("ScrubStatic");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            RTween.Scrub(tween, 0.25f);
            AssertAreApproximatelyEqual(0.25f, target.transform.position.x, 0.0001f);
            Assert.That(tween.IsPaused, Is.True);

            RTween.Restart(tween);
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.0001f);

            tween.Kill();
        }
    }
}
