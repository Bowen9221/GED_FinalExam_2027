# RTween - High Performance Tweening System


A lightweight, high-performance tweening animation system for Unity with visual animator, shake/punch effects, and comprehensive editor tools. Optimized for mobile platforms with zero garbage allocation during runtime.

## ✨ Features

### Core Tweening
- **Transform Animations**: Position, rotation, scale (world & local space)
- **UI Animations**: RectTransform, anchored position, size delta
- **Visual Effects**: Color, alpha, fade (auto-detects Image, Text, TextMeshPro, SpriteRenderer, Material)
- **Camera Effects**: Field of view, orthographic size
- **Audio Control**: Volume, pitch
- **Light Control**: Intensity, color
- **Custom Values**: Tween any float value with callback

### Advanced Features
- **30+ Easing Functions**: Linear, Quad, Cubic, Quart, Quint, Sine, Expo, Circ, Back, Elastic, Bounce (In/Out/InOut)
- **Custom Animation Curves**: SetEase(AnimationCurve) support for custom easing
- **Repeat Modes**: Restart, Yoyo, Incremental, Rewind with infinite loop support
- **Sequences**: Chain multiple tweens with precise timing control
- **Special Effects**: Shake and Punch effects for impacts, camera shake, UI feedback
- **Visual Animator Component**: Create animations directly in the Inspector without code
- **Async/Await Support**: Directly await any TweenHandle for zero-allocation asynchronous flows
- **Coroutine Support**: `yield return handle.AsYieldInstruction()` when you prefer coroutines
- **Target-based Kill**: Kill all active tweens targeting a specific object/Transform via RTween.Kill(target)
- **Lifecycle Callbacks**: `OnStart`, `OnUpdate`, `OnComplete` and `OnKill` - the last one fires when an animation is cut short, so cleanup never has to guess
- **Replay & Scrubbing**: `Restart()` replays a live handle without reallocating, and `Scrub(time)` previews any point of the timeline without firing the animation's own callbacks
- **Deterministic Stepping**: `RTweenConfig.ManualUpdate` + `RTween.Tick()` drive time yourself for exact, frame-rate independent playback
- **Runtime Debugger**: Monitor active tweens with real-time performance metrics
- **Memory Safe**: Strict zero GC allocations during runtime using typed struct fields and object pooling

### Animation Control
- **From → To Values**: Every tween accepts an explicit start value (`Move(target, from, to, duration)`) instead of always starting from the current value
- **Inspector-Ready Settings**: `RTweenSettings`, `RTweenSettings<T>` and `RShakeSettings` structs can be serialized on your own MonoBehaviours, so artists can retune timing without code
- **Update Type**: Run a tween in `Update`, `LateUpdate` (cameras, character controllers) or `FixedUpdate` (physics)
- **Unscaled Time**: Animate menus and UI while `Time.timeScale` is `0`
- **End Delay & Time Scale**: Delay the callbacks after the last cycle, and speed up, slow down or rewind an animation (negative time scale) per tween
- **Scrubbable Handles**: Read and set `Progress` and `ElapsedTime`, inspect `InterpolationFactor`, `RepeatCount` and `TimeScale`, or call `Complete()` to jump to the end
- **Cancel-Safe Cleanup**: `OnKill` fires when a tween is killed, cleared by `KillAll()` or dropped because its target was destroyed - and never for an animation that completed, so it pairs cleanly with `OnComplete`

### New Targets
- **Material Property Block**: Tween shader properties without instancing materials (`MaterialPropertyFloat/Color/Vector`)
- **TextMeshPro**: Typewriter effects via `MaxVisibleCharacters`, plus `FontSize`
- **UGUI**: `FillAmount`, `SliderValue`, `ScrollRectNormalizedPosition`, `UIOffsetMin/Max`, `UIPivot`, `SizeDeltaX/Y`
- **Euler Rotation**: `EulerRotation` / `LocalEulerRotation` for angle-based rotation without quaternion surprises
- **UI Toolkit**: Opacity, scale, rotation, translate, size, position, text color and background color on any `VisualElement`, plus shake/punch effects
- **Typed Custom Tweens**: `RTween.Custom` for float, Vector2/3/4, Color, Quaternion and Rect

