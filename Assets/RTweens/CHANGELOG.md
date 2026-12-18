# Changelog

All notable changes to RTween will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.2.0] - 2026-10-06

### Added

#### Demo scenes

- **`Demo Scenes/Demo2D.unity`** - 2D UI playground covering fade, move, resize, color, typewriter, shake, punch, sequences, easing comparison, loops, progress/slider, delayed calls, incremental loops, pause/resume and kill-all.
- **`Demo Scenes/Demo3D.unity`** - 3D playground for the transform, material and camera tweens.
- **`DemoPressPunch`** - button press feedback component used by the demo buttons.
- Demo controller scripts, materials and textures under `Demo Scenes/`.

## [2.1.0] - 2026-09-25

### Added

#### Inspector-ready settings

- **`RTweenSettings`** - serializable timing/behaviour struct (`duration`, `delay`, `endDelay`, `ease`, `easeCurve`, `repeatCount`, `repeatType`, `updateType`, `useUnscaledTime`, `timeScale`) usable as a `[SerializeField]` field.
- **`RTweenSettings<T>`** - the same struct plus `endValue`, `startValue` and `hasStartValue`, so a designer can define a whole animation in the Inspector. Helpers: `ForDirection(bool)`, `WithStartValue(T)`, `WithRepeat(int, RepeatType)`, `WithUnscaledTime(bool)`, `WithUpdateType(UpdateType)`, `WithEase(AnimationCurve)`.
- **`RShakeSettings`** - serializable shake configuration (`strength`, `duration`, `frequency`, `randomness`, `enableFalloff`, `falloffEase`, `easeBetweenShakes`, `useUnscaledTime`).

#### New overload flavours for every tween

- **From/To overloads**: every animation type now accepts an explicit start value, for example `Move(target, startValue, endValue, duration)`. Previously a tween could only start from the object's current value.
- **Settings overloads**: `Move(target, endValue, RTweenSettings)` for code-driven timing and `Move(target, RTweenSettings<Vector3>)` for Inspector-driven animations. The same pair exists for UI, visuals, camera, audio and light tweens.

#### Time control

- **`UpdateType`** (`Update`, `LateUpdate`, `FixedUpdate`) per tween via `.SetUpdateType()`, `settings.updateType` or the animator. Late-updated targets (cameras, character controllers, Cinemachine rigs) can be animated in the matching phase.
- **Unscaled time** per tween via `.SetUseUnscaledTime()`, `settings.useUnscaledTime` or the animator, so menus and UI keep animating while `Time.timeScale` is `0`.
- **`endDelay`** - pause between the last cycle and the callbacks, via `.SetEndDelay()`.
- **Per-tween time scale** via `.SetTimeScale()`. A negative value reverses time, so the animation runs towards its start value and completes there; combine it with `SetProgress` / `SetElapsedTime` to rewind a finished animation.
- **`RepeatType.Rewind`** - a repeat mode that plays each cycle backwards (the ease is re-evaluated instead of mirrored like `Yoyo`).

#### New animation targets

- **Material property block tweens**: `MaterialPropertyFloat`, `MaterialPropertyColor`, `MaterialPropertyVector` (no material instancing, works with GPU instancing).
- **TextMeshPro**: `MaxVisibleCharacters` (typewriter effect) and `FontSize`.
- **UGUI**: `FillAmount` (Image), `SliderValue`, `ScrollRectNormalizedPosition`, `UIOffsetMin`, `UIOffsetMax`, `UIPivot`, `SizeDeltaX`, `SizeDeltaY`.
- **Rotation in euler angles**: `EulerRotation`, `LocalEulerRotation` (shortest-path safe, no quaternion interpolation surprises).

#### UI Toolkit (VisualElement)

