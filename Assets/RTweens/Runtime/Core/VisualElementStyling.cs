using UnityEngine;
using UnityEngine.UIElements;

namespace RG.Tweening
{
    /// <summary>
    /// Reads and writes the UI Toolkit style values animated by RTween.
    /// </summary>
    /// <remarks>
    /// Current values are taken from <c>resolvedStyle</c> whenever the element is attached to a panel, so a tween
    /// without an explicit start value begins exactly where the user sees it (USS rules and layout included).
    /// Elements that are not attached to a panel yet fall back to their inline style, which keeps animations
    /// created before the first layout pass working.
    /// All accessors are null safe, so an element destroyed mid-animation never throws.
    /// </remarks>
    internal static class VisualElementStyling
    {
        const float DefaultOpacity = 1f;

        // ---------------------------------------------------------------- opacity

        internal static float GetOpacity(VisualElement element)
        {
            if (element == null) return DefaultOpacity;
            if (element.panel != null) return element.resolvedStyle.opacity;

            var styleOpacity = element.style.opacity;
            return styleOpacity.value;
        }

        internal static void SetOpacity(VisualElement element, float value)
        {
            if (element == null) return;
            element.style.opacity = value;
        }

        // ---------------------------------------------------------------- scale

        internal static Vector3 GetScale(VisualElement element)
        {
            if (element == null) return Vector3.one;
            if (element.panel != null) return element.resolvedStyle.scale.value;

            return element.style.scale.value.value;
        }

        internal static void SetScale(VisualElement element, Vector3 value)
        {
            if (element == null) return;
            element.style.scale = new Scale(value);
        }

        // ---------------------------------------------------------------- rotation

        /// <summary>Current rotation around the Z axis, in degrees.</summary>
        internal static float GetRotation(VisualElement element)
        {
            if (element == null) return 0f;
            if (element.panel != null) return element.resolvedStyle.rotate.angle.ToDegrees();

            return element.style.rotate.value.angle.ToDegrees();
        }

        internal static void SetRotation(VisualElement element, float degrees)
        {
            if (element == null) return;
            element.style.rotate = new Rotate(new Angle(degrees, AngleUnit.Degree));
        }

        // ---------------------------------------------------------------- translate

        internal static Vector2 GetTranslate(VisualElement element)
        {
            if (element == null) return Vector2.zero;

            if (element.panel != null)
            {
                Vector3 resolved = element.resolvedStyle.translate;
                return new Vector2(resolved.x, resolved.y);
            }

            Translate translate = element.style.translate.value;
            return new Vector2(translate.x.value, translate.y.value);
        }

        internal static void SetTranslate(VisualElement element, Vector2 value)
        {
            if (element == null) return;
            element.style.translate = new Translate(Pixel(value.x), Pixel(value.y));
        }

        // ---------------------------------------------------------------- size

        internal static Vector2 GetSize(VisualElement element)
        {
            if (element == null) return Vector2.zero;
            if (element.panel != null) return new Vector2(element.resolvedStyle.width, element.resolvedStyle.height);

            return new Vector2(element.style.width.value.value, element.style.height.value.value);
        }

        internal static void SetSize(VisualElement element, Vector2 value)
        {
            if (element == null) return;
            element.style.width = Pixel(value.x);
            element.style.height = Pixel(value.y);
        }

        // ---------------------------------------------------------------- position

        /// <summary>Current <c>left</c>/<c>top</c> offset of an absolutely positioned element.</summary>
        internal static Vector2 GetPosition(VisualElement element)
        {
            if (element == null) return Vector2.zero;
            if (element.panel != null) return new Vector2(element.resolvedStyle.left, element.resolvedStyle.top);

            return new Vector2(element.style.left.value.value, element.style.top.value.value);
        }

        internal static void SetPosition(VisualElement element, Vector2 value)
        {
            if (element == null) return;
            element.style.left = Pixel(value.x);
            element.style.top = Pixel(value.y);
        }

        // ---------------------------------------------------------------- colors

        internal static Color GetColor(VisualElement element)
        {
            if (element == null) return Color.white;
            if (element.panel != null) return element.resolvedStyle.color;

            return element.style.color.value;
        }

        internal static void SetColor(VisualElement element, Color value)
        {
            if (element == null) return;
            element.style.color = value;
        }

        internal static Color GetBackgroundColor(VisualElement element)
        {
            if (element == null) return Color.clear;
            if (element.panel != null) return element.resolvedStyle.backgroundColor;

            return element.style.backgroundColor.value;
        }

        internal static void SetBackgroundColor(VisualElement element, Color value)
        {
            if (element == null) return;
            element.style.backgroundColor = value;
        }

        // ---------------------------------------------------------------- helpers

        static Length Pixel(float value)
        {
            return new Length(value, LengthUnit.Pixel);
        }
    }
}
