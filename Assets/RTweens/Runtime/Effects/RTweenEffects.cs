using UnityEngine;
using UnityEngine.UIElements;

namespace RG.Tweening
{
    /// <summary>
    /// Procedural shake and punch effects.
    /// </summary>
    /// <remarks>
    /// Unlike the rest of RTween these are not simple value interpolations: they are first-class engine tweens,
    /// which means they are allocation free, frame-rate independent (values are sampled at <c>vibrato</c> samples
    /// per second and interpolated), they honour every tween modifier such as delay, repeats and time scale,
    /// and they always restore the animated object exactly where it started.
    /// </remarks>
    public static class RTweenEffects
    {
        const EaseType EaseBetweenShakes = EaseType.OutQuad;
        const EaseType FalloffEase = EaseType.Linear;

        /// <summary>Converts a DOTween-style <c>0..180</c> randomness value to the engine's <c>0..1</c> range.</summary>
        static float NormalizeRandomness(float randomness)
        {
            return Mathf.Clamp01(randomness / 180f);
        }

        static float NormalizeFrequency(int vibrato)
        {
            return vibrato < 1 ? 1f : vibrato;
        }

        // ================================================================ shake

        /// <summary>Shakes a transform's world position.</summary>
        /// <param name="strength">Maximum offset in world units.</param>
        /// <param name="duration">Length of the effect in seconds.</param>
        /// <param name="vibrato">Shakes per second. Higher values feel sharper.</param>
        /// <param name="randomness">0..180. 0 shakes every axis together, 180 shakes each axis independently.</param>
        /// <param name="fadeOut">Fade the shake out towards the end.</param>
        public static TweenHandle ShakePosition(Transform target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakePosition, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        /// <summary>Shakes a transform's local position.</summary>
        public static TweenHandle ShakeLocalPosition(Transform target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeLocalPosition, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        /// <summary>Shakes a transform's world rotation.</summary>
        /// <param name="strength">Maximum rotation offset in degrees.</param>
        public static TweenHandle ShakeRotation(Transform target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeRotation, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        /// <summary>Shakes a transform's local rotation.</summary>
        public static TweenHandle ShakeLocalRotation(Transform target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeLocalRotation, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        /// <summary>Shakes a transform's local scale.</summary>
        public static TweenHandle ShakeScale(Transform target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeScale, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        /// <summary>Shakes a camera by animating the local position of its transform.</summary>
        public static TweenHandle ShakeCamera(Camera camera, float strength, float duration, int vibrato = 10, bool fadeOut = true)
        {
            if (camera == null) return default;

            return ShakeLocalPosition(camera.transform, strength, duration, vibrato, 90f, fadeOut);
        }

        /// <summary>Shakes a UI element's anchored position.</summary>
        public static TweenHandle ShakeUIPosition(RectTransform target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeUIPosition, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        // ================================================================ punch

        /// <summary>Punches a transform's world position: a sharp impact that returns to the original position.</summary>
        /// <param name="punch">Direction and amplitude of the impact.</param>
        /// <param name="vibrato">Oscillations per second.</param>
        /// <param name="elasticity">How quickly the oscillation settles. Higher values decay faster.</param>
        public static TweenHandle PunchPosition(Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchPosition, target, punch, duration, NormalizeFrequency(vibrato), elasticity, false);

        /// <summary>Punches a transform's local position.</summary>
        public static TweenHandle PunchLocalPosition(Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchLocalPosition, target, punch, duration, NormalizeFrequency(vibrato), elasticity, false);

        /// <summary>Punches a transform's world rotation (degrees).</summary>
        public static TweenHandle PunchRotation(Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchRotation, target, punch, duration, NormalizeFrequency(vibrato), elasticity, false);

        /// <summary>Punches a transform's local rotation (degrees).</summary>
        public static TweenHandle PunchLocalRotation(Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchLocalRotation, target, punch, duration, NormalizeFrequency(vibrato), elasticity, false);

        /// <summary>Punches a transform's local scale.</summary>
        public static TweenHandle PunchScale(Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchScale, target, punch, duration, NormalizeFrequency(vibrato), elasticity, false);

        /// <summary>Punches a UI element's anchored position.</summary>
        public static TweenHandle PunchUIPosition(RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchUIPosition, target, new Vector3(punch.x, punch.y, 0f), duration, NormalizeFrequency(vibrato), elasticity, false);

        // ---------------------------------------------------------------- UI Toolkit

        /// <summary>Shakes a UI Toolkit element by animating its style translation.</summary>
        /// <param name="strength">Maximum offset in pixels.</param>
        /// <param name="vibrato">Shakes per second. Higher values feel sharper.</param>
        /// <param name="randomness">0..180. 0 shakes both axes together, 180 shakes each axis independently.</param>
        public static TweenHandle ShakeUIPosition(VisualElement target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeUIElementPosition, target, Vector3.one * strength, duration,
                NormalizeFrequency(vibrato), NormalizeRandomness(randomness), fadeOut, EaseBetweenShakes, FalloffEase, false);

        /// <summary>Punches a UI Toolkit element's position: a sharp impact that returns to the original offset.</summary>
        public static TweenHandle PunchUIPosition(VisualElement target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f)
            => TweenEngine.Instance.CreatePunch(TweenType.PunchUIElementPosition, target, new Vector3(punch.x, punch.y, 0f), duration, NormalizeFrequency(vibrato), elasticity, false);

        /// <summary>Quick shake for a UI Toolkit element.</summary>
        public static TweenHandle QuickUIShake(VisualElement target, float intensity = 10f)
            => ShakeUIPosition(target, intensity, 0.3f, 15, 90f, true);

        // ================================================================ settings driven

        /// <summary>Shakes a transform's local position using inspector tweakable settings.</summary>
        public static TweenHandle ShakeLocalPosition(Transform target, RShakeSettings settings)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeLocalPosition, target, settings.strength, settings.duration,
                settings.frequency <= 0f ? 10f : settings.frequency, Mathf.Clamp01(settings.randomness), settings.enableFalloff,
                settings.easeBetweenShakes, settings.falloffEase, settings.useUnscaledTime);

        /// <summary>Shakes a transform's world position using inspector tweakable settings.</summary>
        public static TweenHandle ShakePosition(Transform target, RShakeSettings settings)
            => TweenEngine.Instance.CreateShake(TweenType.ShakePosition, target, settings.strength, settings.duration,
                settings.frequency <= 0f ? 10f : settings.frequency, Mathf.Clamp01(settings.randomness), settings.enableFalloff,
                settings.easeBetweenShakes, settings.falloffEase, settings.useUnscaledTime);

        /// <summary>Shakes a UI Toolkit element using inspector tweakable settings.</summary>
        public static TweenHandle ShakeUIPosition(VisualElement target, RShakeSettings settings)
            => TweenEngine.Instance.CreateShake(TweenType.ShakeUIElementPosition, target, settings.strength, settings.duration,
                settings.frequency <= 0f ? 10f : settings.frequency, Mathf.Clamp01(settings.randomness), settings.enableFalloff,
                settings.easeBetweenShakes, settings.falloffEase, settings.useUnscaledTime);

        /// <summary>Shakes a camera using inspector tweakable settings.</summary>
        public static TweenHandle ShakeCamera(Camera camera, RShakeSettings settings)
        {
            if (camera == null) return default;

            return TweenEngine.Instance.CreateShake(TweenType.ShakeLocalPosition, camera.transform, settings.strength,
                settings.duration, settings.frequency <= 0f ? 10f : settings.frequency, Mathf.Clamp01(settings.randomness),
                settings.enableFalloff, settings.easeBetweenShakes, settings.falloffEase, settings.useUnscaledTime);
        }

        // ================================================================ convenience

        /// <summary>Quick camera shake for impacts.</summary>
        public static TweenHandle QuickCameraShake(Camera camera, float intensity = 0.3f)
            => ShakeCamera(camera, intensity, 0.3f, 20, true);

        /// <summary>Quick scale punch for button press feedback.</summary>
        public static TweenHandle QuickPunchScale(Transform target, float intensity = 0.2f)
            => PunchScale(target, Vector3.one * intensity, 0.3f, 10, 1f);

        /// <summary>Quick shake for a UI element.</summary>
        public static TweenHandle QuickUIShake(RectTransform target, float intensity = 10f)
            => ShakeUIPosition(target, intensity, 0.3f, 15, 90f, true);

        /// <summary>Short, sharp shake for hits.</summary>
        public static TweenHandle ImpactShake(Transform target, float strength = 0.5f)
            => ShakeLocalPosition(target, strength, 0.2f, 20, 90f, true);

        /// <summary>Continuous shake for earthquakes, explosions and similar effects.</summary>
        public static TweenHandle ContinuousShake(Transform target, float strength, float duration)
            => ShakeLocalPosition(target, strength, duration, 30, 90f, false);

        /// <summary>Directional recoil, for example when taking damage.</summary>
        public static TweenHandle HitPunch(Transform target, Vector3 direction, float force = 0.5f)
            => PunchLocalPosition(target, direction * force, 0.4f, 8, 0.8f);

        /// <summary>Pop effect: the object snaps slightly smaller and springs back with an OutBack ease.</summary>
        public static TweenHandle PopEffect(Transform target, float intensity = 0.3f)
        {
            if (target == null) return default;

            Vector3 originalScale = target.localScale;
            Vector3 squashedScale = originalScale * (1f - intensity);

            return RTween.Scale(target, squashedScale, originalScale, 0.3f).SetEase(EaseType.OutBack);
        }

        /// <summary>Wobble effect: a rotation shake.</summary>
        public static TweenHandle WobbleEffect(Transform target, float strength = 15f, float duration = 0.5f)
            => ShakeRotation(target, strength, duration, 8, 90f, true);
    }
}
