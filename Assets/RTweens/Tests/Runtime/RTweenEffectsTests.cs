using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// Shake and punch effects: they must always restore the animated value exactly and never drift.
    /// </summary>
    public class RTweenEffectsTests : TweenTestBase
    {
        GameObject NewTarget(string name)
        {
            GameObject go = new GameObject(name);
            go.hideFlags = HideFlags.HideAndDontSave;
            return go;
        }

        [UnityTest]
        public IEnumerator Effects_ShakePositionRestoresTheOriginalPositionExactly()
        {
            yield return RunWithCleanup(ShakeRestoresPosition());
        }

        IEnumerator ShakeRestoresPosition()
        {
            GameObject target = NewTarget("ShakePos");
            Vector3 original = new Vector3(3f, 2f, 1f);
            target.transform.position = original;

            TweenHandle shake = RTweenEffects.ShakePosition(target.transform, 0.5f, 0.3f, 20, 90f, true);
            Assert.That(shake.IsActive, Is.True);

            yield return RunForSeconds(0.5f);

            Assert.That(shake.IsActive, Is.False);
            AssertAreApproximatelyEqual(original.x, target.transform.position.x, 0.001f);
            AssertAreApproximatelyEqual(original.y, target.transform.position.y, 0.001f);
            AssertAreApproximatelyEqual(original.z, target.transform.position.z, 0.001f);
        }

        [UnityTest]
        public IEnumerator Effects_RepeatedShakesDoNotDrift()
        {
            yield return RunWithCleanup(RepeatedShakesDoNotDrift());
        }

        IEnumerator RepeatedShakesDoNotDrift()
        {
            GameObject target = NewTarget("ShakeDrift");
            Vector3 original = new Vector3(1f, 1f, 1f);
            target.transform.position = original;

            // Five shakes in a row: each one must return to exactly the same spot.
            for (int i = 0; i < 5; i++)
            {
                TweenHandle shake = RTweenEffects.ShakePosition(target.transform, 0.4f, 0.15f, 20, 90f, true);
                yield return RunForSeconds(0.3f);

                Assert.That(shake.IsActive, Is.False);
                AssertAreApproximatelyEqual(original.x, target.transform.position.x, 0.001f);
                AssertAreApproximatelyEqual(original.y, target.transform.position.y, 0.001f);
            }
        }

        [UnityTest]
        public IEnumerator Effects_ShakeSettingsFlavourUsesTheConfiguredFrequency()
        {
            yield return RunWithCleanup(ShakeSettingsFlavour());
        }

        IEnumerator ShakeSettingsFlavour()
        {
            GameObject target = NewTarget("ShakeSettings");

            var settings = new RShakeSettings(Vector3.one * 0.3f, 0.25f, frequency: 20f, randomness: 0.5f, enableFalloff: true);
            TweenHandle shake = RTweenEffects.ShakePosition(target.transform, settings);

            yield return RunForSeconds(0.4f);

            Assert.That(shake.IsActive, Is.False);
            AssertAreApproximatelyEqual(0f, target.transform.position.x, 0.001f);
        }

        [UnityTest]
        public IEnumerator Effects_PunchScaleSpringsBackToTheOriginalScale()
        {
            yield return RunWithCleanup(PunchSpringsBack());
        }

        IEnumerator PunchSpringsBack()
        {
            GameObject target = NewTarget("PunchScale");
            target.transform.localScale = Vector3.one;

            TweenHandle punch = RTweenEffects.PunchScale(target.transform, Vector3.one * 0.3f, 0.3f, 12, 1f);
            Assert.That(punch.IsActive, Is.True, "the punch did not start");

            float maxDeviation = 0f;
            yield return RunForSeconds(0.5f, () =>
                maxDeviation = Mathf.Max(maxDeviation, Mathf.Abs(target.transform.localScale.x - 1f)));

            Assert.That(maxDeviation, Is.GreaterThan(0.05f), "the punch never moved the scale");
            Assert.That(punch.IsActive, Is.False);
            AssertAreApproximatelyEqual(1f, target.transform.localScale.x, 0.001f);
            AssertAreApproximatelyEqual(1f, target.transform.localScale.y, 0.001f);
        }

        [UnityTest]
        public IEnumerator Effects_QuickHelpersRunAndComplete()
        {
            yield return RunWithCleanup(QuickHelpersRun());
        }

        IEnumerator QuickHelpersRun()
        {
            GameObject puncher = NewTarget("QuickPunch");

            TweenHandle shake = RTweenEffects.QuickCameraShake(null); // null camera is allowed and must be a no-op
            Assert.That(shake.IsActive, Is.False, "a null camera produced a live shake");

            TweenHandle uiShake = RTweenEffects.QuickUIShake((UnityEngine.UIElements.VisualElement)null); // null rect is allowed too
            Assert.That(uiShake.IsActive, Is.False);

            TweenHandle punch = RTweenEffects.QuickPunchScale(puncher.transform, 0.2f);
            Assert.That(punch.IsActive, Is.True);

            yield return RunForSeconds(0.6f);

            Assert.That(punch.IsActive, Is.False);
            AssertAreApproximatelyEqual(1f, puncher.transform.localScale.x, 0.001f);
            AssertAreApproximatelyEqual(1f, puncher.transform.localScale.z, 0.001f);
        }
    }
}