- **Full runtime UI Toolkit support**: `RTween.UIOpacity`, `UIScale` (uniform and per axis), `UIRotation`, `UITranslate`, `UISize`, `UIPosition`, `UIColor` and `UIBackgroundColor` animate a `UnityEngine.UIElements.VisualElement` through the same four overload flavours as the rest of the API (current value, explicit start value, inline `RTweenSettings`, Inspector driven `RTweenSettings<T>`).
- **`RTweenEffects.ShakeUIPosition(VisualElement, ...)`**, **`PunchUIPosition(VisualElement, ...)`** and **`QuickUIShake(VisualElement, ...)`** (plus an `RShakeSettings` overload) shake a UI Toolkit element by animating its style translation and restore the original offset when they end.
- **A dedicated UI Toolkit overload** of `UIRotation` that adds whole extra turns, so a spinner can end up exactly straight.
- Styles are written inline, so RTween composes cleanly with USS classes, and current values are read from `resolvedStyle` while the element is attached to a panel (inline style before that), which makes animations deterministic without forcing a start value.

#### Custom values

- **Typed `Custom` overloads** for `float`, `Vector2`, `Vector3`, `Vector4`, `Color`, `Quaternion` and `Rect`, with and without a target, plus `RTweenSettings` variants. `Value` remains as the simple float shortcut.

#### Sequences

- **`With(tween)`** - run a tween in parallel with the previous step.
- **`At(time, tween)`** and **`CallAt(time, callback)`** - place a step at an absolute time.
- **`TotalDuration`** and **`Count`** - inspect the built sequence before playing it.

#### Handle API

- **`Progress`** (read/write through `SetProgress`) - scrub an animation to any point.
- **`ElapsedTime`** / **`SetElapsedTime()`**, **`InterpolationFactor`**, **`RepeatCount`**, **`Duration`**, **`IsPaused`**, **`TimeScale`**.
- **`Complete()`** - jump to the end value and fire the callbacks.
- **`AsYieldInstruction()`** - `yield return handle.AsYieldInstruction();` in coroutines, alongside the existing zero-allocation `await`.

#### Diagnostics and configuration

- **`RTweenInfo`** - public read-only snapshot of a running animation (type, target, handle, progress, elapsed, delay, repeats, ease, update type, time scale), with a `RepeatLabel` helper.
- **`RTween.GetActiveTweens(List<RTweenInfo>)`**, **`RTween.GetTweenCount(target)`**, **`RTween.ActiveTweenCount`**, **`RTween.PausedTweenCount`**, **`RTween.PooledTweenCount`**, **`RTween.MaxActiveTweens`** (peak), **`RTween.IsPaused`**, **`RTween.TotalCreated`**, **`RTween.TotalCompleted`**.
- **`RTweenConfig`** - `MaxActiveTweens` hard cap (an explicit error instead of a silently degraded frame rate), `WarnOnZeroDuration`, and `PreWarmPool(capacity)` to pre-allocate tween states, sequence builders and timeline lists.

### Changed

- **Shake and punch are now first-class engine tweens** instead of value tweens wrapping a callback. They are allocation free, sample the noise at `frequency` (vibrato) samples per second and interpolate between the samples (frame-rate independent), respect `randomness`, `enableFalloff` and `easeBetweenShakes`, honour every tween modifier (delay, repeats, time scale, unscaled time) and always restore the animated value exactly to where it started.
- **`RTweenEffects`** gained `RShakeSettings` overloads (`ShakePosition`, `ShakeLocalPosition`, `ShakeCamera`) and keeps the existing convenience signatures.
- **`RTweenAnimator`** can now use an explicit from value, `UpdateType` and unscaled time per animation, exposes `autoPlay`, and snap-to-start no longer runs the animation during the delay.
- **RTween Debugger window** was rewritten on top of the public diagnostics API. It shows engine statistics (active, paused, pooled, peak, created, completed), a text filter, a paused-only filter, per-tween progress and pause/resume/kill buttons, and it tracks global pause state.
- **`RG.Tweening.Editor`** asmdef now references `Unity.TextMeshPro` (the editor tooling touches TMP types through the public `RTween` API).
- **No asmdef or package changes are needed for UI Toolkit**: `UnityEngine.UIElementsModule` ships with the engine. Internally the engine aliases `UnityEngine.UIElements.VisualElement`, because `UnityEngine.UIElements` and `UnityEngine.UI` both declare types named `Image` and `Slider`, which would otherwise make every uGUI tween ambiguous in that file.
- **Documentation** updated across `README.md`, `QUICK_START.md` and `API_REFERENCE.md`.

