using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Sequence builder behaviour: Add/Wait/Call ordering, parallel and absolute placement, one-shot semantics.
    /// </summary>
    public class TweenSequenceTests : TweenTestBase
    {
        GameObject NewTarget(string name)
        {
            GameObject go = new GameObject(name);
            go.hideFlags = HideFlags.HideAndDontSave;
            return go;
        }

        [UnityTest]
        public IEnumerator Sequence_AddRunsStepsOneAfterAnother()
        {
            yield return RunWithCleanup(StepsRunOneAfterAnother());
        }

        IEnumerator StepsRunOneAfterAnother()
        {
            GameObject target = NewTarget("SeqAdd");
            bool firstDone = false;
            bool secondDone = false;
            bool sequenceDone = false;

            // Explicit start values keep the second step independent of when the first one actually ran.
            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, Vector3.zero, new Vector3(2f, 0f, 0f), 0.2f).SetEase(EaseType.Linear).OnComplete(() => firstDone = true))
                .Add(RTween.Move(target.transform, new Vector3(2f, 0f, 0f), Vector3.zero, 0.2f).SetEase(EaseType.Linear).OnComplete(() => secondDone = true))
                .Play();

            sequence.OnComplete(() => sequenceDone = true);

            Assert.That(sequence.IsActive, Is.True, "the sequence handle is not active");
            AssertAreApproximatelyEqual(0.4f, sequence.Duration);

            // Half way through, exactly the first step must be done and the second one be on its way back.
            yield return RunForSeconds(0.25f);
            Assert.That(firstDone, Is.True, "the first step was not finished after its duration");
            Assert.That(secondDone, Is.False, "the second step started before the first one ended");
            Assert.That(target.transform.position.x, Is.InRange(1f, 2f), "the second step did not start from the first one's end value");

            yield return RunForSeconds(0.35f);
            Assert.That(secondDone, Is.True, "the second step never completed");
            Assert.That(sequenceDone, Is.True, "the sequence completion callback never ran");
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator Sequence_WaitLeavesAGap()
        {
            yield return RunWithCleanup(WaitLeavesGap());
        }

        IEnumerator WaitLeavesGap()
        {
            GameObject target = NewTarget("SeqWait");
            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, Vector3.zero, new Vector3(1f, 0f, 0f), 0.1f).SetEase(EaseType.Linear))
                .Wait(0.3f)
                .Add(RTween.Move(target.transform, new Vector3(1f, 0f, 0f), new Vector3(2f, 0f, 0f), 0.1f).SetEase(EaseType.Linear))
                .Play();

            AssertAreApproximatelyEqual(0.5f, sequence.Duration);

            // After the first step (0.1s) the object holds still during the 0.3s gap.
            yield return RunForSeconds(0.25f);
            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.05f);

            yield return RunForSeconds(0.4f);
            AssertAreApproximatelyEqual(2f, target.transform.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator Sequence_CallFiresBetweenSteps()
        {
            yield return RunWithCleanup(CallFiresBetweenSteps());
        }

        IEnumerator CallFiresBetweenSteps()
        {
            GameObject target = NewTarget("SeqCall");
            int callbackCount = 0;

            RTween.Sequence()
                .Add(RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.1f).SetEase(EaseType.Linear))
                .Call(() => callbackCount++)
                .Play();

            yield return RunForSeconds(0.15f);
            Assert.That(callbackCount, Is.EqualTo(1), "the callback did not fire exactly once after the first step");
        }

        [UnityTest]
        public IEnumerator Sequence_WithRunsInParallel()
        {
            yield return RunWithCleanup(WithRunsInParallel());
        }

        IEnumerator WithRunsInParallel()
        {
            GameObject mover = NewTarget("SeqWithMove");
            GameObject rotator = NewTarget("SeqWithRotate");

            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(mover.transform, new Vector3(2f, 0f, 0f), 0.3f).SetEase(EaseType.Linear))
                .With(RTween.Scale(rotator.transform, new Vector3(2f, 2f, 2f), 0.3f).SetEase(EaseType.Linear))
                .Play();

            // Both steps share the same timeline slot, so the total stays 0.3s.
            AssertAreApproximatelyEqual(0.3f, sequence.Duration);

            yield return RunForSeconds(0.15f);
            AssertAreApproximatelyEqual(1f, mover.transform.position.x, 0.1f);
            AssertAreApproximatelyEqual(1.5f, rotator.transform.localScale.x, 0.1f);
        }

        [UnityTest]
        public IEnumerator Sequence_AtPlacesAStepAtAnAbsoluteTime()
        {
            yield return RunWithCleanup(AtPlacesAtAbsoluteTime());
        }

        IEnumerator AtPlacesAtAbsoluteTime()
        {
            GameObject target = NewTarget("SeqAt");

            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.1f).SetEase(EaseType.Linear))
                .At(0.4f, RTween.Move(target.transform, new Vector3(2f, 0f, 0f), 0.1f).SetEase(EaseType.Linear))
                .Play();

            AssertAreApproximatelyEqual(0.5f, sequence.Duration);

            // Between the first step and the absolute slot nothing moves the object.
            yield return RunForSeconds(0.3f);
            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.05f);

            yield return RunForSeconds(0.3f);
            AssertAreApproximatelyEqual(2f, target.transform.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator Sequence_CallAtFiresAtAnAbsoluteTime()
        {
            yield return RunWithCleanup(CallAtFiresAtAbsoluteTime());
        }

        IEnumerator CallAtFiresAtAbsoluteTime()
        {
            GameObject target = NewTarget("SeqCallAt");
            bool fired = false;

            RTween.Sequence()
                .Add(RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.1f).SetEase(EaseType.Linear))
                .CallAt(0.3f, () => fired = true)
                .Play();

            yield return RunForSeconds(0.2f);
            Assert.That(fired, Is.False, "CallAt fired too early");

            yield return RunForSeconds(0.2f);
            Assert.That(fired, Is.True, "CallAt never fired");
        }

        [UnityTest]
        public IEnumerator Sequence_KillingTheSequenceStopsEveryChild()
        {
            yield return RunWithCleanup(KillingSequenceStopsChildren());
        }

        IEnumerator KillingSequenceStopsChildren()
        {
            GameObject target = NewTarget("SeqKill");

            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, new Vector3(4f, 0f, 0f), 0.2f).SetEase(EaseType.Linear))
                .Add(RTween.Move(target.transform, new Vector3(8f, 0f, 0f), 0.2f).SetEase(EaseType.Linear))
                .Play();

            yield return RunForSeconds(0.1f);
            float midX = target.transform.position.x;
            Assert.That(midX, Is.GreaterThan(0.1f), "the sequence did not start its first child");

            sequence.Kill();
            Assert.That(sequence.IsActive, Is.False);
            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "children survived the sequence kill");

            yield return RunForSeconds(0.2f);
            AssertAreApproximatelyEqual(midX, target.transform.position.x, 0.001f);
        }

        [Test]
        public void Sequence_BuildersCanBeReusedAfterBeingReturnedToThePool()
        {
            GameObject target = NewTarget("SeqPool");

            for (int i = 0; i < 8; i++)
            {
                TweenSequence builder = RTween.Sequence();
                builder.Add(RTween.Move(target.transform, new Vector3(i + 1f, 0f, 0f), 0.01f));
                Assert.That(builder.Count, Is.EqualTo(1), "a pooled builder carried items over");
                AssertAreApproximatelyEqual(0.01f, builder.TotalDuration, 0.0001f);
                builder.Play();
            }
        }

        [Test]
        public void Sequence_TotalDurationAndCountReflectTheTimeline()
        {
            GameObject target = NewTarget("SeqInspect");

            TweenSequence builder = RTween.Sequence()
                .Add(RTween.Move(target.transform, Vector3.up, 0.2f))
                .Wait(0.1f)
                .Add(RTween.Move(target.transform, Vector3.down, 0.3f));

            Assert.That(builder.Count, Is.EqualTo(2));
            AssertAreApproximatelyEqual(0.6f, builder.TotalDuration, 0.001f);

            builder.Play();
        }
    }
}
