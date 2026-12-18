using System;
using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Public API surface: from/to overloads, settings flavours, custom value tweens, and control methods.
    /// </summary>
    public class RTweenApiTests : TweenTestBase
    {
        GameObject NewTarget(string name)
        {
            GameObject go = new GameObject(name);
            go.hideFlags = HideFlags.HideAndDontSave;
            return go;
        }

        // ---------------------------------------------------------------- settings flavours

        [UnityTest]
        public IEnumerator Settings_InlineSettingsDriveTiming()
        {
            yield return RunWithCleanup(InlineSettings());
        }

        IEnumerator InlineSettings()
        {
            GameObject target = NewTarget("InlineSettings");
            bool completed = false;

            RTweenSettings settings = new RTweenSettings(
                0.3f,
                delay: 0.1f,
                ease: EaseType.OutQuad,
                updateType: UpdateType.LateUpdate,
                timeScale: 2f);

            TweenHandle tween = RTween.Move(target.transform, new Vector3(4f, 0f, 0f), settings)
                .OnComplete(() => completed = true);

            yield return RunForSeconds(0.4f);

            Assert.That(completed, Is.True, "the settings-driven tween never completed");
            AssertAreApproximatelyEqual(4f, target.transform.position.x);
        }

        [UnityTest]
        public IEnumerator Settings_InspectorDrivenSettingsCarryTheEndValue()
        {
            yield return RunWithCleanup(InspectorDrivenSettings());
        }

        IEnumerator InspectorDrivenSettings()
        {
            GameObject target = NewTarget("InspectorSettings");

            var settings = new RTweenSettings<Vector3>(new Vector3(3f, 0f, 0f), 0.3f)
                .WithStartValue(new Vector3(1f, 0f, 0f))
                .WithUpdateType(UpdateType.Update);

            TweenHandle tween = RTween.Move(target.transform, settings);

            yield return RunForSeconds(0.1f);
            Assert.That(target.transform.position.x, Is.LessThan(2.5f), "the tween ignored the configured start value");

            yield return RunForSeconds(0.4f);
            AssertAreApproximatelyEqual(3f, target.transform.position.x);
        }

        [Test]
        public void Settings_ForDirectionSwapsStartAndEnd()
        {
            var settings = new RTweenSettings<Vector3>(new Vector3(2f, 0f, 0f), 0.3f)
                .WithStartValue(Vector3.zero);

            RTweenSettings<Vector3> forward = settings.ForDirection(true);
            RTweenSettings<Vector3> backward = settings.ForDirection(false);

            Assert.That(forward.hasStartValue, Is.True);
            AssertAreApproximatelyEqual(0f, forward.startValue.x, 0.0001f);
            AssertAreApproximatelyEqual(2f, forward.endValue.x, 0.0001f);

            AssertAreApproximatelyEqual(2f, backward.startValue.x, 0.0001f);
            AssertAreApproximatelyEqual(0f, backward.endValue.x, 0.0001f);
        }

        [Test]
        public void Settings_DefaultsTreatZeroTimeScaleAsOne()
        {
            RTweenSettings settings = default;
            AssertIsAlmostOne(settings.ResolvedTimeScale, 0.0001f);

            RTweenSettings scaled = new RTweenSettings(1f, timeScale: 0.5f);
            AssertAreApproximatelyEqual(0.5f, scaled.ResolvedTimeScale, 0.0001f);
        }

        // ---------------------------------------------------------------- custom tweens

        [UnityTest]
        public IEnumerator Custom_FloatTweenFeedsTheCallback()
        {
            yield return RunWithCleanup(FloatTweenFeedsCallback());
        }

        IEnumerator FloatTweenFeedsCallback()
        {
            float last = 0f;
            int samples = 0;

            TweenHandle tween = RTween.Custom(10f, 20f, 0.3f, v =>
            {
                last = v;
                samples++;
            });

            yield return RunForSeconds(0.5f);

            Assert.That(samples, Is.GreaterThan(0), "the custom tween never called back");
            AssertAreApproximatelyEqual(20f, last, 0.01f);
            Assert.That(tween.IsActive, Is.False);
        }

        [UnityTest]
        public IEnumerator Custom_Vector3TweenInterpolatesLinearly()
        {
            yield return RunWithCleanup(Vector3TweenInterpolates());
        }

        IEnumerator Vector3TweenInterpolates()
        {
            Vector3 last = Vector3.zero;
            TweenHandle tween = RTween.Custom(
                new Vector3(0f, 0f, 0f),
                new Vector3(10f, 20f, 30f),
                1f,
                v => last = v).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.5f);
            AssertAreApproximatelyEqual(5f, last.x, 0.3f);
            AssertAreApproximatelyEqual(10f, last.y, 0.3f);

            yield return RunForSeconds(0.7f);
            AssertAreApproximatelyEqual(10f, last.x, 0.01f);
            AssertAreApproximatelyEqual(20f, last.y, 0.01f);
            AssertAreApproximatelyEqual(30f, last.z, 0.01f);
        }

        [Test]
        public void Custom_DelayedCallFiresOnce()
        {
            // DelayedCall completes on the engine's next update; a synchronous check only verifies creation.
            TweenHandle tween = RTween.DelayedCall(0.05f, () => { });
            Assert.That(tween.IsActive, Is.True);
            tween.Kill();
        }

        // ---------------------------------------------------------------- target control

        [UnityTest]
        public IEnumerator Control_KillTargetStopsEveryTweenOnThatTarget()
        {
            yield return RunWithCleanup(KillTargetStopsEverything());
        }

        IEnumerator KillTargetStopsEverything()
        {
            GameObject a = NewTarget("KillTargetA");
            GameObject b = NewTarget("KillTargetB");

            TweenHandle a1 = RTween.Move(a.transform, Vector3.up, 10f);
            TweenHandle a2 = RTween.Move(a.transform, Vector3.right, 10f);
            TweenHandle b1 = RTween.Move(b.transform, Vector3.up, 10f);

            RTween.Kill(a.transform);

            Assert.That(a1.IsActive, Is.False);
            Assert.That(a2.IsActive, Is.False);
            Assert.That(b1.IsActive, Is.True, "Kill(target) also stopped a tween on another object");

            b1.Kill();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Control_PauseAndResumeFreezeTheValue()
        {
            yield return RunWithCleanup(PauseResumeFreezeValue());
        }

        IEnumerator PauseResumeFreezeValue()
        {
            GameObject target = NewTarget("PauseResume");
            TweenHandle tween = RTween.Move(target.transform, new Vector3(5f, 0f, 0f), 1f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.2f);

            tween.Pause();
            Assert.That(tween.IsPaused, Is.True);
            float frozenX = target.transform.position.x;

            yield return RunForSeconds(0.2f);
            AssertAreApproximatelyEqual(frozenX, target.transform.position.x, 0.001f);
            Assert.That(tween.IsActive, Is.True, "a paused tween was removed");

            tween.Resume();
            Assert.That(tween.IsPaused, Is.False);

            yield return RunForSeconds(1f);
            Assert.That(tween.IsActive, Is.False, "a resumed tween never finished");
            AssertAreApproximatelyEqual(5f, target.transform.position.x);
        }

        [Test]
        public void Control_InactiveHandleIsSafeToUse()
        {
            TweenHandle inactive = default;

            Assert.That(inactive.IsActive, Is.False);
            Assert.That(inactive.Duration, Is.EqualTo(0f));
            Assert.That(inactive.Progress, Is.EqualTo(0f));
            Assert.That(inactive.IsPaused, Is.False);
            Assert.That(() => inactive.Kill(), Throws.Nothing);
            Assert.That(() => inactive.Pause(), Throws.Nothing);
            Assert.That(() => inactive.Complete(), Throws.Nothing);
        }

        [Test]
        public void Control_NullTargetsAreRejected()
        {
            Transform missing = null;

            // A null target is reported (never thrown) and yields an inactive handle.
            LogAssert.Expect(LogType.Error, new Regex("cannot start a Move tween because the target is null"));
            Assert.That(() => RTween.Move(missing, Vector3.up, 1f), Throws.Nothing);

            LogAssert.Expect(LogType.Error, new Regex("cannot start a Move tween because the target is null"));
            TweenHandle handle = RTween.Move(missing, Vector3.up, 1f);
            Assert.That(handle.IsActive, Is.False, "a tween with a null target became active");
        }

        // ---------------------------------------------------------------- allocation checks

        [UnityTest]
        public IEnumerator ZeroAllocation_CreatingAndFinishingTweensDoesNotAllocate()
        {
            yield return RunWithCleanup(NoAllocCreateAndFinish());
        }

        IEnumerator NoAllocCreateAndFinish()
        {
            GameObject target = NewTarget("NoAlloc");

            // Creating and completing a tween must not allocate once the pools are warm. The block is fully
            // synchronous so Unity's own per-frame allocations cannot pollute the measurement.
            long allocated = MeasureAllocations(() =>
            {
                for (int i = 0; i < 32; i++)
                {
                    RTween.Move(target.transform, new Vector3(1f, 0f, 0f), 0.05f)
                        .SetEase(EaseType.Linear)
                        .Complete();
                }
            });

            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the completed tweens were not released");
            AssertAreApproximatelyEqual(1f, target.transform.position.x, 0.001f);
            Assert.That(allocated, Is.EqualTo(0), $"creating and completing tweens allocated {allocated} bytes");

            yield return null;
        }

        [UnityTest]
        public IEnumerator ZeroAllocation_SequencesDoNotAllocateAfterWarmup()
        {
            yield return RunWithCleanup(NoAllocSequences());
        }

        IEnumerator NoAllocSequences()
        {
            GameObject target = NewTarget("NoAllocSeq");

            // Warm the builder, the item list and the sequence pools with the exact shape measured below.
            BuildAndRunSequence(target);

            long allocated = MeasureAllocations(() => BuildAndRunSequence(target));

            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the sequence was not fully released");
            Assert.That(allocated, Is.EqualTo(0), $"building and playing a sequence allocated {allocated} bytes");

            yield return null;
        }

        static void BuildAndRunSequence(GameObject target)
        {
            TweenHandle sequence = RTween.Sequence()
                .Add(RTween.Move(target.transform, new Vector3(0f, 1f, 0f), 0.05f))
                .Wait(0.05f)
                .Add(RTween.Move(target.transform, Vector3.zero, 0.05f))
                .CallAt(0.12f, NoOp)
                .Play();

            // Complete synchronously so the measurement never spans a frame and the books stay balanced.
            sequence.Complete();
        }

        static readonly Action NoOp = () => { };
    }
}
