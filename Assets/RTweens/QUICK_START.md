# RTween Quick Start Guide

Get started with RTween in just a few minutes! This guide covers the essentials to start animating in Unity.

## Installation

### Method 1: Unity Package Manager (Recommended)
1. Open **Window > Package Manager**
2. Click **+ > Add package from git URL**
3. Enter your repository URL
4. Click **Add**

### Method 2: Unity Package
1. Import the `.unitypackage` file
2. All scripts and demos will be imported automatically

## Your First Tween (30 seconds)

Create a new C# script and add this code:

```csharp
using UnityEngine;
using RG.Tweening;

public class MyFirstTween : MonoBehaviour
{
    void Start()
    {
        // Move the object up by 5 units over 1 second
        RTween.Move(transform, transform.position + Vector3.up * 5, 1f);
    }
}
```

Attach this script to any GameObject and press Play. That's it!

## Common Use Cases

### 1. Simple Movement
```csharp
// Move to a specific position
RTween.Move(transform, new Vector3(5, 0, 0), 1f);

// Move on a single axis
RTween.MoveY(transform, 10f, 2f);
```

### 2. UI Fade In/Out
```csharp
CanvasGroup panel = GetComponent<CanvasGroup>();

// Fade out
RTween.Alpha(panel, 0f, 0.5f);

// Fade in
RTween.Alpha(panel, 1f, 0.5f);
```

### 3. Scale Animation
```csharp
// Grow
RTween.Scale(transform, Vector3.one * 2, 0.5f);

// Shrink
RTween.Scale(transform, Vector3.one * 0.5f, 0.5f);
```

### 4. Rotation
```csharp
// Rotate 180 degrees
RTween.Rotation(transform, Quaternion.Euler(0, 180, 0), 1f);
```

### 5. UI Movement
```csharp
RectTransform button = GetComponent<RectTransform>();

// Slide from left
RTween.UIMoveX(button, 0f, 0.5f);
```

## From → To Values

By default a tween starts from the object's current value. Pass an explicit start value when you need a deterministic animation (UI sliding in from off-screen, a replayed effect, a value that another system also touches):

```csharp
// Signature: RTween.Move(target, startValue, endValue, duration)
RTween.Move(transform, new Vector3(-5f, 0f, 0f), Vector3.zero, 1f);

RTween.Alpha(panel, 0f, 1f, 0.4f);   // always fade up from 0, whatever the current alpha is
RTween.Scale(icon, Vector3.one * 0.5f, Vector3.one * 1.2f, 0.2f);
```

The same works for every animation type: `Move`, `Rotation`, `Scale`, `Color`, `Alpha`, `UIMove`, `FieldOfView`, and the rest.

## Timing Control

```csharp
// Keep animating while Time.timeScale is 0 (pause menu, cutscene without input)
RTween.Alpha(pausePanel, 1f, 0.3f).SetUseUnscaledTime();

// Animate a camera in LateUpdate, after the character controller has moved it
RTween.FieldOfView(camera, 25f, 0.4f).SetUpdateType(UpdateType.LateUpdate);

// Physics-driven movement
RTween.Move(transform, target, 0.3f).SetUpdateType(UpdateType.FixedUpdate);

// Wait before firing the callbacks, then play the whole thing faster
RTween.Scale(transform, Vector3.one * 2f, 1f)
    .SetEndDelay(0.25f)   // pause after the last cycle, before OnComplete
    .SetTimeScale(2f)     // 2x speed; a negative value rewinds the animation
    .OnComplete(() => Debug.Log("Settled"));
```

> **Tip:** the `lateUpdate`/`fixedUpdate` phases are configured per tween, so a camera can follow the player in `LateUpdate` while everything else runs in `Update`.

## Adding Polish with Easing

Easing makes animations feel natural and professional:

```csharp
RTween.Move(transform, Vector3.up * 5, 1f)
    .SetEase(EaseType.OutBounce); // Bouncy ending
```

**Popular Easing Types:**
- `OutQuad` - Smooth deceleration (default feel)
- `InOutQuad` - Smooth start and end
- `OutBack` - Overshoots then settles (springy)
- `OutBounce` - Bounces at the end
- `OutElastic` - Elastic/rubber band effect
- `Linear` - Constant speed (mechanical)

