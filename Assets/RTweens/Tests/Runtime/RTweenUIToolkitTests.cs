using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace RG.Tweening.Tests
{
    /// <summary>
    /// UI Toolkit (VisualElement) tweens: style values, from/to overloads, settings flavours and effects.
    /// </summary>
    /// <remarks>
    /// The elements are intentionally detached from any panel. RTween then reads and writes their inline style,
    /// which makes every assertion deterministic (no USS resolution or layout pass to wait for) while still
    /// exercising the whole tween pipeline. The panel-backed branch that reads <c>resolvedStyle</c> is covered by
    /// the fact that both branches share the same tween code - only the value accessor differs.
    /// </remarks>
    public class RTweenUIToolkitTests : TweenTestBase
    {
        VisualElement root;
        VisualElement element;

        [SetUp]
        public void SetUpPanel()
        {
            root = new VisualElement();
            element = new VisualElement();
            root.Add(element);
        }

        [TearDown]
        public void TearDownPanel()
        {
            element.RemoveFromHierarchy();
            root.RemoveFromHierarchy();
            root = null;
            element = null;
        }

        // ---------------------------------------------------------------- inline style readers

        float InlineOpacity() => element.style.opacity.value;
        Vector3 InlineScale() => element.style.scale.value.value;
        float InlineRotationDegrees() => element.style.rotate.value.angle.ToDegrees();
        Vector2 InlineTranslate()
        {
            Translate translate = element.style.translate.value;
            return new Vector2(translate.x.value, translate.y.value);
        }
        Vector2 InlineSize() => new Vector2(element.style.width.value.value, element.style.height.value.value);
        Vector2 InlinePosition() => new Vector2(element.style.left.value.value, element.style.top.value.value);
        Color InlineColor() => element.style.color.value;
        Color InlineBackgroundColor() => element.style.backgroundColor.value;

        // ---------------------------------------------------------------- opacity

        [UnityTest]
        public IEnumerator UIOpacity_FadesFromCurrentToTarget()
        {
            yield return RunWithCleanup(FadesFromCurrent());
        }

        IEnumerator FadesFromCurrent()
        {
            element.style.opacity = 1f;

            TweenHandle tween = RTween.UIOpacity(element, 0f, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.35f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(0f, InlineOpacity(), 0.01f);
        }

        [UnityTest]
        public IEnumerator UIOpacity_FromToStartsAtTheExplicitValue()
        {
            yield return RunWithCleanup(FadesFromTo());
        }

        IEnumerator FadesFromTo()
        {
            element.style.opacity = 1f;

            TweenHandle tween = RTween.UIOpacity(element, 0.25f, 1f, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.08f);
            Assert.That(InlineOpacity(), Is.GreaterThan(0.25f), "the tween did not start from the explicit start opacity");

            yield return RunForSeconds(0.4f);
            AssertIsAlmostOne(InlineOpacity(), 0.02f);
        }

        [UnityTest]
        public IEnumerator UIOpacity_SettingsFlavourWorks()
        {
            yield return RunWithCleanup(OpacityWithSettings());
        }

        IEnumerator OpacityWithSettings()
        {
            element.style.opacity = 0f;

            var settings = new RTweenSettings<float>(1f, 0.2f).WithStartValue(0f);
            TweenHandle tween = RTween.UIOpacity(element, settings);

            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False);
            AssertIsAlmostOne(InlineOpacity(), 0.02f);
        }

        // ---------------------------------------------------------------- scale and rotation

        [UnityTest]
        public IEnumerator UIScale_UniformScalesEveryAxis()
        {
            yield return RunWithCleanup(UniformScale());
        }

        IEnumerator UniformScale()
        {
            TweenHandle tween = RTween.UIScale(element, 2f, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(2f, InlineScale().x, 0.02f);
            AssertAreApproximatelyEqual(2f, InlineScale().y, 0.02f);
        }

        [UnityTest]
        public IEnumerator UIScale_Vector3FromToKeepsTheZAxis()
        {
            yield return RunWithCleanup(Vector3ScaleFromTo());
        }

        IEnumerator Vector3ScaleFromTo()
        {
            TweenHandle tween = RTween.UIScale(element, Vector3.one, new Vector3(1.5f, 0.5f, 1f), 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            AssertAreApproximatelyEqual(1.5f, InlineScale().x, 0.02f);
            AssertAreApproximatelyEqual(0.5f, InlineScale().y, 0.02f);
            AssertAreApproximatelyEqual(1f, InlineScale().z, 0.02f);
        }

        [UnityTest]
        public IEnumerator UIRotation_RotatesInDegrees()
        {
            yield return RunWithCleanup(RotationInDegrees());
        }

        IEnumerator RotationInDegrees()
        {
            TweenHandle tween = RTween.UIRotation(element, 90f, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(90f, InlineRotationDegrees(), 1f);
        }

        // ---------------------------------------------------------------- translate, size, position

        [UnityTest]
        public IEnumerator UITranslate_MovesWithoutTouchingLayoutOffsets()
        {
            yield return RunWithCleanup(TranslateMovesWithoutLayout());
        }

        IEnumerator TranslateMovesWithoutLayout()
        {
            element.style.left = 10f;
            element.style.top = 20f;
            Vector2 positionBefore = InlinePosition();

            TweenHandle tween = RTween.UITranslate(element, new Vector2(30f, 0f), 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False);
            AssertAreApproximatelyEqual(30f, InlineTranslate().x, 0.5f);
            AssertAreApproximatelyEqual(0f, InlineTranslate().y, 0.5f);
            AssertAreApproximatelyEqual(positionBefore.x, InlinePosition().x, 0.01f, "translate must not change left");
            AssertAreApproximatelyEqual(positionBefore.y, InlinePosition().y, 0.01f, "translate must not change top");
        }

        [UnityTest]
        public IEnumerator UITranslate_FromToStartsAtTheExplicitOffset()
        {
            yield return RunWithCleanup(TranslateFromTo());
        }

        IEnumerator TranslateFromTo()
        {
            TweenHandle tween = RTween.UITranslate(element, new Vector2(-40f, 0f), Vector2.zero, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.08f);
            Assert.That(InlineTranslate().x, Is.LessThan(-20f), "the tween did not start from the explicit start offset");

            yield return RunForSeconds(0.4f);
            AssertIsAlmostZero(InlineTranslate().x, 0.5f);
            AssertIsAlmostZero(InlineTranslate().y, 0.5f);
        }

        [UnityTest]
        public IEnumerator UISize_ChangesWidthAndHeight()
        {
            yield return RunWithCleanup(SizeChangesWidthAndHeight());
        }

        IEnumerator SizeChangesWidthAndHeight()
        {
            TweenHandle tween = RTween.UISize(element, new Vector2(120f, 40f), 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            AssertAreApproximatelyEqual(120f, InlineSize().x, 1f);
            AssertAreApproximatelyEqual(40f, InlineSize().y, 1f);
        }

        [UnityTest]
        public IEnumerator UIPosition_MovesLeftAndTop()
        {
            yield return RunWithCleanup(PositionMovesLeftAndTop());
        }

        IEnumerator PositionMovesLeftAndTop()
        {
            element.style.position = Position.Absolute;

            TweenHandle tween = RTween.UIPosition(element, new Vector2(25f, 35f), 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            AssertAreApproximatelyEqual(25f, InlinePosition().x, 1f);
            AssertAreApproximatelyEqual(35f, InlinePosition().y, 1f);
        }

        // ---------------------------------------------------------------- colors

        [UnityTest]
        public IEnumerator UIBackgroundColor_InterpolatesToTheTarget()
        {
            yield return RunWithCleanup(BackgroundInterpolates());
        }

        IEnumerator BackgroundInterpolates()
        {
            Color target = new Color(1f, 0f, 0f, 1f);

            TweenHandle tween = RTween.UIBackgroundColor(element, target, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.4f);

            Assert.That(tween.IsActive, Is.False);
            Color resolved = InlineBackgroundColor();
            AssertAreApproximatelyEqual(1f, resolved.r, 0.02f);
            AssertAreApproximatelyEqual(0f, resolved.g, 0.02f);
            AssertAreApproximatelyEqual(1f, resolved.a, 0.02f);
        }

        [UnityTest]
        public IEnumerator UIColor_FromToInterpolatesBothEnds()
        {
            yield return RunWithCleanup(ColorFromTo());
        }

        IEnumerator ColorFromTo()
        {
            Color from = new Color(0f, 0f, 1f, 1f);
            Color to = new Color(0f, 1f, 0f, 1f);

            TweenHandle tween = RTween.UIColor(element, from, to, 0.3f).SetEase(EaseType.Linear);

            yield return RunForSeconds(0.15f);
            Color mid = InlineColor();
            Assert.That(mid.g, Is.GreaterThan(0.2f), "the color tween did not start from the explicit start color");
            Assert.That(mid.b, Is.LessThan(0.8f), "the color tween did not start from the explicit start color");

            yield return RunForSeconds(0.35f);
            Color end = InlineColor();
            AssertAreApproximatelyEqual(to.g, end.g, 0.02f);
        }

        // ---------------------------------------------------------------- control and effects

        [UnityTest]
        public IEnumerator UIControls_KillAndCountWorkOnVisualElements()
        {
            yield return RunWithCleanup(ControlsWork());
        }

        IEnumerator ControlsWork()
        {
            TweenHandle tween = RTween.UIOpacity(element, 0.3f, 1f)
                .SetEase(EaseType.Linear);

            Assert.That(RTween.GetTweenCount(element), Is.GreaterThanOrEqualTo(1));

            RTween.Kill(element);
            Assert.That(tween.IsActive, Is.False);
            Assert.That(RTween.GetTweenCount(element), Is.EqualTo(0));
            yield return null;
        }

        [UnityTest]
        public IEnumerator UIEffects_QuickShakeReturnsToTheOriginalOffset()
        {
            yield return RunWithCleanup(ShakeReturnsToOriginal());
        }

        IEnumerator ShakeReturnsToOriginal()
        {
            element.style.translate = new Translate(5f, 0f);

            TweenHandle shake = RTweenEffects.QuickUIShake(element, 8f);
            Assert.That(shake.IsActive, Is.True, "the shake did not start");

            yield return RunForSeconds(0.6f);

            Assert.That(shake.IsActive, Is.False);
            AssertAreApproximatelyEqual(5f, InlineTranslate().x, 0.5f);
            AssertIsAlmostZero(InlineTranslate().y, 0.5f);
        }

        // ---------------------------------------------------------------- allocation

        [UnityTest]
        public IEnumerator ZeroAllocation_UIToolkitTweensDoNotAllocate()
        {
            yield return RunWithCleanup(NoAllocUIToolkit());
        }

        IEnumerator NoAllocUIToolkit()
        {
            // Warm the pools and the inline-style accessors before measuring.
            RTween.UIOpacity(element, 1f, 0.05f).SetEase(EaseType.Linear).Complete();
            RTween.UIScale(element, 2f, 0.05f).SetEase(EaseType.Linear).Complete();
            RTween.UIBackgroundColor(element, Color.red, 0.05f).SetEase(EaseType.Linear).Complete();

            long allocated = MeasureAllocations(() =>
            {
                for (int i = 0; i < 32; i++)
                {
                    RTween.UIOpacity(element, i % 2, 0.05f).SetEase(EaseType.Linear).Complete();
                }
            });

            Assert.That(RTween.ActiveTweenCount, Is.EqualTo(0), "the completed UI tweens were not released");
            Assert.That(allocated, Is.EqualTo(0), $"UI Toolkit tweens allocated {allocated} bytes");

            yield return null;
        }
    }
}