### Fixed

- **Shake and punch effects permanently moved the object.** The animated offset was applied on top of the object's current value and never subtracted again, so a repeated shake drifted the object away and its position was different after the animation than before it.
- **Shake and punch ignored `vibrato` and `randomness`.** They called `Random.Range` every frame, which made the effect frame-rate dependent (a 144 Hz build shook measurably harder than a 60 Hz one) and produced a jitter instead of a shake.
- **Shake, punch and quick effects allocated garbage.** Each call captured a closure over the target and the sampled values, breaking the zero-allocation guarantee in the effects layer.
- **Animations with a from value snapped to their end value during the delay.** The from value is now applied at the correct time, and a delayed tween no longer shows its final pose while waiting.
- **`RTweenAnimator` ignored several play modes.** The serialized `autoStart` field was never read, so animations configured to play on enable/trigger/collision could silently never start.
- **`RTween.PauseAll()` state could not be queried**, so a pause menu and the animation system could disagree about whether animations were running. The new `RTween.IsPaused` reports the global pause state.
- **Sequence builders allocated on every `RTween.Sequence()` call.** Builders and their item lists now come from `TweenSequencePool` / `SequenceItemListPool` and are reset before reuse.
- **The Debugger window never listed anything.** It looked up `RGames.Tweening.TweenEngine` in `Assembly-CSharp`, a type and assembly that do not exist (the engine is `RG.Tweening.TweenEngine` inside the runtime assembly), so every reflection call failed silently.
- **The Debugger "Kill All" button** could not run while the engine was paused, which is exactly when it is most useful.

## [2.0.0] - 2026-06-XX

### Added

- **Zero-Allocation Runtime**: Completely eliminated boxing/unboxing of value types (`Vector3`, `Vector2`, `float`, `Quaternion`, `Color`) by adding typed concrete fields to `TweenData` and specialized method signatures to `TweenEngine`.
- **TweenData Object Pooling**: Implemented high-performance stack-based pooling for `TweenData` using the internal `TweenDataPool` to eliminate heap allocations during tween creation.
- **Async/Await Support**: Added custom zero-allocation `TweenAwaiter` struct and `GetAwaiter()` to `TweenHandle`, allowing direct use of C# `await` on any `TweenHandle` without task allocations.
- **Target-based Kill Overload**: Added `RTween.Kill(object target, bool complete)` to stop and cleanup all active tweens targeting a specific object/Transform.
- **Custom Animation Curve Easing**: Added support for Unity's `AnimationCurve` inside `TweenHandle.SetEase(AnimationCurve)` to allow custom non-linear easing paths.
- **Optimized Unity Object Check**: Cached target type check and added a dedicated `isUnityObject` flag to avoid expensive C++ to C# native bridge crossing on null checks in the main loop.
- **Safe Iterator**: Replaced dictionary key allocations inside the update loop with struct enumerator loops.

## [1.0.0] - 2026-01-XX

### Added

- Core tweening system with 40+ animation types
- Transform animations (Move, Rotate, Scale) for world and local space
- UI animations (RectTransform, anchored position, size delta)
- Visual effects (Color, Alpha) with auto-detection for Image, Text, TextMeshPro, SpriteRenderer, Material
- Camera tweening (FOV, orthographic size)
- Audio tweening (Volume, Pitch)
- Light tweening (Intensity, Color)
- Custom value tweening with callbacks
- 30+ easing functions (Linear, Quad, Cubic, Quart, Quint, Sine, Expo, Circ, Back, Elastic, Bounce)
- Repeat modes: Restart, Yoyo, Incremental
- Infinite loop support (-1 repeat count)
- Sequence system for chaining tweens
- Delay support for individual tweens
- Event callbacks: OnStart, OnUpdate, OnComplete
- RTweenAnimator component for visual animation creation
- Play modes: OnEnable, OnStart, Manual, OnTriggerEnter, OnCollisionEnter, OnMouseDown
- From/To value support in animator
- Custom target support (animate objects other than self)
- Shake effects: Position, Rotation, Scale, Camera, UI
- Punch effects: Position, Rotation, Scale, UI
- Quick effect methods for common use cases
- RTween Debugger window for runtime monitoring
- Real-time tween count display
- Performance warnings (50+ tweens, 100+ critical)
- Individual tween progress visualization
- Memory leak detection (tweens active > 5 minutes)
- Custom editor for RTweenAnimator with foldout states
- Editor play mode controls (Play, Stop, Pause, Resume)
- Auto-cleanup when exiting play mode
- Zero garbage allocation during runtime
- Automatic destroyed object cleanup
- Support for Unity 6 and newer