## Using Callbacks

Execute code when animations complete:

```csharp
RTween.Move(transform, Vector3.up * 5, 1f)
    .OnComplete(() => 
    {
        Debug.Log("Movement finished!");
        // Do something else...
    });
```

**Available Callbacks:**
- `OnStart()` - Called when tween begins
- `OnUpdate()` - Called every frame during tween
- `OnComplete()` - Called when tween finishes

## Chaining with Sequences

Create complex animations by chaining tweens:

```csharp
RTween.Sequence()
    .Add(RTween.Move(transform, Vector3.up * 2, 0.5f))
    .Wait(0.3f)
    .Add(RTween.Scale(transform, Vector3.one * 1.5f, 0.3f))
    .Add(RTween.Rotation(transform, Quaternion.Euler(0, 180, 0), 0.5f))
    .Play();
```

## Inspector Tweakable Animations

Instead of hard-coding numbers, expose the timing (and the values) to the Inspector with the settings structs:

```csharp
using UnityEngine;
using RG.Tweening;

public class Popup : MonoBehaviour
{
    [SerializeField] RTweenSettings<Vector3> showSettings =
        new RTweenSettings<Vector3>(Vector3.one, duration: 0.35f, ease: EaseType.OutBack);

    [SerializeField] RTweenSettings hideSettings = RTweenSettings.Default(0.2f);

    void Start() => RTween.Scale(transform, showSettings);

    public void Hide() => RTween.Scale(transform, Vector3.zero, hideSettings)
        .OnComplete(() => gameObject.SetActive(false));
}
```

- `RTweenSettings` holds timing only: `duration`, `delay`, `endDelay`, `ease`, `easeCurve`, `repeatCount`, `repeatType`, `updateType`, `useUnscaledTime`, `timeScale`.
- `RTweenSettings<T>` adds `endValue` and an optional `startValue` (`hasStartValue`), for example for `Vector3`, `Vector2`, `float`, `Color` or `Quaternion` animations.
- Helper builders: `.WithStartValue(...)`, `.WithRepeat(3, RepeatType.Yoyo)`, `.WithUnscaledTime()`, `.WithUpdateType(UpdateType.LateUpdate)`, `.WithEase(curve)`, `.ForDirection(true)`.

Every animation has three call styles, so you can mix them freely:

```csharp
RTween.Move(transform, target, 1f);                    // current -> target, fixed duration
RTween.Move(transform, from, target, 1f);              // explicit start value
RTween.Move(transform, target, someSettings);          // code-driven timing
RTween.Move(transform, someTweenSettings);             // fully Inspector-driven
```

## Visual Animator Component (No Code!)

For non-programmers or quick prototyping:

1. Select any GameObject
2. **Add Component > RTween Animator**
3. Click **"+ Add Animation"**
4. Choose animation type (Move, Scale, Color, etc.)
5. Set target values and duration
6. Choose when to play (OnEnable, OnStart, etc.)
7. Press Play!

## UI Toolkit (UI Builder) Animations

For runtime UI Toolkit screens, animate any `VisualElement` with the `UI...` family. These write to the element's inline style, so they cooperate with your USS classes:

```csharp
using UnityEngine.UIElements;

var root = uiDocument.rootVisualElement;

RTween.UIOpacity(root, 0f, 1f, 0.25f);                       // fade in
RTween.UIScale(card, 0.85f, 1f, 0.25f).SetEase(EaseType.OutBack);
RTween.UITranslate(panel, new Vector2(-40f, 0f), Vector2.zero, 0.3f); // slide, layout untouched
RTween.UIPosition(panel, new Vector2(-40f, 0f), Vector2.zero, 0.3f);  // slide, layout based
RTween.UISize(progressBar, new Vector2(240f, 6f), 0.4f);
RTween.UIColor(label, Color.red, 0.2f);
RTween.UIBackgroundColor(card, new Color(0.2f, 0.2f, 0.2f), 0.2f);

// Spinner that always ends up straight
RTween.UIRotation(spinner, 0f, extraTurns: 2, 0.8f).SetEase(EaseType.OutCubic);

// Impact feedback
RTweenEffects.QuickUIShake(errorLabel, 12f);
```

