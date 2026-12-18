namespace RG.Tweening
{
    /// <summary>
    /// Easing function applied to a tween's normalized progress.
    /// </summary>
    public enum EaseType
    {
        Linear,
        InSine, OutSine, InOutSine,
        InQuad, OutQuad, InOutQuad,
        InCubic, OutCubic, InOutCubic,
        InQuart, OutQuart, InOutQuart,
        InQuint, OutQuint, InOutQuint,
        InExpo, OutExpo, InOutExpo,
        InCirc, OutCirc, InOutCirc,
        InBack, OutBack, InOutBack,
        InElastic, OutElastic, InOutElastic,
        InBounce, OutBounce, InOutBounce
    }

    /// <summary>
    /// How a tween behaves when it repeats.
    /// </summary>
    public enum RepeatType
    {
        /// <summary>Play the animation again from the start value.</summary>
        Restart,
        /// <summary>Alternate direction each repeat. The easing is mirrored on the way back.</summary>
        Yoyo,
        /// <summary>Keep the end value and continue further by the same delta each repeat.</summary>
        Incremental,
        /// <summary>Play backwards each repeat, as if time was reversed. The easing is reversed on the way back.</summary>
        Rewind
    }

    /// <summary>
    /// Which Unity update phase drives a tween.
    /// </summary>
    public enum UpdateType
    {
        Update,
        LateUpdate,
        FixedUpdate
    }

    /// <summary>
    /// Value kind stored in a <see cref="MaterialPropertyBlock"/> animation.
    /// </summary>
    internal enum MaterialPropertyValueType
    {
        Float,
        Color,
        Vector
    }

    internal enum TweenType
    {
        // Transform
        Move, MoveX, MoveY, MoveZ,
        LocalMove, LocalMoveX, LocalMoveY, LocalMoveZ,
        Rotation, LocalRotation,
        EulerRotation, LocalEulerRotation,
        Scale, ScaleX, ScaleY, ScaleZ,
        Jump,

        // Material
        MaterialColor, MaterialAlpha,
        MaterialPropertyFloat, MaterialPropertyColor, MaterialPropertyVector,

        // Sprites
        SpriteColor, SpriteAlpha,

        // UGUI
        ImageColor, ImageAlpha, ImageFillAmount,
        TextColor, TextAlpha,
        TMPColor, TMPAlpha, TMPMaxVisibleCharacters, TMPFontSize,
        CanvasAlpha,
        UIMove, UIMoveX, UIMoveY,
        SizeDelta, SizeDeltaX, SizeDeltaY,
        UIOffsetMin, UIOffsetMax, UIPivot,
        SliderValue,
        ScrollRectNormalizedPosition,

        // Cameras / audio / lights
        CameraFOV, CameraOrthoSize,
        AudioVolume, AudioPitch,
        LightIntensity, LightColor,

        // Custom values
        CustomValue, CustomVector2, CustomVector3, CustomVector4,
        CustomColor, CustomQuaternion, CustomRect,

        // Structure
        DelayedCall, Sequence,

        // UI Toolkit
        UIElementOpacity, UIElementScale, UIElementRotation, UIElementTranslation,
        UIElementSize, UIElementPosition, UIElementColor, UIElementBackgroundColor,

        // Shake / punch effects
        ShakePosition, ShakeLocalPosition, ShakeRotation, ShakeLocalRotation, ShakeScale, ShakeUIPosition,
        PunchPosition, PunchLocalPosition, PunchRotation, PunchLocalRotation, PunchScale, PunchUIPosition,
        ShakeUIElementPosition, PunchUIElementPosition
    }
}