### Performance
- ⚡ Optimized for mobile devices
- 🎯 True Zero GC runtime using strict concrete fields to avoid boxing/unboxing
- 🔄 Object Pooled internally via TweenDataPool to reuse tween states
- 📊 Built-in performance monitoring and warnings
- 🔧 Automatic memory leak detection

## 🚀 Quick Start

### Basic Code Usage

```csharp
using RG.Tweening;
using UnityEngine;

public class TweenExample : MonoBehaviour
{
    // Traditional callback usage
    void Start()
    {
        // Move to position
        RTween.Move(transform, new Vector3(5, 0, 0), 1f)
            .SetEase(EaseType.OutQuad)
            .OnComplete(() => Debug.Log("Movement complete!"));

        // Fade out UI
        RTween.Alpha(GetComponent<CanvasGroup>(), 0f, 0.5f)
            .SetDelay(0.5f);

        // Scale punch effect
        RTweenEffects.QuickPunchScale(transform);
    }

    // Modern async/await usage (Zero GC allocations!)
    async void Awake()
    {
        // Wait for movement to complete
        await RTween.Move(transform, new Vector3(5, 0, 0), 1f)
            .SetEase(EaseType.OutQuad);
            
        Debug.Log("Async movement complete!");
    }
}
```

### From → To, Update Type and Unscaled Time

```csharp
// Start from an explicit value instead of the current one
RTween.Move(transform, Vector3.zero, Vector3.up * 5, 1f);

// UI that keeps animating while Time.timeScale is 0 (pause menu)
RTween.Alpha(panel, 0f, 0.4f).SetUseUnscaledTime();

// Animate a camera in LateUpdate, after the character controller moved it
RTween.FieldOfView(camera, 30f, 0.5f).SetUpdateType(UpdateType.LateUpdate);

// Delay the callbacks after the animation, then rewind at twice the speed
RTween.Scale(transform, Vector3.one * 2f, 1f)
    .SetEndDelay(0.2f)
    .SetTimeScale(2f)
    .OnComplete(() => Debug.Log("Settled!"));
```

### Deterministic Time (Manual Update)

By default Unity's player loop advances RTween. Enable `ManualUpdate` to take that over and step the engine yourself — useful for deterministic simulations, replays, scrubbing and headless tests, where the exact delta of every step matters.

```csharp
RTweenConfig.ManualUpdate = true;

RTween.Move(transform, Vector3.up * 5f, 1f);

// Advance one simulated frame. Every phase runs in Unity's order
// (FixedUpdate → Update → LateUpdate), so each tween moves exactly once.
RTween.Tick(1f / 60f);

// 60 deterministic steps = exactly one second, no matter the frame rate.
for (int i = 0; i < 60; i++) RTween.Tick(1f / 60f);

// Pass separate deltas when unscaled tweens should run at a different rate.
RTween.Tick(deltaTime: 0.016f, unscaledDeltaTime: 0.016f);

// Or drive a single phase yourself.
RTween.Tick(UpdateType.LateUpdate, 0.016f, 0.016f);

RTweenConfig.ManualUpdate = false; // hand time back to Unity
```

Each phase advances exactly once per `Tick`, with the delta you pass — so if your `UpdateType.FixedUpdate` tweens should track physics, drive that phase with a fixed delta instead of the frame delta. Calling `RTween.Tick()` while `ManualUpdate` is `false` logs a one-time warning, because the tweens would otherwise advance twice per frame.

### Lifecycle Callbacks

```csharp
RTween.Move(transform, Vector3.up * 3f, 0.5f)
    .OnStart(() => Debug.Log("took off"))
    .OnUpdate(() => Debug.Log("still flying"))
    .OnComplete(() => Debug.Log("landed"))
    .OnKill(() => Debug.Log("was cut short"));
```