From/To values, easing, repeats, unscaled time and `RTweenSettings` all work exactly like the rest of RTween:

```csharp
RTween.UIOpacity(root, 0f, 1f, 0.25f).SetUseUnscaledTime();  // keeps animating while paused
```

> **Note:** `VisualElement` is not a `UnityEngine.Object`, so the animator component cannot target one and RTween cannot auto-detect a discarded element. Kill looping tweens yourself when you throw a screen away (`RTween.Kill(element)`).

## Common Patterns

### Button Press Effect
```csharp
public void OnButtonClick()
{
    RTween.Scale(transform, Vector3.one * 0.9f, 0.1f)
        .SetEase(EaseType.InOutQuad)
        .OnComplete(() => 
        {
            RTween.Scale(transform, Vector3.one, 0.1f);
        });
}
```

### Fade Out and Disable
```csharp
CanvasGroup panel = GetComponent<CanvasGroup>();

RTween.Alpha(panel, 0f, 0.5f)
    .OnComplete(() => gameObject.SetActive(false));
```

### Looping Animation
```csharp
// Infinite bounce
RTween.MoveY(transform, startY + 1f, 1f)
    .SetRepeat(-1, RepeatType.Yoyo)
    .SetEase(EaseType.InOutQuad);
```

### Camera Shake
```csharp
using RG.Tweening;

// Quick camera shake on impact
RTweenEffects.QuickCameraShake(Camera.main);

// Custom shake
RTweenEffects.ShakeCamera(Camera.main, strength: 0.5f, duration: 0.3f);
```

## Controlling Tweens

Save references to control tweens later:

```csharp
TweenHandle moveHandle;

void Start()
{
    moveHandle = RTween.Move(transform, Vector3.up * 5, 1f);
}

void Update()
{
    if (Input.GetKeyDown(KeyCode.Space))
    {
        moveHandle.Pause();
    }
    
    if (Input.GetKeyDown(KeyCode.R))
    {
        moveHandle.Resume();
    }
    
    if (Input.GetKeyDown(KeyCode.K))
    {
        moveHandle.Kill(); // Stop immediately
    }
}
```

## Inspecting a Running Tween

Handles are also readable, so you can drive UI (progress bars, skip buttons) from an animation:

```csharp
TweenHandle tween = RTween.Move(transform, target, 2f);

float progress = tween.Progress;                 // 0..1, includes delay
float elapsed  = tween.ElapsedTime;              // seconds since start
int   repeats  = tween.RepeatCount;              // -1 = infinite
bool  paused   = tween.IsPaused;

// Later
tween.SetProgress(0.75f);   // scrub to 75%
tween.SetElapsedTime(1f);   // scrub by time
tween.Complete();           // jump to the end and fire the callbacks
tween.SetTimeScale(-1f);    // start rewinding
tween.Pause();              // stop advancing, keep the current value
```

### Awaiting and Yielding

```csharp
// async: zero allocation
await RTween.Alpha(panel, 1f, 0.3f);

// coroutine
yield return RTween.Move(transform, target, 1f).AsYieldInstruction();
```

## Best Practices

### ✅ DO:
```csharp
// Store handles for tweens you need to control
TweenHandle myTween = RTween.Move(transform, target, 1f);

// Kill tweens when objects are destroyed
void OnDestroy()
{
    if (myTween.IsActive)
        myTween.Kill();
}

// Use appropriate easing for the effect
RTween.Move(transform, target, 1f)
    .SetEase(EaseType.OutQuad); // Smooth deceleration
```

### ❌ DON'T:
```csharp
// Don't create tweens in Update() without control
void Update()
{
    // BAD: Creates new tween every frame!
    RTween.Move(transform, target, 1f);
}

// Don't forget to kill infinite loops
void OnDisable()
{
    // BAD: Infinite tween keeps running
    // GOOD: Kill it first
    if (loopTween.IsActive)
        loopTween.Kill();
}
```

## Common Issues & Solutions

