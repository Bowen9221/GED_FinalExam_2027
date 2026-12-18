# RTween API Reference

Complete API documentation for RTween system.

## Table of Contents
- [Core API](#core-api)
- [Transform Tweening](#transform-tweening)
- [UI Tweening](#ui-tweening)
- [Visual Tweening](#visual-tweening)
- [Camera Tweening](#camera-tweening)
- [Audio Tweening](#audio-tweening)
- [Light Tweening](#light-tweening)
- [Custom Values](#custom-values)
- [Sequences](#sequences)
- [Effects](#effects)
- [Additional Targets](#additional-targets)
- [UI Toolkit (VisualElement)](#ui-toolkit-visualelement)
- [Settings Structs](#settings-structs)
- [Timing Control](#timing-control)
- [Control Methods](#control-methods)
- [Diagnostics](#diagnostics)
- [Enums](#enums)

---

## Core API

### RTween Class
Main static class for creating and controlling tweens.

#### Namespace
```csharp
using RG.Tweening;
```

#### Overload Flavours
Every animation method exists in up to four flavours:

```csharp
// 1. from the current value
RTween.Move(Transform target, Vector3 endValue, float duration)

// 2. from an explicit start value
RTween.Move(Transform target, Vector3 startValue, Vector3 endValue, float duration)

// 3. with inline timing
RTween.Move(Transform target, Vector3 endValue, RTweenSettings settings)

// 4. fully Inspector-driven (the end value lives in the settings struct)
RTween.Move(Transform target, RTweenSettings<Vector3> settings)
```

The examples below list flavour 1 only; the other three accept the same target and value types. See [Settings Structs](#settings-structs) for the timing fields and [Timing Control](#timing-control) for update type, unscaled time, end delay and time scale.

---

## Transform Tweening

### Move
Animates a transform's world position.

```csharp
TweenHandle Move(Transform target, Vector3 endValue, float duration)
```

**Parameters:**
- `target` - The transform to animate
- `endValue` - Target world position
- `duration` - Animation duration in seconds

**Returns:** `TweenHandle` - Handle to control the tween

**Example:**
```csharp
RTween.Move(transform, new Vector3(5, 0, 0), 1f);
```

---

### MoveX / MoveY / MoveZ
Animates a single axis of world position.

```csharp
TweenHandle MoveX(Transform target, float endValue, float duration)
TweenHandle MoveY(Transform target, float endValue, float duration)
TweenHandle MoveZ(Transform target, float endValue, float duration)
```

**Parameters:**
- `target` - The transform to animate
- `endValue` - Target position on specified axis
- `duration` - Animation duration in seconds

**Example:**
```csharp
RTween.MoveY(transform, 10f, 2f);
```

---

### LocalMove
Animates a transform's local position.

```csharp
TweenHandle LocalMove(Transform target, Vector3 endValue, float duration)
```

**Example:**
```csharp
RTween.LocalMove(transform, Vector3.up * 2, 1f);
```

---

### LocalMoveX / LocalMoveY / LocalMoveZ
Animates a single axis of local position.

```csharp
TweenHandle LocalMoveX(Transform target, float endValue, float duration)
TweenHandle LocalMoveY(Transform target, float endValue, float duration)
TweenHandle LocalMoveZ(Transform target, float endValue, float duration)
```

---

### Rotation
Animates a transform's world rotation.

```csharp
TweenHandle Rotation(Transform target, Quaternion endValue, float duration)
```

**Example:**
```csharp
RTween.Rotation(transform, Quaternion.Euler(0, 180, 0), 1f);
```

---

### LocalRotation
Animates a transform's local rotation.

```csharp
TweenHandle LocalRotation(Transform target, Quaternion endValue, float duration)
```

---

### Scale
Animates a transform's local scale.

```csharp
TweenHandle Scale(Transform target, Vector3 endValue, float duration)
```

**Example:**
```csharp
RTween.Scale(transform, Vector3.one * 2, 0.5f);
```

---

### ScaleX / ScaleY / ScaleZ
Animates a single axis of local scale.

```csharp
TweenHandle ScaleX(Transform target, float endValue, float duration)
TweenHandle ScaleY(Transform target, float endValue, float duration)
TweenHandle ScaleZ(Transform target, float endValue, float duration)
```

---

### Jump
Animates a transform in an arc motion.

```csharp
TweenHandle Jump(Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration)
```

**Parameters:**
- `target` - The transform to animate
- `endValue` - Target position
- `jumpPower` - Height of the jump
- `numJumps` - Number of jumps to perform
- `duration` - Total animation duration

**Example:**
```csharp
RTween.Jump(transform, new Vector3(5, 0, 0), 2f, 3, 1.5f);
```

---

## UI Tweening

### UIMove
Animates a RectTransform's anchored position.

```csharp
TweenHandle UIMove(RectTransform target, Vector2 endValue, float duration)
```

**Example:**
```csharp
RectTransform rect = GetComponent<RectTransform>();
RTween.UIMove(rect, new Vector2(100, 50), 1f);
```

---

### UIMoveX / UIMoveY
Animates a single axis of anchored position.

```csharp
TweenHandle UIMoveX(RectTransform target, float endValue, float duration)
TweenHandle UIMoveY(RectTransform target, float endValue, float duration)
```

---

### SizeDelta
Animates a RectTransform's size delta.

```csharp
TweenHandle SizeDelta(RectTransform target, Vector2 endValue, float duration)
```

**Example:**
```csharp
RTween.SizeDelta(rect, new Vector2(200, 100), 0.5f);
```

---

## Visual Tweening

### Color
Animates color of UI or sprite components. Auto-detects: Image, Text, TextMeshPro, SpriteRenderer, Material.

```csharp
TweenHandle Color(Image target, Color endValue, float duration)
TweenHandle Color(Text target, Color endValue, float duration)
TweenHandle Color(TMP_Text target, Color endValue, float duration)
TweenHandle Color(SpriteRenderer target, Color endValue, float duration)
TweenHandle Color(Material target, Color endValue, float duration)
```

**Example:**
```csharp
Image image = GetComponent<Image>();
RTween.Color(image, Color.red, 1f);
```

---

### Alpha
Animates alpha transparency. Auto-detects: Image, Text, TextMeshPro, SpriteRenderer, Material, CanvasGroup.

```csharp
TweenHandle Alpha(Image target, float endValue, float duration)
TweenHandle Alpha(Text target, float endValue, float duration)
TweenHandle Alpha(TMP_Text target, float endValue, float duration)
TweenHandle Alpha(SpriteRenderer target, float endValue, float duration)
TweenHandle Alpha(Material target, float endValue, float duration)
TweenHandle Alpha(CanvasGroup target, float endValue, float duration)
```

**Example:**
```csharp
CanvasGroup group = GetComponent<CanvasGroup>();
RTween.Alpha(group, 0f, 0.5f); // Fade out
```

---

## Camera Tweening

### FieldOfView
Animates camera field of view (perspective cameras).

```csharp
TweenHandle FieldOfView(Camera target, float endValue, float duration)
```

**Example:**
```csharp
RTween.FieldOfView(Camera.main, 90f, 2f);
```

---

### OrthographicSize
Animates camera orthographic size (orthographic cameras).

```csharp
TweenHandle OrthographicSize(Camera target, float endValue, float duration)
```

---

## Audio Tweening

### Volume
Animates AudioSource volume.

```csharp
TweenHandle Volume(AudioSource target, float endValue, float duration)
```

**Example:**
```csharp
AudioSource audio = GetComponent<AudioSource>();
RTween.Volume(audio, 0f, 1f); // Fade out
```

---

### Pitch
Animates AudioSource pitch.

```csharp
TweenHandle Pitch(AudioSource target, float endValue, float duration)
```

---

## Light Tweening

### Intensity
Animates Light intensity.

```csharp
TweenHandle Intensity(Light target, float endValue, float duration)
```

**Example:**
```csharp
Light light = GetComponent<Light>();
RTween.Intensity(light, 5f, 1f);
```

---

### Color (Light)
Animates Light color.

```csharp
TweenHandle Color(Light target, Color endValue, float duration)
```

---

## Custom Values

### Value
Animates a custom float value with callback.

```csharp
TweenHandle Value(float startValue, float endValue, float duration, Action<float> onUpdate)
```

**Parameters:**
- `startValue` - Starting value
- `endValue` - Target value
- `duration` - Animation duration
- `onUpdate` - Callback invoked each frame with current value

**Example:**
```csharp
RTween.Value(0f, 100f, 2f, value => 
{
    Debug.Log($"Current: {value}");
    customSlider.value = value;
});
```

---

### DelayedCall
Executes a callback after a delay.

```csharp
TweenHandle DelayedCall(float delay, Action callback)
```

**Example:**
```csharp
RTween.DelayedCall(2f, () => Debug.Log("Delayed!"));
```

---

## Sequences

### Sequence
Creates a new tween sequence for chaining animations.

```csharp
TweenSequence Sequence()
```

#### Sequence Methods

**Add** - Adds a tween to play after the previous one completes
```csharp
TweenSequence Add(TweenHandle tween)
```

**Wait** - Adds a delay
```csharp
TweenSequence Wait(float interval)
```

**Call** - Executes a callback
```csharp
TweenSequence Call(Action callback)
```

**With** - Adds a tween to play simultaneously with previous
```csharp
TweenSequence With(TweenHandle tween)
```

**At** - Adds a tween at specific time
```csharp
TweenSequence At(float time, TweenHandle tween)
```

**Play** - Starts the sequence
```csharp
TweenHandle Play()
```

**Example:**
```csharp
RTween.Sequence()
    .Add(RTween.Move(transform, Vector3.up * 2, 0.5f))
    .Wait(0.3f)
    .Add(RTween.Scale(transform, Vector3.one * 1.5f, 0.3f))
    .Call(() => Debug.Log("Done!"))
    .Play();
```

---

### Sequence Timing Helpers

Tweens added with `Add` run one after another. The helpers below place steps inside that timeline:

```csharp
TweenHandle Play()                          // builds and starts the sequence
TweenSequence Add(TweenHandle tween)        // append after the previous step
TweenSequence Wait(float interval)          // pause, then continue
TweenSequence Call(Action callback)         // run a callback after the previous step
TweenSequence With(TweenHandle tween)       // run in parallel with the previous step
TweenSequence At(float time, TweenHandle tween)   // place a tween at an absolute time
TweenSequence CallAt(float time, Action callback) // call a callback at an absolute time

float TotalDuration { get; }                // built length in seconds
int Count { get; }                          // number of steps
```

**Example:**
```csharp
RTween.Sequence()
    .Add(RTween.Move(transform, Vector3.up * 2, 0.5f))       // 0.0s -> 0.5s
    .With(RTween.Scale(transform, Vector3.one * 1.2f, 0.5f)) // parallel with the move
    .Wait(0.2f)                                              // -> 0.7s
    .At(1f, RTween.Rotation(transform, Quaternion.Euler(0, 180, 0), 0.4f))
    .CallAt(1.2f, () => Debug.Log("Half way"))
    .Add(RTween.Move(transform, Vector3.zero, 0.5f))
    .Play();
```

> Sequence builders are pooled and one-shot: always finish the chain with `Play()`.

---

## Effects

### RTweenEffects Class
Static class for shake and punch effects.

#### Shake Effects

**ShakePosition** - Shakes world position
```csharp
TweenHandle ShakePosition(Transform target, float strength, float duration, 
    int vibrato = 10, float randomness = 90f, bool fadeOut = true)
```

**ShakeLocalPosition** - Shakes local position
```csharp
TweenHandle ShakeLocalPosition(Transform target, float strength, float duration, 
    int vibrato = 10, float randomness = 90f, bool fadeOut = true)
```

**ShakeRotation** - Shakes rotation
```csharp
TweenHandle ShakeRotation(Transform target, float strength, float duration, 
    int vibrato = 10, float randomness = 90f, bool fadeOut = true)
```

**ShakeScale** - Shakes scale
```csharp
TweenHandle ShakeScale(Transform target, float strength, float duration, 
    int vibrato = 10, float randomness = 90f, bool fadeOut = true)
```

**ShakeCamera** - Shakes camera
```csharp
TweenHandle ShakeCamera(Camera camera, float strength, float duration, 
    int vibrato = 10, bool fadeOut = true)
```

**ShakeUIPosition** - Shakes UI element
```csharp
TweenHandle ShakeUIPosition(RectTransform target, float strength, float duration, 
    int vibrato = 10, float randomness = 90f, bool fadeOut = true)
```

**Example:**
```csharp
RTweenEffects.ShakeCamera(Camera.main, 0.5f, 0.3f);
```

---

#### Punch Effects

**PunchPosition** - Punches world position
```csharp
TweenHandle PunchPosition(Transform target, Vector3 punch, float duration, 
    int vibrato = 10, float elasticity = 1f)
```

**PunchLocalPosition** - Punches local position
```csharp
TweenHandle PunchLocalPosition(Transform target, Vector3 punch, float duration, 
    int vibrato = 10, float elasticity = 1f)
```

**PunchRotation** - Punches rotation
```csharp
TweenHandle PunchRotation(Transform target, Vector3 punch, float duration, 
    int vibrato = 10, float elasticity = 1f)
```

**PunchScale** - Punches scale
```csharp
TweenHandle PunchScale(Transform target, Vector3 punch, float duration, 
    int vibrato = 10, float elasticity = 1f)
```

**PunchUIPosition** - Punches UI position
```csharp
TweenHandle PunchUIPosition(RectTransform target, Vector2 punch, float duration, 
    int vibrato = 10, float elasticity = 1f)
```

**Example:**
```csharp
RTweenEffects.PunchScale(transform, Vector3.one * 0.2f, 0.3f);
```

---

#### Quick Effects

**QuickCameraShake** - Quick camera shake
```csharp
TweenHandle QuickCameraShake(Camera camera, float intensity = 0.3f)
```

**QuickPunchScale** - Quick scale punch
```csharp
TweenHandle QuickPunchScale(Transform target, float intensity = 0.2f)
```

**QuickUIShake** - Quick UI shake
```csharp
TweenHandle QuickUIShake(RectTransform target, float intensity = 10f)
```

---

## Additional Targets

Beyond transforms, UI and the auto-detected visuals, RTween can animate these properties.

### Material Property Block
Animate shader properties without creating material instances (safe with GPU instancing and shared materials).

```csharp
TweenHandle MaterialPropertyFloat(Renderer target, string propertyName, float endValue, float duration)
TweenHandle MaterialPropertyFloat(Renderer target, string propertyName, float startValue, float endValue, float duration)
TweenHandle MaterialPropertyColor(Renderer target, string propertyName, Color endValue, float duration)
TweenHandle MaterialPropertyColor(Renderer target, string propertyName, Color startValue, Color endValue, float duration)
TweenHandle MaterialPropertyVector(Renderer target, string propertyName, Vector4 endValue, float duration)
TweenHandle MaterialPropertyVector(Renderer target, string propertyName, Vector4 startValue, Vector4 endValue, float duration)
```

**Example:**
```csharp
RTween.MaterialPropertyFloat(renderer, "_Dissolve", 1f, 0.6f)
    .SetEase(EaseType.InOutQuad);
```

### TextMeshPro
```csharp
TweenHandle MaxVisibleCharacters(TMP_Text target, int endValue, float duration) // typewriter
TweenHandle MaxVisibleCharacters(TMP_Text target, int startValue, int endValue, float duration)
TweenHandle FontSize(TMP_Text target, float endValue, float duration)
TweenHandle FontSize(TMP_Text target, RTweenSettings<float> settings)
```

**Example:**
```csharp
dialogue.maxVisibleCharacters = 0;
RTween.MaxVisibleCharacters(dialogue, dialogue.text.Length, 1.5f)
    .SetEase(EaseType.Linear);
```

### UGUI Extras
```csharp
TweenHandle FillAmount(Image target, float startValue, float endValue, float duration)
TweenHandle SliderValue(Slider target, float startValue, float endValue, float duration)
TweenHandle ScrollRectNormalizedPosition(ScrollRect target, Vector2 startValue, Vector2 endValue, float duration)
TweenHandle UIOffsetMin(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
TweenHandle UIOffsetMax(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
TweenHandle UIPivot(RectTransform target, Vector2 startValue, Vector2 endValue, float duration)
TweenHandle SizeDeltaX(RectTransform target, float startValue, float endValue, float duration)
TweenHandle SizeDeltaY(RectTransform target, float startValue, float endValue, float duration)
```

### Euler Rotation
Angle-based rotation. Unlike quaternion interpolation these take the literal path, which is what you want for continuously spinning objects and gauges.

```csharp
TweenHandle EulerRotation(Transform target, Vector3 endValue, float duration)
TweenHandle EulerRotation(Transform target, Vector3 startValue, Vector3 endValue, float duration)
TweenHandle LocalEulerRotation(Transform target, Vector3 endValue, float duration)
TweenHandle LocalEulerRotation(Transform target, Vector3 startValue, Vector3 endValue, float duration)
```

**Example:**
```csharp
// Spin a full turn instead of doing nothing (start and end quaternions are identical)
RTween.EulerRotation(coin, new Vector3(0f, 360f, 0f), 1f)
    .SetEase(EaseType.Linear);
```

### Typed Custom Tweens
`Value` is the float shortcut; `Custom` covers the other value types and optional target linking.

```csharp
TweenHandle Custom(float startValue, float endValue, float duration, Action<float> onUpdate)
TweenHandle Custom(Vector2 startValue, Vector2 endValue, float duration, Action<Vector2> onUpdate)
TweenHandle Custom(Vector3 startValue, Vector3 endValue, float duration, Action<Vector3> onUpdate)
TweenHandle Custom(Vector4 startValue, Vector4 endValue, float duration, Action<Vector4> onUpdate)
TweenHandle Custom(Color startValue, Color endValue, float duration, Action<Color> onUpdate)
TweenHandle Custom(Quaternion startValue, Quaternion endValue, float duration, Action<Quaternion> onUpdate)
TweenHandle Custom(Rect startValue, Rect endValue, float duration, Action<Rect> onUpdate)

TweenHandle Custom(RTweenSettings<Vector3> settings, Action<Vector3> onUpdate)
TweenHandle Custom(RTweenSettings<Color> settings, Action<Color> onUpdate)
```

**Example:**
```csharp
// Animate a value with no Unity target at all
RTween.Custom(0f, 100f, 1f, value => scoreText.text = value.ToString("0"));
```

---

## UI Toolkit (VisualElement)

Animate runtime UI Toolkit elements from the same API. These tweens write to the element's inline style, so they work together with USS classes and never disturb the layout of neighbouring elements. Current values are read from `resolvedStyle` while the element is attached to a panel, and from the inline style before that (`Runtime/UIElementsModule` is part of the engine, no package needed).

```csharp
using UnityEngine.UIElements;
```

| Method | Animates | Value |
|---|---|---|
| `UIOpacity` | `style.opacity` | `float` (0..1) |
| `UIScale` | `style.scale` | `float` (uniform) or `Vector3` |
| `UIRotation` | `style.rotate` | `float` degrees around Z |
| `UITranslate` | `style.translate` | `Vector2` pixels, layout unaffected |
| `UISize` | `style.width` / `style.height` | `Vector2` pixels |
| `UIPosition` | `style.left` / `style.top` | `Vector2` pixels |
| `UIColor` | `style.color` | `Color` |
| `UIBackgroundColor` | `style.backgroundColor` | `Color` |

Every method comes in the standard four flavours (current value, explicit start value, inline `RTweenSettings`, and `RTweenSettings<T>` driven by the Inspector).

```csharp
// From the current opacity, then back
RTween.UIOpacity(root, 0f, 0.2f)
    .SetEase(EaseType.OutQuad)
    .OnComplete(() => root.style.display = DisplayStyle.None);

// Deterministic pop-in, no matter what the current style is
RTween.UIScale(card, 0.85f, 1f, 0.25f)
    .SetEase(EaseType.OutBack);

// Slide in from the left without touching layout
RTween.UITranslate(panel, new Vector2(-40f, 0f), Vector2.zero, 0.3f)
    .SetEase(EaseType.OutCubic);

// Slide in from the left, layout based
RTween.UIPosition(panel, new Vector2(-40f, 0f), Vector2.zero, 0.3f);

// Spinner that always finishes straight
RTween.UIRotation(spinner, 0f, extraTurns: 3, 1f)
    .SetEase(EaseType.OutCubic);

// Inspector tweakable
[SerializeField] RTweenSettings<float> popupFade = new RTweenSettings<float>(1f, duration: 0.3f);
RTween.UIOpacity(popup, popupFade);
```

### Shake and Punch

```csharp
RTweenEffects.ShakeUIPosition(VisualElement target, float strength, float duration, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
RTweenEffects.ShakeUIPosition(VisualElement target, RShakeSettings settings)
RTweenEffects.PunchUIPosition(VisualElement target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f)
RTweenEffects.QuickUIShake(VisualElement target, float intensity = 10f)
```

They animate `style.translate` around the element's current offset and restore it exactly when the effect ends.

```csharp
// Shake a label when a form field is invalid
RTweenEffects.QuickUIShake(errorLabel, 12f);
```

**Notes**
- Control and diagnostics use the existing object based API: `RTween.Kill(element)`, `RTween.GetTweenCount(element)`, and `RTweenInfo.Target` holds the `VisualElement`.
- A `VisualElement` is not a `UnityEngine.Object`, so RTween cannot detect a destroyed element; kill the tween yourself when you discard a panel if it loops forever.
- `RTweenAnimator` targets `Component`s, so it cannot drive `VisualElement`s; use the API above (or a small wrapper component) for UI Toolkit screens.

---

## Settings Structs

Serializable structs you can declare on your own MonoBehaviours (`[SerializeField] RTweenSettings<T> popup;`) so timing and values can be retuned in the Inspector.

### RTweenSettings
Timing only.

```csharp
public struct RTweenSettings
{
    public float duration;
    public float delay;
    public float endDelay;
    public EaseType ease;
    public AnimationCurve easeCurve;   // overrides ease when set
    public int repeatCount;            // -1 = infinite
    public RepeatType repeatType;
    public UpdateType updateType;
    public bool useUnscaledTime;
    public float timeScale;            // 0 means "1", so a default-constructed struct is valid
}

// Constructors and helpers
RTweenSettings.Default(float duration = 1f)
RTweenSettings(float duration, float delay = 0f, EaseType ease = EaseType.OutQuad, ...)
settings.HasCustomEase      // easeCurve != null
settings.IsInfinite         // repeatCount == -1
settings.ResolvedTimeScale  // timeScale, with 0 treated as 1
```

**Example:**
```csharp
[SerializeField] RTweenSettings hideSettings = RTweenSettings.Default(0.25f);

public void Hide() => RTween.Scale(transform, Vector3.zero, hideSettings);
```

### RTweenSettings&lt;T&gt;
The same fields plus the values themselves.

```csharp
public struct RTweenSettings<T>
{
    public T endValue;
    public T startValue;
    public bool hasStartValue;   // when true the animation starts from startValue
    // ... same timing fields as RTweenSettings
}

// Fluent builders (they return a copy, so chain them when constructing a field)
settings.ForDirection(bool toEndValue)
settings.WithStartValue(T value)
settings.WithRepeat(int count, RepeatType type = RepeatType.Restart)
settings.WithUnscaledTime(bool enabled = true)
settings.WithUpdateType(UpdateType type)
settings.WithEase(AnimationCurve curve)
```

**Example:**
```csharp
[SerializeField] RTweenSettings<Vector3> showSettings =
    new RTweenSettings<Vector3>(Vector3.one, duration: 0.35f, ease: EaseType.OutBack);

void Start() => RTween.Scale(transform, showSettings);
```

### RShakeSettings
Shake configuration for `RTweenEffects`, tuned in the Inspector.

```csharp
public struct RShakeSettings
{
    public Vector3 strength;
    public float duration;
    public float frequency;          // shakes per second (vibrato)
    public float randomness;         // 0 = clean shake, 1 = fully random direction
    public bool enableFalloff;
    public EaseType falloffEase;
    public EaseType easeBetweenShakes;
    public bool useUnscaledTime;
}

RTweenEffects.ShakePosition(Transform target, RShakeSettings settings)
RTweenEffects.ShakeLocalPosition(Transform target, RShakeSettings settings)
RTweenEffects.ShakeCamera(Camera camera, RShakeSettings settings)
```

**Example:**
```csharp
[SerializeField] RShakeSettings hitShake = new RShakeSettings(Vector3.one * 0.4f, 0.35f, frequency: 14f, randomness: 0.9f);

void OnHit() => RTweenEffects.ShakePosition(transform, hitShake);
```

---

## Timing Control

All of these are available as chainable `TweenHandle` methods, as fields on `RTweenSettings` / `RTweenSettings<T>`, and in the `RTweenAnimator` component.

**UpdateType** - which Unity phase drives the animation
```csharp
TweenHandle SetUpdateType(UpdateType updateType)
```
- `UpdateType.Update` (default) - camera-independent gameplay, UI
- `UpdateType.LateUpdate` - targets that move in `Update` (cameras, character controllers, Cinemachine rigs)
- `UpdateType.FixedUpdate` - physics-driven targets

**SetUseUnscaledTime** - ignore `Time.timeScale`
```csharp
TweenHandle SetUseUnscaledTime(bool useUnscaledTime = true)
```
Use it for menus and UI that must keep animating while the game is paused.

**SetEndDelay** - pause between the last cycle and the callbacks (and sequence continuation)
```csharp
TweenHandle SetEndDelay(float endDelay)
```

**SetTimeScale** - speed of this tween only
```csharp
TweenHandle SetTimeScale(float timeScale)
```
A negative value reverses time: the tween animates towards its start value and finishes when it reaches it. Combine it with `SetProgress(1f)` or `SetElapsedTime(duration)` to rewind an already finished animation.

**SetRepeat** - repeat configuration
```csharp
TweenHandle SetRepeat(int count, RepeatType repeatType = RepeatType.Restart)
```

**Example:**
```csharp
// A pause-menu fade that keeps animating while the game is frozen
RTween.Alpha(pausePanel, 1f, 0.3f)
    .SetUseUnscaledTime()
    .SetUpdateType(UpdateType.Update);

// A camera punch resolved after the character controller ran
RTween.FieldOfView(camera, 40f, 0.4f)
    .SetUpdateType(UpdateType.LateUpdate)
    .SetEndDelay(0.1f)
    .SetTimeScale(2f);
```

### Manual Stepping

Stop the engine from advancing on its own and step it yourself. Every step is exact, which makes simulations, replays, scrubbing and headless tests deterministic instead of frame-rate dependent.

```csharp
RTweenConfig.ManualUpdate = true;  // the player loop no longer advances tweens

void Tick(float deltaTime)                                       // every phase, same delta
void Tick(float deltaTime, float unscaledDeltaTime)              // scaled and unscaled clocks
void Tick(UpdateType phase, float deltaTime, float unscaledDeltaTime)  // one phase only
```

Phases run in Unity's order (**FixedUpdate → Update → LateUpdate**) and each pass only touches tweens whose `UpdateType` matches, so a tween advances exactly once per `Tick` no matter how many phases it spans.

```csharp
// One simulated frame
RTween.Move(transform, Vector3.up * 5f, 1f);
RTween.Tick(1f / 60f);

// Exactly one second in 60 deterministic steps
for (int i = 0; i < 60; i++) RTween.Tick(1f / 60f);

// Unscaled UI keeps running while the game clock stands still
RTween.Alpha(panel, 0f, 0.3f).SetUseUnscaledTime();
RTween.Tick(0f, 1f / 60f);

RTweenConfig.ManualUpdate = false; // hand time back to Unity
```

Calling `Tick()` while `ManualUpdate` is `false` logs a one-time warning: the tweens would otherwise advance twice per frame.

> **Note:** each phase is advanced exactly once per `Tick`, with the delta you pass. Real Unity can run `FixedUpdate` zero or several times in a frame using `Time.fixedDeltaTime`; in manual mode that decision is yours. If your `UpdateType.FixedUpdate` tweens should track physics, drive them with a fixed delta (for example `RTween.Tick(UpdateType.FixedUpdate, Time.fixedDeltaTime, ...)`) rather than the frame delta.

---

## Control Methods

### TweenHandle Methods

**SetEase** - Sets easing function or custom curve
```csharp
TweenHandle SetEase(EaseType ease)
TweenHandle SetEase(AnimationCurve curve)
```

**SetDelay** - Sets start delay
```csharp
TweenHandle SetDelay(float delay)
```

**SetRepeat** - Sets repeat behavior
```csharp
TweenHandle SetRepeat(int count, RepeatType repeatType = RepeatType.Restart)
```
- `count`: Number of repeats (0 = no repeat, -1 = infinite)

**OnStart** - Sets start callback
```csharp
TweenHandle OnStart(Action callback)
```

**OnUpdate** - Sets update callback
```csharp
TweenHandle OnUpdate(Action callback)
```

**OnComplete** - Sets completion callback
```csharp
TweenHandle OnComplete(Action callback)
```

**OnKill** - Sets the callback for a tween that is cut short
```csharp
TweenHandle OnKill(Action callback)
```
`OnKill` and `OnComplete` are mutually exclusive - a tween that finished never reports a kill. It fires once when the tween is removed without completing: `Kill()`, `RTween.Kill(target)`, `RTween.KillAll()`, or its target being destroyed. `Kill(true)` and `Complete()` finish the tween, so they fire `OnComplete` instead.
```csharp
RTween.Scale(impact.transform, Vector3.one * 1.4f, 0.2f)
    .OnComplete(() => impact.SetActive(false))
    .OnKill(() => impact.SetActive(false));
```

**Kill** - Stops the tween
```csharp
void Kill(bool complete = false)
```

**Pause** - Pauses the tween
```csharp
void Pause()
```

**Resume** - Resumes the tween
```csharp
void Resume()
```

**Complete** - Jumps to the end value and fires the callbacks
```csharp
void Complete()
```

**Restart** - Replays a live tween from its first frame without allocating a new one
```csharp
void Restart()
```
Applies the start value immediately, re-arms `OnStart`/`OnComplete`, and resumes a paused tween. A sequence restarts from its first step. A tween that already finished has been pooled and cannot be restarted.

**Scrub** - Previews any point of the timeline without firing callbacks
```csharp
void Scrub(float elapsedTime)
```
Writes the value at `elapsedTime` and pauses the tween. `OnStart`/`OnUpdate`/`OnComplete` (and a sequence's callback steps) are muted, so a timeline cursor never triggers the animation's side effects, while custom value tweens still report the previewed value. Call `Resume()` to continue from the scrubbed position. Unlike `SetElapsedTime`, this is a preview: the tween's armed callback state is left as it was.

**Static wrappers**
```csharp
RTween.Restart(TweenHandle handle)
RTween.Scrub(TweenHandle handle, float elapsedTime)
```

**Configure** - Applies a settings struct to an existing handle
```csharp
TweenHandle Configure(RTweenSettings settings)
TweenHandle Configure<T>(RTweenSettings<T> settings)
```

**IsActive** - Checks if tween is active
```csharp
bool IsActive { get; }
bool IsAlive { get; }   // alias of IsActive
```

**Queries and Scrubbing** - Inspect or reposition a running animation
```csharp
float Duration          { get; }   // total lifetime, including delay and end delay
float ElapsedTime       { get; }   // seconds since start, including delay
float Progress          { get; }   // 0..1 over the whole tween, including delay
float InterpolationFactor { get; } // 0..1 eased factor used to interpolate the values
int   RepeatCount       { get; }   // -1 = infinite
bool  IsPaused          { get; }
float TimeScale         { get; }

TweenHandle SetProgress(float progress)       // jump to 0..1
TweenHandle SetElapsedTime(float elapsedTime) // jump by time in seconds
```

`SetProgress`/`SetElapsedTime` drive the tween normally - callbacks fire. Use `Scrub` (below) when you want a silent preview instead.

**Example:**
```csharp
TweenHandle tween = RTween.Move(transform, target, 2f);

float progress = tween.Progress;      // drive a progress bar
bool paused   = tween.IsPaused;
int repeats   = tween.RepeatCount;    // -1 when the tween loops forever

tween.SetProgress(0.75f);             // jump to 75%
tween.Complete();                     // or jump straight to the end
```

**Direct Await Support** - Await a tween completion asynchronously (Zero allocations!)
```csharp
await RTween.Move(transform, targetPosition, 1f);
```

**Coroutine Support** - Yield on a tween from a coroutine
```csharp
RTweenYieldInstruction AsYieldInstruction()

IEnumerator Reveal()
{
    yield return RTween.Alpha(panel, 1f, 0.3f).AsYieldInstruction();
    Debug.Log("Visible");
}
```

**Example:**
```csharp
TweenHandle handle = RTween.Move(transform, Vector3.up, 1f)
    .SetEase(EaseType.OutBounce)
    .SetDelay(0.5f)
    .SetRepeat(3, RepeatType.Yoyo)
    .OnComplete(() => Debug.Log("Complete!"));

// Later...
handle.Pause();
handle.Resume();
handle.Kill();
```

---

### Global Control

**Kill** - Stops a specific tween
```csharp
void Kill(TweenHandle handle, bool complete = false)
```

**Kill (Target-based)** - Stops all active tweens targeting a specific object
```csharp
void Kill(object target, bool complete = false)
```

**KillAll** - Stops all active tweens
```csharp
void KillAll()
```

**Pause** - Pauses a specific tween
```csharp
void Pause(TweenHandle handle)
```

**Resume** - Resumes a specific tween
```csharp
void Resume(TweenHandle handle)
```

**PauseAll** - Pauses all active tweens
```csharp
void PauseAll()
```

**ResumeAll** - Resumes all active tweens
```csharp
void ResumeAll()
```

**GetTweenCount** - Number of tweens currently animating a target
```csharp
int GetTweenCount(object target)
```

**Example:**
```csharp
if (RTween.GetTweenCount(transform) == 0)
    RTween.Move(transform, target, 1f);
```

---

## Diagnostics

Read-only runtime information, used by the RTween Debugger window and available for your own in-game tooling (debug overlays, automated tests, editor extensions).

### Counters and State
```csharp
int  RTween.ActiveTweenCount    // currently running
int  RTween.PausedTweenCount    // paused individually or through PauseAll
int  RTween.PooledTweenCount    // states sitting in the internal pool
int  RTween.MaxActiveTweens     // peak simultaneous count this session
long RTween.TotalCreated        // animations created since startup
long RTween.TotalCompleted      // animations that ran to completion (kills excluded)
bool RTween.IsPaused            // true between PauseAll() and ResumeAll()
```

### RTweenInfo
A snapshot of one running animation.

```csharp
public struct RTweenInfo
{
    public TweenHandle Handle;       // pass back to Pause / Resume / Kill / SetProgress
    public int Id;
    public string Type;              // "Move", "Fade", "ShakePosition", ...
    public Object Target;
    public float Duration;
    public float Elapsed;
    public float Delay;
    public float TotalDuration;
    public float Progress;           // 0..1
    public float InterpolationFactor;
    public EaseType Ease;
    public int RepeatCount;          // -1 = infinite
    public int CycleIndex;
    public RepeatType RepeatType;
    public bool IsPaused;
    public bool IsInSequence;
    public UpdateType UpdateType;
    public float TimeScale;
    public bool UseUnscaledTime;

    bool IsInfinite { get; }
    string RepeatLabel { get; }      // "∞", "×2/5" or empty
}
```

### Snapshot API
```csharp
void RTween.GetActiveTweens(List<RTweenInfo> results)
```
Fills the list with every running animation. Reuse one list to stay allocation free.

**Example:**
```csharp
readonly List<RTweenInfo> _buffer = new List<RTweenInfo>(64);

void Update()
{
    RTween.GetActiveTweens(_buffer);
    foreach (RTweenInfo info in _buffer)
        Debug.Log($"{info.Type} on {info.Target} at {info.Progress:P0}");
}
```

### RTweenConfig
Global configuration. Set these once at startup, before creating animations.

```csharp
RTweenConfig.MaxActiveTweens    = 1000;  // hard cap; extra tweens log an error instead of silently dropping frames
RTweenConfig.WarnOnZeroDuration = true;  // warn when a tween is created with a non-positive duration
RTweenConfig.ManualUpdate       = false; // true stops the engine advancing; drive it with RTween.Tick()
RTweenConfig.PreWarmPool(capacity);      // pre-allocate states, sequence builders and timelines
```

**Example:**
```csharp
void Awake()
{
    RTweenConfig.MaxActiveTweens = 2000;
    RTweenConfig.PreWarmPool(256);
}
```

---

## Enums

### EaseType
Available easing functions:

```csharp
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
```

---

### RepeatType
Repeat behavior modes:

```csharp
public enum RepeatType
{
    Restart,     // Reset to start value each repeat
    Yoyo,        // Alternate between start and end (the eased value is mirrored)
    Incremental, // Add the difference each repeat
    Rewind       // Play backwards each repeat, as if time was reversed (the ease is re-evaluated)
}
```

**Examples:**
```csharp
// Restart: 0->1, 0->1, 0->1
RTween.MoveX(transform, 5f, 1f).SetRepeat(3, RepeatType.Restart);

// Yoyo: 0->1, 1->0, 0->1
RTween.MoveX(transform, 5f, 1f).SetRepeat(3, RepeatType.Yoyo);

// Incremental: 0->1, 1->2, 2->3
RTween.MoveX(transform, 5f, 1f).SetRepeat(3, RepeatType.Incremental);

// Rewind: 0->1, 1->0 (played backwards), 0->1
RTween.MoveX(transform, 5f, 1f).SetRepeat(3, RepeatType.Rewind);

// Infinite loop
RTween.MoveX(transform, 5f, 1f).SetRepeat(-1, RepeatType.Yoyo);
```

---

### UpdateType
Which Unity update phase drives an animation:

```csharp
public enum UpdateType
{
    Update,      // default, equivalent to the old behaviour
    LateUpdate,  // after all Update() calls - cameras, character controllers, Cinemachine
    FixedUpdate  // physics rate, using Time.fixedDeltaTime
}
```

**Examples:**
```csharp
// Camera FOV after the character controller moved the camera
RTween.FieldOfView(camera, 30f, 0.4f).SetUpdateType(UpdateType.LateUpdate);

// Physics-aligned motion
RTween.Move(transform, target, 0.2f).SetUpdateType(UpdateType.FixedUpdate);
```

---

## Complete Example

```csharp
using UnityEngine;
using RG.Tweening;

public class CompleteExample : MonoBehaviour
{
    // Retunable in the Inspector without touching code
    [SerializeField] RTweenSettings<Vector3> popupSettings =
        new RTweenSettings<Vector3>(Vector3.one, duration: 0.35f, ease: EaseType.OutBack);

    [SerializeField] RShakeSettings hitShake =
        new RShakeSettings(Vector3.one * 0.4f, 0.35f, frequency: 14f, randomness: 0.9f);

    void Start()
    {
        // Basic tween with options
        RTween.Move(transform, Vector3.up * 5, 2f)
            .SetEase(EaseType.OutBack)
            .SetDelay(0.5f)
            .OnComplete(() => Debug.Log("Movement done!"));

        // From -> to, so the animation is identical every time
        RTween.Move(transform, transform.position + Vector3.down * 3f, transform.position, 1f);

        // Inspector-driven scale pop
        RTween.Scale(transform, popupSettings);

        // UI that keeps animating while the game is paused
        RTween.Alpha(GetComponent<CanvasGroup>(), 1f, 0.3f).SetUseUnscaledTime();

        // UI fade sequence
        CanvasGroup canvas = GetComponent<CanvasGroup>();
        RTween.Sequence()
            .Add(RTween.Alpha(canvas, 0f, 0.5f))
            .Wait(1f)
            .Add(RTween.Alpha(canvas, 1f, 0.5f))
            .Play();

        // Infinite rotation
        RTween.Rotation(transform, Quaternion.Euler(0, 360, 0), 3f)
            .SetRepeat(-1, RepeatType.Incremental)
            .SetEase(EaseType.Linear);

        // Camera shake on hit, plus an Inspector-tuned impact shake
        RTweenEffects.QuickCameraShake(Camera.main, 0.5f);
        RTweenEffects.ShakePosition(transform, hitShake);
    }
}
```