## [Unreleased]

### Added

- **`OnKill` lifecycle callback.** `TweenHandle.OnKill(Action)` reports a tween that is removed without completing — killed explicitly, cleared by `RTween.KillAll()`, or dropped because its target was destroyed. `OnComplete` and `OnKill` are mutually exclusive (a tween that finished never reports a kill), which makes cleanup code such as hiding an impact effect or restoring a material deterministic instead of defensive. Sequence children report their own kills too.
- **Replay and scrubbing.** `TweenHandle.Restart()` rewinds a live tween to its first frame, re-applies the start value and re-arms `OnStart`/`OnComplete`, so the same handle replays without allocating a replacement. `TweenHandle.Scrub(float elapsedTime)` previews any point of the timeline: it writes the value and pauses the tween while muting `OnStart`/`OnUpdate`/`OnComplete` (and a sequence's callback steps), so a timeline cursor never triggers the animation's own side effects; custom value tweens still report the previewed value. Static wrappers `RTween.Restart(handle)` and `RTween.Scrub(handle, time)` are provided as well.
- **Deterministic manual stepping.** Set `RTweenConfig.ManualUpdate = true` to stop the engine advancing on its own, then drive time with `RTween.Tick(deltaTime)`, `RTween.Tick(deltaTime, unscaledDeltaTime)` or `RTween.Tick(UpdateType, deltaTime, unscaledDeltaTime)`. Every phase runs in Unity's order (FixedUpdate → Update → LateUpdate), so a tween advances exactly once per call regardless of how many phases it spans. Intended for deterministic simulation, replays, scrubbing and headless tests; calling `Tick()` while `ManualUpdate` is `false` logs a one-time warning because tweens would advance twice per frame.

### Fixed

- **Negative time scale now fires `OnComplete`.** A tween rewound past its start value used to be removed without invoking its completion callback; it now settles on the start value and completes there, matching what the 2.1.0 notes described and what a positive time scale does at the end value. The same applies to rewound sequences.

### Planned Features

- Timeline integration
- Undo/Redo support in editor
- Tween presets/templates
- Path-based motion tweening
- Spline support
- Material property tweening (beyond color)
- Shader property animations
- Mesh deformation tweening
- 2D physics integration
- Rigidbody velocity/force tweening
- Advanced sequence editor
- Visual scripting support
- Addressables integration

### Performance

- Optimized for mobile platforms
- Pooled internal structures to prevent GC
- Efficient dictionary-based tween management
- Batch callback execution to prevent collection modification
- Automatic memory leak warnings

### Testing

- Automated test suite (`RTweens/Tests/Runtime`, Unity Test Framework) covering the core engine and the UI Toolkit tweens: lifecycle and end values, progress/scrubbing, from/to overloads, `RTweenSettings` flavours, start/end delays, time scale (including rewinding), unscaled time, every `RepeatType`, easing edge cases, sequences (Add/Wait/Call/With/At/CallAt/kill propagation), shake & punch restoration, diagnostics counters and the configuration limits.
- Allocation regression tests that assert the creation, completion, sequence-building and UI Toolkit paths allocate **zero managed bytes** once the pools are warm.

### Documentation

- Comprehensive README with examples
- XML documentation for public APIs
- Example scenes included
- Best practices guide
- Troubleshooting section

---

## Version History

### Version Numbering

- **Major.Minor.Patch** (e.g., 1.0.0)
- **Major**: Breaking API changes
- **Minor**: New features, backwards compatible
- **Patch**: Bug fixes, performance improvements

### Compatibility

- Unity 2022.2.62f or newer
- Unity 6000.0 or newer
- .NET Standard 2.1
- All platforms supported
- Mobile optimized
