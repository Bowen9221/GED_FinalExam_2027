using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RG.Tweening
{
    public static partial class RTween
    {
        // ================================================================ UI layout

        /// <summary>Animates a RectTransform's anchored position.</summary>
        public static TweenHandle UIMove(RectTransform target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIMove, endValue, duration);

        public static TweenHandle UIMove(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIMove, endValue, duration, true, startValue);

        public static TweenHandle UIMove(RectTransform target, Vector2 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIMove, endValue, settings.duration).Configure(settings);

        public static TweenHandle UIMove(RectTransform target, RTweenSettings<Vector2> settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIMove, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the X component of a RectTransform's anchored position.</summary>
        public static TweenHandle UIMoveX(RectTransform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveX, endValue, duration);

        public static TweenHandle UIMoveX(RectTransform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveX, endValue, duration, true, startValue);

        public static TweenHandle UIMoveX(RectTransform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveX, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the Y component of a RectTransform's anchored position.</summary>
        public static TweenHandle UIMoveY(RectTransform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveY, endValue, duration);

        public static TweenHandle UIMoveY(RectTransform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveY, endValue, duration, true, startValue);

        public static TweenHandle UIMoveY(RectTransform target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveY, endValue, settings.duration).Configure(settings);

        public static TweenHandle UIMoveY(RectTransform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.UIMoveY, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a RectTransform's size delta.</summary>
        public static TweenHandle SizeDelta(RectTransform target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.SizeDelta, endValue, duration);

        public static TweenHandle SizeDelta(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.SizeDelta, endValue, duration, true, startValue);

        public static TweenHandle SizeDelta(RectTransform target, Vector2 endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.SizeDelta, endValue, settings.duration).Configure(settings);

        public static TweenHandle SizeDelta(RectTransform target, RTweenSettings<Vector2> settings)
            => TweenEngine.Instance.CreateVector2(target, TweenType.SizeDelta, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the width of a RectTransform's size delta.</summary>
        public static TweenHandle SizeDeltaX(RectTransform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SizeDeltaX, endValue, duration);

        public static TweenHandle SizeDeltaX(RectTransform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SizeDeltaX, endValue, duration, true, startValue);

        public static TweenHandle SizeDeltaX(RectTransform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SizeDeltaX, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates only the height of a RectTransform's size delta.</summary>
        public static TweenHandle SizeDeltaY(RectTransform target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SizeDeltaY, endValue, duration);

        public static TweenHandle SizeDeltaY(RectTransform target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SizeDeltaY, endValue, duration, true, startValue);

        public static TweenHandle SizeDeltaY(RectTransform target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SizeDeltaY, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a RectTransform's <c>offsetMin</c>.</summary>
        public static TweenHandle UIOffsetMin(RectTransform target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIOffsetMin, endValue, duration);

        public static TweenHandle UIOffsetMin(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIOffsetMin, endValue, duration, true, startValue);

        /// <summary>Animates a RectTransform's <c>offsetMax</c>.</summary>
        public static TweenHandle UIOffsetMax(RectTransform target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIOffsetMax, endValue, duration);

        public static TweenHandle UIOffsetMax(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIOffsetMax, endValue, duration, true, startValue);

        /// <summary>Animates a RectTransform's pivot.</summary>
        public static TweenHandle UIPivot(RectTransform target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIPivot, endValue, duration);

        public static TweenHandle UIPivot(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.UIPivot, endValue, duration, true, startValue);

        /// <summary>Animates a UI Slider's value.</summary>
        public static TweenHandle SliderValue(Slider target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SliderValue, endValue, duration);

        public static TweenHandle SliderValue(Slider target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SliderValue, endValue, duration, true, startValue);

        public static TweenHandle SliderValue(Slider target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.SliderValue, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a ScrollRect's normalized scroll position.</summary>
        public static TweenHandle ScrollRectNormalizedPosition(ScrollRect target, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.ScrollRectNormalizedPosition, endValue, duration);

        public static TweenHandle ScrollRectNormalizedPosition(ScrollRect target, Vector2 startValue, Vector2 endValue, float duration)
            => TweenEngine.Instance.CreateVector2(target, TweenType.ScrollRectNormalizedPosition, endValue, duration, true, startValue);

        // ================================================================ cameras, audio, lights

        /// <summary>Animates a camera's field of view.</summary>
        public static TweenHandle FieldOfView(Camera target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraFOV, endValue, duration);

        public static TweenHandle FieldOfView(Camera target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraFOV, endValue, duration, true, startValue);

        public static TweenHandle FieldOfView(Camera target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraFOV, endValue, settings.duration).Configure(settings);

        public static TweenHandle FieldOfView(Camera target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraFOV, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a camera's orthographic size.</summary>
        public static TweenHandle OrthographicSize(Camera target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraOrthoSize, endValue, duration);

        public static TweenHandle OrthographicSize(Camera target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraOrthoSize, endValue, duration, true, startValue);

        public static TweenHandle OrthographicSize(Camera target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.CameraOrthoSize, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates an AudioSource's volume.</summary>
        public static TweenHandle Volume(AudioSource target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioVolume, endValue, duration);

        public static TweenHandle Volume(AudioSource target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioVolume, endValue, duration, true, startValue);

        public static TweenHandle Volume(AudioSource target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioVolume, endValue, settings.duration).Configure(settings);

        public static TweenHandle Volume(AudioSource target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioVolume, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates an AudioSource's pitch.</summary>
        public static TweenHandle Pitch(AudioSource target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioPitch, endValue, duration);

        public static TweenHandle Pitch(AudioSource target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioPitch, endValue, duration, true, startValue);

        public static TweenHandle Pitch(AudioSource target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.AudioPitch, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a Light's intensity.</summary>
        public static TweenHandle Intensity(Light target, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LightIntensity, endValue, duration);

        public static TweenHandle Intensity(Light target, float startValue, float endValue, float duration)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LightIntensity, endValue, duration, true, startValue);

        public static TweenHandle Intensity(Light target, float endValue, RTweenSettings settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LightIntensity, endValue, settings.duration).Configure(settings);

        public static TweenHandle Intensity(Light target, RTweenSettings<float> settings)
            => TweenEngine.Instance.CreateFloat(target, TweenType.LightIntensity, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        /// <summary>Animates a Light's color.</summary>
        public static TweenHandle Color(Light target, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.LightColor, endValue, duration);

        public static TweenHandle Color(Light target, Color startValue, Color endValue, float duration)
            => TweenEngine.Instance.CreateColor(target, TweenType.LightColor, endValue, duration, true, startValue);

        public static TweenHandle Color(Light target, RTweenSettings<Color> settings)
            => TweenEngine.Instance.CreateColor(target, TweenType.LightColor, settings.endValue, settings.duration, settings.hasStartValue, settings.startValue).Configure(settings);

        // ================================================================ custom values

        /// <summary>
        /// Animates any float value and pushes the result into a callback. Use it for values RTween does not know
        /// about: shader floats, custom counters, player stats and so on.
        /// </summary>
        public static TweenHandle Value(float startValue, float endValue, float duration, Action<float> onUpdate)
            => TweenEngine.Instance.CreateCustomFloat(startValue, endValue, duration, onUpdate);

        public static TweenHandle Value(float startValue, float endValue, float duration, Action<float> onUpdate, object target)
            => TweenEngine.Instance.CreateCustomFloat(startValue, endValue, duration, onUpdate, target);

        public static TweenHandle Value(float startValue, float endValue, RTweenSettings settings, Action<float> onUpdate)
            => TweenEngine.Instance.CreateCustomFloat(startValue, endValue, settings.duration, onUpdate).Configure(settings);

        public static TweenHandle Value(RTweenSettings<float> settings, Action<float> onUpdate)
            => TweenEngine.Instance.CreateCustomFloat(settings.hasStartValue ? settings.startValue : 0f, settings.endValue, settings.duration, onUpdate).Configure(settings);

        /// <summary>Animates a float value with a callback. Alias of <see cref="Value(float, float, float, Action{float})"/>.</summary>
        public static TweenHandle Custom(float startValue, float endValue, float duration, Action<float> onUpdate)
            => TweenEngine.Instance.CreateCustomFloat(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Vector2 value with a callback.</summary>
        public static TweenHandle Custom(Vector2 startValue, Vector2 endValue, float duration, Action<Vector2> onUpdate)
            => TweenEngine.Instance.CreateCustomVector2(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Vector3 value with a callback.</summary>
        public static TweenHandle Custom(Vector3 startValue, Vector3 endValue, float duration, Action<Vector3> onUpdate)
            => TweenEngine.Instance.CreateCustomVector3(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Vector4 value with a callback.</summary>
        public static TweenHandle Custom(Vector4 startValue, Vector4 endValue, float duration, Action<Vector4> onUpdate)
            => TweenEngine.Instance.CreateCustomVector4(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Color value with a callback.</summary>
        public static TweenHandle Custom(Color startValue, Color endValue, float duration, Action<Color> onUpdate)
            => TweenEngine.Instance.CreateCustomColor(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Quaternion value with a callback.</summary>
        public static TweenHandle Custom(Quaternion startValue, Quaternion endValue, float duration, Action<Quaternion> onUpdate)
            => TweenEngine.Instance.CreateCustomQuaternion(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Rect value with a callback.</summary>
        public static TweenHandle Custom(Rect startValue, Rect endValue, float duration, Action<Rect> onUpdate)
            => TweenEngine.Instance.CreateCustomRect(startValue, endValue, duration, onUpdate);

        /// <summary>Animates a Vector3 value with a callback, driven entirely by inspector settings.</summary>
        public static TweenHandle Custom(RTweenSettings<Vector3> settings, Action<Vector3> onUpdate)
            => TweenEngine.Instance.CreateCustomVector3(settings.hasStartValue ? settings.startValue : Vector3.zero, settings.endValue, settings.duration, onUpdate).Configure(settings);

        /// <summary>Animates a Color value with a callback, driven entirely by inspector settings.</summary>
        public static TweenHandle Custom(RTweenSettings<Color> settings, Action<Color> onUpdate)
            => TweenEngine.Instance.CreateCustomColor(settings.hasStartValue ? settings.startValue : UnityEngine.Color.white, settings.endValue, settings.duration, onUpdate).Configure(settings);

        /// <summary>Invokes a callback after a delay, without allocating a coroutine or a <c>WaitForSeconds</c>.</summary>
        public static TweenHandle DelayedCall(float delay, Action callback)
            => TweenEngine.Instance.CreateDelayedCall(delay, callback);

        /// <summary>
        /// Invokes a callback after a delay, linked to <paramref name="target"/>: the delayed call is dropped
        /// automatically when the target is destroyed.
        /// </summary>
        public static TweenHandle DelayedCall(float delay, Action callback, object target)
            => TweenEngine.Instance.CreateDelayedCall(delay, callback, target);

        // ================================================================ sequences

        /// <summary>
        /// Creates a sequence builder for chaining animations with precise timing.
        /// Always finish the chain with <c>Play()</c> - builders are recycled, so they are one-shot.
        /// </summary>
        public static TweenSequence Sequence()
            => TweenSequencePool.Get();

        // ================================================================ control

        /// <summary>Stops a specific tween. With <paramref name="complete"/> it jumps to the end value first.</summary>
        public static void Kill(TweenHandle handle, bool complete = false)
            => TweenEngine.Instance.Kill(handle, complete);

        /// <summary>Stops every tween animating <paramref name="target"/>.</summary>
        public static void Kill(object target, bool complete = false)
            => TweenEngine.Instance.Kill(target, complete);

        /// <summary>Stops every running tween.</summary>
        public static void KillAll()
            => TweenEngine.Instance.KillAll();

        /// <summary>Pauses a specific tween.</summary>
        public static void Pause(TweenHandle handle)
            => TweenEngine.Instance.Pause(handle);

        /// <summary>Resumes a previously paused tween.</summary>
        public static void Resume(TweenHandle handle)
            => TweenEngine.Instance.Resume(handle);

        /// <summary>Pauses every running tween. Handy for pause menus.</summary>
        public static void PauseAll()
            => TweenEngine.Instance.PauseAll();

        /// <summary>Resumes every paused tween.</summary>
        public static void ResumeAll()
            => TweenEngine.Instance.ResumeAll();

        /// <summary>
        /// Rewinds a tween to its first frame and re-arms its callbacks, so the same handle replays without being
        /// recreated.
        /// </summary>
        public static void Restart(TweenHandle handle)
            => TweenEngine.ExistingInstance?.Restart(handle.id);

        /// <summary>
        /// Moves a tween's cursor to <paramref name="elapsedTime"/> seconds, applies the value and pauses it,
        /// without firing the tween's callbacks. Use it for timeline scrubbing and previews.
        /// </summary>
        public static void Scrub(TweenHandle handle, float elapsedTime)
            => TweenEngine.ExistingInstance?.Scrub(handle.id, elapsedTime);

        // ================================================================ manual stepping

        /// <summary>
        /// Advances every animation by <paramref name="deltaTime"/> seconds without waiting for Unity's player loop.
        /// </summary>
        /// <remarks>
        /// Turn on <see cref="RTweenConfig.ManualUpdate"/> first: the engine then stops advancing on its own and only
        /// moves when you tick it. Use separate deltas when unscaled tweens should run at a different rate.<br/>
        /// Every phase is advanced in the order Unity would (FixedUpdate, Update, LateUpdate), so each tween moves
        /// exactly once per call. Calling this while the automatic loop is still running logs a one-time warning,
        /// because animations would advance twice per frame.
        /// </remarks>
        /// <example>
        /// <code>
        /// RTweenConfig.ManualUpdate = true;
        /// RTween.Move(transform, target, 1f);
        ///
        /// for (int i = 0; i < 60; i++)
        ///     RTween.Tick(1f / 60f); // one simulated second, exactly 60 deterministic steps
        /// </code>
        /// </example>
        public static void Tick(float deltaTime)
            => Tick(deltaTime, deltaTime);

        /// <summary>Advances every animation by the given scaled and unscaled deltas.</summary>
        public static void Tick(float deltaTime, float unscaledDeltaTime)
        {
            TweenEngine engine = TweenEngine.ExistingInstance;
            if (engine == null) return;

            if (!RTweenConfig.ManualUpdate) engine.WarnManualTickWhileAutomatic();
            engine.TickAll(deltaTime, unscaledDeltaTime);
        }

        /// <summary>
        /// Advances only the tweens of <paramref name="phase"/> by the given deltas, for callers that want to
        /// interleave their own FixedUpdate / Update / LateUpdate work with specific tweens.
        /// </summary>
        public static void Tick(UpdateType phase, float deltaTime, float unscaledDeltaTime)
        {
            TweenEngine engine = TweenEngine.ExistingInstance;
            if (engine == null) return;

            if (!RTweenConfig.ManualUpdate) engine.WarnManualTickWhileAutomatic();
            engine.Tick(phase, deltaTime, unscaledDeltaTime);
        }

        /// <summary>Number of tweens currently animating <paramref name="target"/>.</summary>
        public static int GetTweenCount(object target)
            => TweenEngine.Instance.GetTweenCount(target);

        // ================================================================ diagnostics

        /// <summary>Number of currently running tweens.</summary>
        public static int ActiveTweenCount => TweenEngine.Instance.ActiveTweenCount;

        /// <summary>Highest number of simultaneous tweens seen in this session.</summary>
        public static int MaxActiveTweens => TweenEngine.Instance.MaxActiveTweens;

        /// <summary>True while every animation is paused through <see cref="PauseAll"/>.</summary>
        public static bool IsPaused => TweenEngine.Instance.IsPaused;

        /// <summary>Number of animations created since startup. Diagnostic counter, never reset.</summary>
        public static long TotalCreated => TweenEngine.Instance.TotalCreated;

        /// <summary>Number of animations that ran to completion, excluding killed ones. Diagnostic counter.</summary>
        public static long TotalCompleted => TweenEngine.Instance.TotalCompleted;

        /// <summary>Number of paused tweens.</summary>
        public static int PausedTweenCount => TweenEngine.Instance.PausedTweenCount;

        /// <summary>Number of tween states sitting in the internal pool.</summary>
        public static int PooledTweenCount => TweenEngine.Instance.PooledTweenCount;

        /// <summary>
        /// Fills <paramref name="results"/> with a snapshot of every running tween. Used by the RTween Debugger
        /// window and available for custom in-game tooling.
        /// </summary>
        public static void GetActiveTweens(List<RTweenInfo> results)
        {
            if (results == null) return;

            results.Clear();
            TweenEngine.Instance.FillDiagnostics(results);
        }
    }
}
