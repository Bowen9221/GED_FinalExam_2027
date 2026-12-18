using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RG.Tweening
{
    /// <summary>
    /// Main entry point of the RTween animation system.
    /// </summary>
    /// <remarks>
    /// Every method returns a <see cref="TweenHandle"/>, so animations chain fluently:
    /// <code>
    /// RTween.Move(transform, Vector3.up * 5, 1f)
    ///     .SetEase(EaseType.OutQuad)
    ///     .OnComplete(() => Debug.Log("Done!"));
    /// </code>
    /// Methods come in up to four flavours:
    /// <list type="bullet">
    /// <item>from the current value: <c>Move(target, endValue, duration)</c></item>
    /// <item>from an explicit start value: <c>Move(target, startValue, endValue, duration)</c></item>
    /// <item>with inspector tweakable timing: <c>Move(target, endValue, RTweenSettings)</c></item>
    /// <item>fully driven by the Inspector: <c>Move(target, RTweenSettings&lt;Vector3&gt;)</c></item>
    /// </list>
    /// The runtime allocates no garbage: animations, sequences and effects are pooled internally.
    /// </remarks>
    public static partial class RTween
    {
        // ================================================================ transform

        /// <summary>Animates a transform's world position to the target value.</summary>
        public static TweenHandle Move(Transform target, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Move, endValue, duration);

        public static TweenHandle Move(Transform target, Vector3 startValue, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Move, endValue, duration, true, startValue);

        public static TweenHandle Move(Transform target, Vector3 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Move, endValue, settings.duration).Configure(settings);

        public static TweenHandle Move(Transform target, RTweenSettings<Vector3> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Move, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the X component of a transform's world position.</summary>
        public static TweenHandle MoveX(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveX, endValue, duration);

        public static TweenHandle MoveX(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveX, endValue, duration, true, startValue);

        public static TweenHandle MoveX(Transform target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveX, endValue, settings.duration).Configure(settings);

        public static TweenHandle MoveX(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveX, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Y component of a transform's world position.</summary>
        public static TweenHandle MoveY(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveY, endValue, duration);

        public static TweenHandle MoveY(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveY, endValue, duration, true, startValue);

        public static TweenHandle MoveY(Transform target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveY, endValue, settings.duration).Configure(settings);

        public static TweenHandle MoveY(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveY, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Z component of a transform's world position.</summary>
        public static TweenHandle MoveZ(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveZ, endValue, duration);

        public static TweenHandle MoveZ(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveZ, endValue, duration, true, startValue);

        public static TweenHandle MoveZ(Transform target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveZ, endValue, settings.duration).Configure(settings);

        public static TweenHandle MoveZ(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MoveZ, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a transform's local position to the target value.</summary>
        public static TweenHandle LocalMove(Transform target, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalMove, endValue, duration);

        public static TweenHandle LocalMove(Transform target, Vector3 startValue, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalMove, endValue, duration, true, startValue);

        public static TweenHandle LocalMove(Transform target, Vector3 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalMove, endValue, settings.duration).Configure(settings);

        public static TweenHandle LocalMove(Transform target, RTweenSettings<Vector3> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalMove, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the X component of a transform's local position.</summary>
        public static TweenHandle LocalMoveX(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveX, endValue, duration);

        public static TweenHandle LocalMoveX(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveX, endValue, duration, true, startValue);

        public static TweenHandle LocalMoveX(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveX, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Y component of a transform's local position.</summary>
        public static TweenHandle LocalMoveY(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveY, endValue, duration);

        public static TweenHandle LocalMoveY(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveY, endValue, duration, true, startValue);

        public static TweenHandle LocalMoveY(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveY, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Z component of a transform's local position.</summary>
        public static TweenHandle LocalMoveZ(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveZ, endValue, duration);

        public static TweenHandle LocalMoveZ(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveZ, endValue, duration, true, startValue);

        public static TweenHandle LocalMoveZ(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LocalMoveZ, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a transform's world rotation along the shortest path.</summary>
        public static TweenHandle Rotation(Transform target, Quaternion endValue, float duration)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.Rotation, endValue, duration);

        public static TweenHandle Rotation(Transform target, Quaternion startValue, Quaternion endValue, float duration)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.Rotation, endValue, duration, true, startValue);

        public static TweenHandle Rotation(Transform target, Quaternion endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.Rotation, endValue, settings.duration).Configure(settings);

        public static TweenHandle Rotation(Transform target, RTweenSettings<Quaternion> settings)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.Rotation, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a transform's local rotation along the shortest path.</summary>
        public static TweenHandle LocalRotation(Transform target, Quaternion endValue, float duration)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.LocalRotation, endValue, duration);

        public static TweenHandle LocalRotation(Transform target, Quaternion startValue, Quaternion endValue, float duration)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.LocalRotation, endValue, duration, true, startValue);

        public static TweenHandle LocalRotation(Transform target, Quaternion endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.LocalRotation, endValue, settings.duration).Configure(settings);

        public static TweenHandle LocalRotation(Transform target, RTweenSettings<Quaternion> settings)
            => TweenEngine.Instance.CreateQuaternion(target, TweenType.LocalRotation, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>
        /// Animates a transform's world rotation through explicit Euler angles, so rotations beyond 180 degrees -
        /// including full multi-turn spins - interpolate the way you would expect.
        /// </summary>
        public static TweenHandle EulerRotation(Transform target, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.EulerRotation, endValue, duration);

        public static TweenHandle EulerRotation(Transform target, Vector3 startValue, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.EulerRotation, endValue, duration, true, startValue);

        public static TweenHandle EulerRotation(Transform target, Vector3 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.EulerRotation, endValue, settings.duration).Configure(settings);

        public static TweenHandle EulerRotation(Transform target, RTweenSettings<Vector3> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.EulerRotation, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a transform's local rotation through explicit Euler angles.</summary>
        public static TweenHandle LocalEulerRotation(Transform target, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalEulerRotation, endValue, duration);

        public static TweenHandle LocalEulerRotation(Transform target, Vector3 startValue, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalEulerRotation, endValue, duration, true, startValue);

        public static TweenHandle LocalEulerRotation(Transform target, Vector3 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalEulerRotation, endValue, settings.duration).Configure(settings);

        public static TweenHandle LocalEulerRotation(Transform target, RTweenSettings<Vector3> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.LocalEulerRotation, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a transform's local scale.</summary>
        public static TweenHandle Scale(Transform target, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Scale, endValue, duration);

        public static TweenHandle Scale(Transform target, Vector3 startValue, Vector3 endValue, float duration)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Scale, endValue, duration, true, startValue);

        public static TweenHandle Scale(Transform target, Vector3 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Scale, endValue, settings.duration).Configure(settings);

        public static TweenHandle Scale(Transform target, RTweenSettings<Vector3> settings)
            => TweenEngine.Instance.CreateVector3(target, TweenType.Scale, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the X component of a transform's local scale.</summary>
        public static TweenHandle ScaleX(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleX, endValue, duration);

        public static TweenHandle ScaleX(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleX, endValue, duration, true, startValue);

        public static TweenHandle ScaleX(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleX, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Y component of a transform's local scale.</summary>
        public static TweenHandle ScaleY(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleY, endValue, duration);

        public static TweenHandle ScaleY(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleY, endValue, duration, true, startValue);

        public static TweenHandle ScaleY(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleY, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Z component of a transform's local scale.</summary>
        public static TweenHandle ScaleZ(Transform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleZ, endValue, duration);

        public static TweenHandle ScaleZ(Transform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleZ, endValue, duration, true, startValue);

        public static TweenHandle ScaleZ(Transform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ScaleZ, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a transform in an arc motion (jumping effect).</summary>
        public static TweenHandle Jump(Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration)
            => TweenEngine.Instance.CreateJump(target, endValue, jumpPower, numJumps, duration);

        public static TweenHandle Jump(Transform target, Vector3 startValue, Vector3 endValue, float jumpPower, int numJumps, float duration)
            => TweenEngine.Instance.CreateJump(target, endValue, jumpPower, numJumps, duration, true, startValue);

        // ================================================================ materials

        /// <summary>Animates a material's main color.</summary>
        public static TweenHandle Color(Material target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.MaterialColor, endValue, duration);

        public static TweenHandle Color(Material target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.MaterialColor, endValue, duration, true, startValue);

        public static TweenHandle Color(Material target, Color endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.MaterialColor, endValue, settings.duration).Configure(settings);

        public static TweenHandle Color(Material target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.MaterialColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a material's main color alpha.</summary>
        public static TweenHandle Alpha(Material target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MaterialAlpha, endValue, duration);

        public static TweenHandle Alpha(Material target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MaterialAlpha, endValue, duration, true, startValue);

        public static TweenHandle Alpha(Material target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MaterialAlpha, endValue, settings.duration).Configure(settings);

        public static TweenHandle Alpha(Material target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.MaterialAlpha, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>
        /// Animates a float shader property of a renderer through a <see cref="MaterialPropertyBlock"/>, without
        /// modifying or copying the shared material.
        /// </summary>
        public static TweenHandle MaterialPropertyFloat(Renderer target, string propertyName, float endValue, float duration)
            => TweenEngine.Instance.CreateMaterialPropertyFloat(target, propertyName, endValue, duration);

        public static TweenHandle MaterialPropertyFloat(Renderer target, string propertyName, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateMaterialPropertyFloat(target, propertyName, endValue, duration, true, startValue);

        /// <summary>Animates a color shader property of a renderer through a <see cref="MaterialPropertyBlock"/>.</summary>
        public static TweenHandle MaterialPropertyColor(Renderer target, string propertyName, Color endValue, float duration)
            => TweenEngine.Instance.CreateMaterialPropertyColor(target, propertyName, endValue, duration);

        public static TweenHandle MaterialPropertyColor(Renderer target, string propertyName, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateMaterialPropertyColor(target, propertyName, endValue, duration, true, startValue);

        /// <summary>Animates a vector shader property of a renderer through a <see cref="MaterialPropertyBlock"/>.</summary>
        public static TweenHandle MaterialPropertyVector(Renderer target, string propertyName, Vector4 endValue, float duration)
            => TweenEngine.Instance.CreateMaterialPropertyVector(target, propertyName, endValue, duration);

        public static TweenHandle MaterialPropertyVector(Renderer target, string propertyName, Vector4 startValue, Vector4 endValue, float duration)
            => TweenEngine.Instance.CreateMaterialPropertyVector(target, propertyName, endValue, duration, true, startValue);

        // ================================================================ sprites and UI graphics

        /// <summary>Animates a SpriteRenderer's color.</summary>
        public static TweenHandle Color(SpriteRenderer target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.SpriteColor, endValue, duration);

        public static TweenHandle Color(SpriteRenderer target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.SpriteColor, endValue, duration, true, startValue);

        public static TweenHandle Color(SpriteRenderer target, Color endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.SpriteColor, endValue, settings.duration).Configure(settings);

        public static TweenHandle Color(SpriteRenderer target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.SpriteColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a SpriteRenderer's alpha.</summary>
        public static TweenHandle Alpha(SpriteRenderer target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SpriteAlpha, endValue, duration);

        public static TweenHandle Alpha(SpriteRenderer target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SpriteAlpha, endValue, duration, true, startValue);

        public static TweenHandle Alpha(SpriteRenderer target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SpriteAlpha, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a UI Image's color.</summary>
        public static TweenHandle Color(Image target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.ImageColor, endValue, duration);

        public static TweenHandle Color(Image target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.ImageColor, endValue, duration, true, startValue);

        public static TweenHandle Color(Image target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.ImageColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a UI Image's alpha.</summary>
        public static TweenHandle Alpha(Image target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageAlpha, endValue, duration);

        public static TweenHandle Alpha(Image target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageAlpha, endValue, duration, true, startValue);

        public static TweenHandle Alpha(Image target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageAlpha, endValue, settings.duration).Configure(settings);

        public static TweenHandle Alpha(Image target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageAlpha, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates an Image's fill amount (radial / linear fill).</summary>
        public static TweenHandle FillAmount(Image target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageFillAmount, endValue, duration);

        public static TweenHandle FillAmount(Image target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageFillAmount, endValue, duration, true, startValue);

        public static TweenHandle FillAmount(Image target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.ImageFillAmount, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a legacy UI Text's color.</summary>
        public static TweenHandle Color(Text target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.TextColor, endValue, duration);

        public static TweenHandle Color(Text target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.TextColor, endValue, duration, true, startValue);

        public static TweenHandle Color(Text target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.TextColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a legacy UI Text's alpha.</summary>
        public static TweenHandle Alpha(Text target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TextAlpha, endValue, duration);

        public static TweenHandle Alpha(Text target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TextAlpha, endValue, duration, true, startValue);

        public static TweenHandle Alpha(Text target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TextAlpha, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a TextMeshPro text's color.</summary>
        public static TweenHandle Color(TMP_Text target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.TMPColor, endValue, duration);

        public static TweenHandle Color(TMP_Text target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.TMPColor, endValue, duration, true, startValue);

        public static TweenHandle Color(TMP_Text target, Color endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.TMPColor, endValue, settings.duration).Configure(settings);

        public static TweenHandle Color(TMP_Text target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.TMPColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a TextMeshPro text's alpha.</summary>
        public static TweenHandle Alpha(TMP_Text target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPAlpha, endValue, duration);

        public static TweenHandle Alpha(TMP_Text target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPAlpha, endValue, duration, true, startValue);

        public static TweenHandle Alpha(TMP_Text target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPAlpha, endValue, settings.duration).Configure(settings);

        public static TweenHandle Alpha(TMP_Text target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPAlpha, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Reveals a TextMeshPro text character by character by animating <c>maxVisibleCharacters</c>.</summary>
        public static TweenHandle MaxVisibleCharacters(TMP_Text target, int endValue, float duration)
            => TweenEngine.Instance.CreateInt(target, TweenType.TMPMaxVisibleCharacters, endValue, duration);

        public static TweenHandle MaxVisibleCharacters(TMP_Text target, int startValue, int endValue, float duration)
            => TweenEngine.Instance.CreateInt(target, TweenType.TMPMaxVisibleCharacters, endValue, duration, true, startValue);

        /// <summary>Animates a TextMeshPro text's font size.</summary>
        public static TweenHandle FontSize(TMP_Text target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPFontSize, endValue, duration);

        public static TweenHandle FontSize(TMP_Text target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPFontSize, endValue, duration, true, startValue);

        public static TweenHandle FontSize(TMP_Text target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.TMPFontSize, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a CanvasGroup's alpha, fading every child UI element at once.</summary>
        public static TweenHandle Alpha(CanvasGroup target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CanvasAlpha, endValue, duration);

        public static TweenHandle Alpha(CanvasGroup target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CanvasAlpha, endValue, duration, true, startValue);

        public static TweenHandle Alpha(CanvasGroup target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CanvasAlpha, endValue, settings.duration).Configure(settings);

        public static TweenHandle Alpha(CanvasGroup target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CanvasAlpha, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);
    }
}