### Tween Not Working?
1. Check GameObject is active
2. Verify component exists (e.g., CanvasGroup for alpha)
3. Check console for errors
4. Open **Window > RTween > Debugger** to see active tweens

### Performance Issues?
1. Open **RTween Debugger** (Window > RTween > Debugger)
2. Check active tween count (should be < 50)
3. Kill unnecessary infinite loops
4. Use sequences instead of many individual tweens

### Animation Frozen While Paused?

While `Time.timeScale` is `0` (pause menu, dialog) scaled animations do not advance. Mark the ones that must keep playing:

```csharp
RTween.Alpha(menu, 1f, 0.3f).SetUseUnscaledTime();
```

If a whole screen must keep animating, call `RTween.PauseAll()` / `RTween.ResumeAll()` instead and check the state with `RTween.IsPaused`.

### Object Snapping Back?
```csharp
// If another script is also modifying position:
// Make sure only one system controls the value at a time
// OR use OnUpdate to override:
RTween.Move(transform, target, 1f)
    .OnUpdate(() => 
    {
        // Ensure tween has control
        otherScript.enabled = false;
    });
```

## Next Steps

Now that you know the basics:

1. **Explore Examples**: Check the Demo scenes included with RTween
2. **Read API Docs**: See `API_REFERENCE.md` for complete method list
3. **Try Effects**: Experiment with shake and punch effects
4. **Build Sequences**: Create complex animation choreography
5. **Join Community**: Get help and share creations

## Essential Cheat Sheet

```csharp
using RG.Tweening;

// Movement
RTween.Move(transform, position, duration);
RTween.LocalMove(transform, localPosition, duration);

// Rotation
RTween.Rotation(transform, Quaternion.Euler(x, y, z), duration);

// Scale
RTween.Scale(transform, scale, duration);

// UI
RTween.UIMove(rectTransform, anchoredPos, duration);
RTween.Alpha(canvasGroup, alpha, duration);

// Visual
RTween.Color(image, color, duration);
RTween.Alpha(image, alpha, duration);

// UI Toolkit (VisualElement)
RTween.UIOpacity(element, end, duration);
RTween.UIScale(element, from, to, duration);
RTween.UIRotation(element, degrees, duration);
RTween.UITranslate(element, from, to, duration);
RTween.UISize(element, from, to, duration);
RTween.UIPosition(element, from, to, duration);
RTween.UIColor(element, color, duration);
RTween.UIBackgroundColor(element, color, duration);
RTweenEffects.QuickUIShake(element);

// From -> To
RTween.Move(transform, from, to, duration);
RTween.Alpha(panel, 0f, 1f, 0.3f);

// Modifiers (all chainable)
.SetEase(EaseType.OutQuad)
.SetDelay(0.5f)
.SetEndDelay(0.2f)
.SetRepeat(3, RepeatType.Yoyo)
.SetUpdateType(UpdateType.LateUpdate)
.SetUseUnscaledTime()
.SetTimeScale(2f)
.OnStart(() => { })
.OnUpdate(() => { })
.OnComplete(() => { })

// Control
handle.Pause();
handle.Resume();
handle.Kill();
handle.Complete();
handle.SetProgress(0.5f);
RTween.KillAll();
RTween.PauseAll();
bool paused = RTween.IsPaused;

// Sequences
RTween.Sequence()
    .Add(tween1)
    .Wait(delay)
    .Add(tween2)
    .With(tween3)      // Simultaneous
    .At(1.5f, tween4)  // Absolute time
    .Call(callback)
    .CallAt(1.2f, callback)
    .Play();

// Effects
RTweenEffects.QuickCameraShake(camera);
RTweenEffects.QuickPunchScale(transform);
RTweenEffects.ShakePosition(transform, strength, duration);
```

## Support

Need help?
- 📧 Email: zeemdev1@gmail.com
- 💬 Discord: [Join our community](https://discord.gg/RTween)
- 📚 Docs: Full documentation in `README.md` and `API_REFERENCE.md`
- 🐛 Issues: Report bugs via email or Discord

---

**Ready to create amazing animations? Start tweening!** 🎬✨