`OnComplete` and `OnKill` are mutually exclusive: a tween that finished never reports a kill. `OnKill` covers every way an animation can be cut short - `Kill()`, `Kill(true)` is a completion so it does *not* count, `RTween.Kill(target)`, `RTween.KillAll()`, and a target being destroyed. Use it to undo whatever the animation was driving:

```csharp
RTween.Scale(impact.transform, Vector3.one * 1.4f, 0.2f)
    .OnComplete(() => impact.SetActive(false))
    .OnKill(() => impact.SetActive(false)); // cancelled before it popped
```

### Replay and Scrubbing

```csharp
var tween = RTween.Move(transform, Vector3.up * 5f, 1f);

tween.Scrub(0.5f);  // preview the half-way pose, then hold there
tween.Scrub(1f);    // preview the end pose - OnComplete does NOT fire
tween.Resume();     // play on from wherever the cursor was left

tween.Restart();    // rewind to the first frame and arm the callbacks again
tween.Restart();    // ...and again, with no reallocation
```

Scrubbing mutes `OnStart`/`OnUpdate`/`OnComplete` (and a sequence's callback steps) so dragging a timeline cursor never triggers the animation's side effects, while custom value tweens still report the previewed value. It also pauses the tween so the player loop cannot fight your cursor.

`Restart()` applies the start value immediately and re-arms the callbacks, so the same handle replays instead of allocating a new tween. A tween that already finished has been pooled and cannot be restarted - only ignored.

### Inspector-Driven Animations

```csharp
public class Popup : MonoBehaviour
{
    // Fully editable in the Inspector: duration, delay, ease, repeats, update type...
    [SerializeField] RTweenSettings<Vector3> showSettings = new RTweenSettings<Vector3>(
        Vector3.one, duration: 0.35f, ease: EaseType.OutBack);

    [SerializeField] RTweenSettings hideSettings = RTweenSettings.Default(0.2f);

    void Start() => RTween.Scale(transform, showSettings);

    public void Hide() => RTween.Scale(transform, Vector3.zero, hideSettings)
        .OnComplete(() => gameObject.SetActive(false));
}
```

### UI Toolkit (VisualElement)

```csharp
using UnityEngine.UIElements;

var root = uiDocument.rootVisualElement;

// Fade a screen in while its game is paused
RTween.UIOpacity(root, 0f, 1f, 0.25f).SetUseUnscaledTime();

// Deterministic pop-in
RTween.UIScale(card, 0.85f, 1f, 0.25f).SetEase(EaseType.OutBack);

// Slide in without disturbing the layout
RTween.UITranslate(panel, new Vector2(-40f, 0f), Vector2.zero, 0.3f);

// Invalid form field
RTweenEffects.QuickUIShake(errorLabel, 12f);
```

### Using Sequences

```csharp
RTween.Sequence()
    .Add(RTween.Move(transform, Vector3.up * 2, 0.5f))
    .Wait(0.2f)
    .Add(RTween.Scale(transform, Vector3.one * 1.5f, 0.3f))
    .With(RTween.Rotation(transform, Quaternion.Euler(0, 180, 0), 0.3f)) // parallel step
    .CallAt(1.2f, () => Debug.Log("Done at 1.2s!"))
    .Play();
```

### Visual Animator Component

1. Add **RTweenAnimator** component to any GameObject
2. Click **"+ Add Animation"** in Inspector
3. Configure animation type, duration, easing
4. Set play mode (OnEnable, OnStart, Manual, etc.)
5. Press Play!

No code required for simple animations!

## 📖 API Reference

### Core Tweening Methods

#### Transform
```csharp
RTween.Move(Transform target, Vector3 endValue, float duration)
RTween.MoveX/Y/Z(Transform target, float endValue, float duration)
RTween.LocalMove(Transform target, Vector3 endValue, float duration)
RTween.Rotation(Transform target, Quaternion endValue, float duration)
RTween.Scale(Transform target, Vector3 endValue, float duration)
RTween.Jump(Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration)
```

#### UI
```csharp
RTween.UIMove(RectTransform target, Vector2 endValue, float duration)
RTween.SizeDelta(RectTransform target, Vector2 endValue, float duration)
RTween.Alpha(CanvasGroup target, float endValue, float duration)
```

#### Visual
```csharp
RTween.Color(Image/Text/TMP_Text/SpriteRenderer target, Color endValue, float duration)
RTween.Alpha(Image/Text/TMP_Text/SpriteRenderer target, float endValue, float duration)
```

#### UI Toolkit
```csharp
RTween.UIOpacity(VisualElement target, float endValue, float duration)
RTween.UIScale(VisualElement target, float endValue, float duration)
RTween.UIRotation(VisualElement target, float endValue, float duration)
RTween.UITranslate(VisualElement target, Vector2 endValue, float duration)
RTween.UISize(VisualElement target, Vector2 endValue, float duration)
RTween.UIPosition(VisualElement target, Vector2 endValue, float duration)
RTween.UIColor(VisualElement target, Color endValue, float duration)
RTween.UIBackgroundColor(VisualElement target, Color endValue, float duration)
RTweenEffects.ShakeUIPosition(VisualElement target, float strength, float duration)
RTweenEffects.PunchUIPosition(VisualElement target, Vector2 punch, float duration)
```

#### More Targets
```csharp
RTween.FillAmount(Image target, float endValue, float duration)
RTween.SliderValue(Slider target, float endValue, float duration)
RTween.ScrollRectNormalizedPosition(ScrollRect target, Vector2 endValue, float duration)
RTween.MaxVisibleCharacters(TMP_Text target, int endValue, float duration) // typewriter
RTween.FontSize(TMP_Text target, float endValue, float duration)
RTween.EulerRotation(Transform target, Vector3 endValue, float duration)
RTween.UIOffsetMin(RectTransform target, Vector2 endValue, float duration)
RTween.UIOffsetMax(RectTransform target, Vector2 endValue, float duration)
RTween.UIPivot(RectTransform target, Vector2 endValue, float duration)
RTween.MaterialPropertyFloat(Renderer target, string propertyName, float endValue, float duration)
RTween.MaterialPropertyColor(Renderer target, string propertyName, Color endValue, float duration)
RTween.Custom(Vector3 from, Vector3 to, float duration, Action<Vector3> onUpdate)
```

#### Inspector Settings
```csharp
RTweenSettings          // timing only: duration, delay, endDelay, ease, easeCurve, repeats,
                        //               updateType, useUnscaledTime, timeScale
RTweenSettings<T>       // the same plus endValue, startValue and hasStartValue
RShakeSettings          // strength, duration, frequency, randomness, falloff, easeBetweenShakes

RTween.Move(target, endValue, RTweenSettings settings)
RTween.Move(target, RTweenSettings<Vector3> settings)   // value comes from the Inspector
RTweenEffects.ShakePosition(target, RShakeSettings settings)
```

#### Effects
```csharp
RTweenEffects.ShakePosition(Transform target, float strength, float duration)
RTweenEffects.ShakeCamera(Camera camera, float strength, float duration)
RTweenEffects.PunchScale(Transform target, Vector3 punch, float duration)
RTweenEffects.QuickCameraShake(Camera camera, float intensity = 0.3f)
```

### Tween Control

```csharp
TweenHandle handle = RTween.Move(transform, Vector3.zero, 1f);

// Chaining methods
handle.SetEase(EaseType.OutBack)
      .SetEase(myAnimationCurve) // Custom ease curves
      .SetDelay(0.5f)
      .SetEndDelay(0.2f)
      .SetRepeat(3, RepeatType.Yoyo)
      .SetUpdateType(UpdateType.LateUpdate)
      .SetUseUnscaledTime()
      .SetTimeScale(2f) // negative reverses time (rewind)
      .OnStart(() => { })
      .OnUpdate(() => { })
      .OnComplete(() => { });

// Control
handle.Pause();
handle.Resume();
handle.Kill(); // Stop immediately
handle.Kill(true); // Complete and stop
handle.Complete(); // Jump to the end value and fire the callbacks

// Inspect and scrub
float progress = handle.Progress;
handle.SetProgress(0.5f); // half-way
float elapsed = handle.ElapsedTime;
bool paused = handle.IsPaused;
```

### Global Control

```csharp
RTween.KillAll();
RTween.Kill(targetTransform); // Kill all active tweens on a specific target
RTween.PauseAll();
RTween.ResumeAll();

// Diagnostics
bool globallyPaused = RTween.IsPaused;
int active = RTween.ActiveTweenCount;
int peak = RTween.MaxActiveTweens;   // highest simultaneous count this session
int paused = RTween.PausedTweenCount;
int pooled = RTween.PooledTweenCount;
long created = RTween.TotalCreated;
long completed = RTween.TotalCompleted;
int onThisObject = RTween.GetTweenCount(targetTransform);

// Configuration (call once at startup)
RTweenConfig.MaxActiveTweens = 2000;
RTweenConfig.WarnOnZeroDuration = false;
RTweenConfig.PreWarmPool(256); // pre-allocate states before the first level loads
```

## 🎮 Ease Types

Linear, InSine, OutSine, InOutSine, InQuad, OutQuad, InOutQuad, InCubic, OutCubic, InOutCubic, InQuart, OutQuart, InOutQuart, InQuint, OutQuint, InOutQuint, InExpo, OutExpo, InOutExpo, InCirc, OutCirc, InOutCirc, InBack, OutBack, InOutBack, InElastic, OutElastic, InOutElastic, InBounce, OutBounce, InOutBounce, Custom Curve (AnimationCurve)

## 🔧 Editor Tools

### RTween Animator (Component)
Visual animation creation without coding. Features:
- 40+ animation types
- Play modes: OnEnable, OnStart, Manual, OnTriggerEnter, OnCollisionEnter, OnMouseDown
- Sequence support
- From/To values
- UnityEvents: OnStart, OnUpdate, OnComplete
- Live preview controls in play mode

### RTween Debugger (Window > RTween > Debugger)
Real-time monitoring:
- Engine statistics: active, paused, pooled, peak, created and completed counts
- Text filter and paused-only filter
- Per-tween card: type, target, ease, update type, timing, progress bar and repeat label
- Pause/Resume/Kill for a single tween, plus Pause All / Resume All / Kill All
- Performance warnings when the peak tween count gets suspiciously high

## 📚 Examples Included

The package includes comprehensive example scenes:
- **Demo3D**: 3D object animations, camera effects
- **DemoUI**: UI animations, menu transitions
- **RTweenDemoManager**: Main demo controller
- **RTweenUIDemoManager**: UI-specific demos

## ⚙️ Best Practices

### Performance Tips
1. **Reuse Handles**: Store handles instead of creating new tweens repeatedly
2. **Kill Unused Tweens**: Always kill tweens when objects are destroyed using RTween.Kill(gameObject)
3. **Use Async/Await**: Take advantage of zero-allocation awaits for sequential triggers
4. **Use Sequences**: More efficient than multiple individual tweens
5. **Pool Objects**: Reuse GameObjects when possible

### Mobile Optimization
```csharp
// Good: Minimal allocation (No boxing, pooled internally)
RTween.Move(transform, targetPos, 1f).SetEase(EaseType.OutQuad);

// Best: Kill target when destroyed/disabled
void OnDisable() 
{
    RTween.Kill(gameObject); // Stops all active tweens on this object cleanly
}
```

## 🐛 Troubleshooting

### Tweens Not Working
- Ensure GameObject is active
- Check if tween was killed prematurely
- Verify target component exists
- Check RTween Debugger for active tweens

### Performance Issues
- Open RTween Debugger (Window > RTween > Debugger)
- Check active tween count (should be < 50)
- Look for memory leak warnings
- Kill unnecessary infinite tweens

### Editor Issues
- Tweens automatically cleanup when exiting play mode
- Use RTweenAnimator for inspector-based animations
- Check console for warning messages

## 🧪 Tests

The package ships with a PlayMode test suite in `RTweens/Tests/Runtime` (Unity Test Framework). Open **Window > General > Test Runner**, pick the **PlayMode** tab and run `RG.Tweening.Tests.Runtime`.

- **Core engine** - lifecycle, progress and scrubbing, from/to overloads, settings flavours, delays, time scale (including rewinding), unscaled time, every `RepeatType` and easing edge cases.
- **Sequences** - `Add` / `Wait` / `Call` / `With` / `At` / `CallAt` ordering, one-shot semantics and kill propagation to children.
- **UI Toolkit** - opacity, scale, rotation, translate, size, position and color tweens plus the UI shake helpers.
- **Effects and diagnostics** - shakes and punches restoring their base value, counters, the active-tween snapshot and the configured limits.
- **Lifecycle and replay** - `OnKill` semantics (fired once, only for cancelled tweens), `Restart()` replay and `Scrub()` previews, including that scrubbing never fires callbacks and does not consume a sequence's callback steps.
- **Zero allocation** - regression tests assert the creation, completion, sequence-building, UI Toolkit and engine-tick paths allocate `0` managed bytes once the pools are warm.
- **Deterministic stepping** - `RTweenConfig.ManualUpdate` + `RTween.Tick()` tests are fully synchronous, so exact-value assertions do not depend on the frame rate.

The tests expect the target to be an actual Unity project with the package installed; the assembly is guarded by `UNITY_INCLUDE_TESTS`, so it compiles to nothing in player builds.

## 📝 Changelog

### Version 2.1.0
- **From → To Overloads**: Every tween accepts an explicit start value.
- **Inspector Settings**: `RTweenSettings`, `RTweenSettings<T>` and `RShakeSettings` for designer-driven timing and values.
- **Update Type & Unscaled Time**: `Update`, `LateUpdate`, `FixedUpdate` and `Time.timeScale = 0` support, per tween.
- **End Delay & Time Scale**: Callback delay and per-tween speed (negative rewinds).
- **New Targets**: Material property block, TMP typewriter, Image fill, Slider, ScrollRect, euler rotation, typed custom tweens.
- **UI Toolkit**: `VisualElement` opacity, scale, rotation, translate, size, position, color and background color, plus UI Toolkit shake/punch effects.
- **Sequence Tools**: `With`, `At`, `CallAt`, `TotalDuration`.
- **Handle API**: `Progress`/`SetProgress`, `ElapsedTime`, `InterpolationFactor`, `Complete()`, `AsYieldInstruction()`.
- **Diagnostics**: `RTweenInfo`, `RTween.GetActiveTweens`, runtime statistics and `RTweenConfig` (including `PreWarmPool`).
- **Rewritten Effects**: Shake and punch are now allocation-free engine tweens that no longer drift or depend on the frame rate.
- **Fixed**: Shake/punch drift, animator play modes, from-value snapping during delays, debugger never listing tweens, unqueryable global pause.

### Version 2.0.0
- **True Zero GC Runtime**: Eliminated boxing of value types through specialized fields.
- **TweenData Pooling**: Added stack pooling to prevent allocations during initialization.
- **Async/Await Support**: Await handles directly with Zero-allocations.
- **Target-based Kill**: Call `RTween.Kill(target)` directly.
- **Custom Animation Curves**: Ease via `AnimationCurve`.
- **Cached Unity Checks**: Highly optimized native-to-managed bridge updates.

### Version 1.0.0
- Initial release
- Core tweening system
- Visual animator component
- Shake and punch effects
- Runtime debugger
- 30+ easing functions
- Sequence support

## 🤝 Support

- **Email**: zeemdev1@gmail.com
- **Discord**: [Join our community](https://discord.gg/xEFerZQR)
- **Forum**: [Unity Forum Thread](https://discussions.unity.com/t/rtween-high-performance-tweening-system/1696750)

## 🙏 Credits

Developed by ZeeM-Dev
Inspired by DOTween, PrimeTween, and the Unity community

---

**⭐ If you enjoy RTween, please leave a review on the Asset Store!**