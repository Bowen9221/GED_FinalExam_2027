using UnityEngine;
using UnityEngine.UIElements;

namespace RG.Tweening
{
    public static partial class RTween
    {
        // ================================================================ UI Toolkit
        //
        // VisualElement animations follow the same four flavours as the rest of RTween:
        //   UIOpacity(element, end, duration)                 - from the current value
        //   UIOpacity(element, start, end, duration)          - explicit start value
        //   UIOpacity(element, end, settings)                 - inline timing
        //   UIOpacity(element, settings)                      - Inspector driven
        //
        // They write to the element's inline style, so they work with USS classes and never touch the layout
        // of the elements around them. Current values are read from resolvedStyle when the element is attached.

        // ---------------------------------------------------------------- opacity

        /// <summary>Animates a UI Toolkit element's <c>style.opacity</c>.</summary>
        public static TweenHandle UIOpacity(VisualElement target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementOpacity, endValue, duration);

        /// <inheritdoc cref="UIOpacity(VisualElement, float, float)"/>
        public static TweenHandle UIOpacity(VisualElement target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementOpacity, endValue, duration, true, startValue);

        /// <inheritdoc cref="UIOpacity(VisualElement, float, float)"/>
        public static TweenHandle UIOpacity(VisualElement target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementOpacity, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UIOpacity(VisualElement, float, float)"/>
        public static TweenHandle UIOpacity(VisualElement target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementOpacity, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        // ---------------------------------------------------------------- scale

        /// <summary>Animates a UI Toolkit element's <c>style.scale</c> on every axis. The Z axis stays at 1.</summary>
        public static TweenHandle UIScale(VisualElement target, float endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, new Vector3(endValue, endValue, 1f), duration);

        /// <inheritdoc cref="UIScale(VisualElement, float, float)"/>
        public static TweenHandle UIScale(VisualElement target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, new Vector3(endValue, endValue, 1f), duration, true, new Vector3(startValue, startValue, 1f));

        /// <inheritdoc cref="UIScale(VisualElement, float, float)"/>
        public static TweenHandle UIScale(VisualElement target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, new Vector3(endValue, endValue, 1f), settings.duration).Configure(settings);

        /// <inheritdoc cref="UIScale(VisualElement, float, float)"/>
        public static TweenHandle UIScale(VisualElement target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, new Vector3(settings.endValue, settings.endValue, 1f), settings.duration,
                settings.hasStartValue, new Vector3(settings.startValue, settings.startValue, 1f)).Configure(settings);

        /// <summary>Animates a UI Toolkit element's <c>style.scale</c> per axis.</summary>
        public static TweenHandle UIScale(VisualElement target, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, endValue, duration);

        /// <inheritdoc cref="UIScale(VisualElement, Vector3, float)"/>
        public static TweenHandle UIScale(VisualElement target, Vector3 startValue, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, endValue, duration, true, startValue);

        /// <inheritdoc cref="UIScale(VisualElement, Vector3, float)"/>
        public static TweenHandle UIScale(VisualElement target, Vector3 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UIScale(VisualElement, Vector3, float)"/>
        public static TweenHandle UIScale(VisualElement target, RTweenSettings<Vector3> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.UIElementScale, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        // ---------------------------------------------------------------- rotation

        /// <summary>Rotates a UI Toolkit element around its Z axis, in degrees.</summary>
        public static TweenHandle UIRotation(VisualElement target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementRotation, endValue, duration);

        /// <inheritdoc cref="UIRotation(VisualElement, float, float)"/>
        public static TweenHandle UIRotation(VisualElement target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementRotation, endValue, duration, true, startValue);

        /// <inheritdoc cref="UIRotation(VisualElement, float, float)"/>
        public static TweenHandle UIRotation(VisualElement target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementRotation, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UIRotation(VisualElement, float, float)"/>
        public static TweenHandle UIRotation(VisualElement target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementRotation, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>
        /// Rotates an element to <paramref name="endValue"/> after spinning <paramref name="extraTurns"/> full turns,
        /// for example a spinner that always ends up straight.
        /// </summary>
        /// <param name="endValue">Final angle in degrees.</param>
        /// <param name="extraTurns">Number of complete extra rotations added to the path.</param>
        public static TweenHandle UIRotation(VisualElement target, float endValue, int extraTurns, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIElementRotation, endValue + 360f * Mathf.Abs(extraTurns), duration);

        // ---------------------------------------------------------------- translate

        /// <summary>Offsets a UI Toolkit element with <c>style.translate</c>, in pixels. Layout is not affected.</summary>
        public static TweenHandle UITranslate(VisualElement target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementTranslation, endValue, duration);

        /// <inheritdoc cref="UITranslate(VisualElement, Vector2, float)"/>
        public static TweenHandle UITranslate(VisualElement target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementTranslation, endValue, duration, true, startValue);

        /// <inheritdoc cref="UITranslate(VisualElement, Vector2, float)"/>
        public static TweenHandle UITranslate(VisualElement target, Vector2 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementTranslation, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UITranslate(VisualElement, Vector2, float)"/>
        public static TweenHandle UITranslate(VisualElement target, RTweenSettings<Vector2> settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementTranslation, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        // ---------------------------------------------------------------- size

        /// <summary>Animates <c>style.width</c> and <c>style.height</c> of a UI Toolkit element, in pixels.</summary>
        public static TweenHandle UISize(VisualElement target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementSize, endValue, duration);

        /// <inheritdoc cref="UISize(VisualElement, Vector2, float)"/>
        public static TweenHandle UISize(VisualElement target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementSize, endValue, duration, true, startValue);

        /// <inheritdoc cref="UISize(VisualElement, Vector2, float)"/>
        public static TweenHandle UISize(VisualElement target, Vector2 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementSize, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UISize(VisualElement, Vector2, float)"/>
        public static TweenHandle UISize(VisualElement target, RTweenSettings<Vector2> settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementSize, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        // ---------------------------------------------------------------- position

        /// <summary>Animates the <c>left</c>/<c>top</c> offset of an absolutely positioned element, in pixels.</summary>
        public static TweenHandle UIPosition(VisualElement target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementPosition, endValue, duration);

        /// <inheritdoc cref="UIPosition(VisualElement, Vector2, float)"/>
        public static TweenHandle UIPosition(VisualElement target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementPosition, endValue, duration, true, startValue);

        /// <inheritdoc cref="UIPosition(VisualElement, Vector2, float)"/>
        public static TweenHandle UIPosition(VisualElement target, Vector2 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementPosition, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UIPosition(VisualElement, Vector2, float)"/>
        public static TweenHandle UIPosition(VisualElement target, RTweenSettings<Vector2> settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIElementPosition, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        // ---------------------------------------------------------------- colors

        /// <summary>Animates <c>style.color</c>, the color used to draw the element's text.</summary>
        public static TweenHandle UIColor(VisualElement target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementColor, endValue, duration);

        /// <inheritdoc cref="UIColor(VisualElement, Color, float)"/>
        public static TweenHandle UIColor(VisualElement target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementColor, endValue, duration, true, startValue);

        /// <inheritdoc cref="UIColor(VisualElement, Color, float)"/>
        public static TweenHandle UIColor(VisualElement target, Color endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementColor, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UIColor(VisualElement, Color, float)"/>
        public static TweenHandle UIColor(VisualElement target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates <c>style.backgroundColor</c>.</summary>
        public static TweenHandle UIBackgroundColor(VisualElement target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementBackgroundColor, endValue, duration);

        /// <inheritdoc cref="UIBackgroundColor(VisualElement, Color, float)"/>
        public static TweenHandle UIBackgroundColor(VisualElement target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementBackgroundColor, endValue, duration, true, startValue);

        /// <inheritdoc cref="UIBackgroundColor(VisualElement, Color, float)"/>
        public static TweenHandle UIBackgroundColor(VisualElement target, Color endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementBackgroundColor, endValue, settings.duration).Configure(settings);

        /// <inheritdoc cref="UIBackgroundColor(VisualElement, Color, float)"/>
        public static TweenHandle UIBackgroundColor(VisualElement target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.UIElementBackgroundColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);
    }
}
