using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RG.Tweening.Demos
{
    public class Demo3DController : MonoBehaviour
    {
        static readonly Color[] Palette =
        {
            new Color32(79, 140, 255, 255),
            new Color32(124, 92, 255, 255),
            new Color32(239, 71, 111, 255),
            new Color32(6, 214, 160, 255)
        };

        static readonly EaseType[] EaseCycle =
        {
            EaseType.Linear,
            EaseType.OutQuad,
            EaseType.OutBack,
            EaseType.OutBounce,
            EaseType.OutElastic
        };

        [Header("Buttons")]
        [SerializeField] Button moveButton;
        [SerializeField] Button spinButton;
        [SerializeField] Button pulseButton;
        [SerializeField] Button jumpButton;
        [SerializeField] Button colorButton;
        [SerializeField] Button metalButton;
        [SerializeField] Button shakeButton;
        [SerializeField] Button punchButton;
        [SerializeField] Button fovButton;
        [SerializeField] Button lightButton;
        [SerializeField] Button sequenceButton;
        [SerializeField] Button easingButton;
        [SerializeField] Button loopButton;
        [SerializeField] Button animatorButton;
        [SerializeField] Button pauseButton;
        [SerializeField] Button resumeButton;
        [SerializeField] Button killButton;

        [Header("Scene Objects")]
        [SerializeField] Transform cube;
        [SerializeField] Transform sphere;
        [SerializeField] Transform capsule;
        [SerializeField] Transform[] easeCubes;
        [SerializeField] Renderer cubeRenderer;
        [SerializeField] Camera demoCamera;
        [SerializeField] Light pointLight;
        [SerializeField] RTweenAnimator capsuleAnimator;

        [Header("Feedback")]
        [SerializeField] TextMeshProUGUI statusLabel;

        Vector3 cubeHome;
        Vector3 cubeEuler;
        Vector3 cubeScale;
        Vector3 sphereHome;
        Vector3 sphereScale;
        Vector3 capsuleHome;
        Vector3 capsuleLocalEuler;
        Vector3[] easeHomes;
        float fovHome;
        float lightHome;
                int colorIndex;
        int easeIndex;
        bool loopActive;
        bool animPlaying;

        Material cubeMaterial;
        MaterialPropertyBlock propertyBlock;

        TweenHandle moveHandle;
        TweenHandle spinHandle;
        TweenHandle pulseHandle;
        TweenHandle punchHandle;
        TweenHandle jumpHandle;
        TweenHandle colorHandle;
        TweenHandle metalHandle;
        TweenHandle fovHandle;
        TweenHandle lightHandle;
        TweenHandle seqHandle;
        TweenHandle loopHandle;

        void Awake()
        {
            if (cube == null)
            {
                Debug.LogError("cube not assigned", this);
            }
            else
            {
                cubeHome = cube.position;
                cubeEuler = cube.eulerAngles;
                cubeScale = cube.localScale;
            }

            if (sphere == null)
            {
                Debug.LogError("sphere not assigned", this);
            }
            else
            {
                sphereHome = sphere.position;
                sphereScale = sphere.localScale;
            }

            if (capsule == null)
            {
                Debug.LogError("capsule not assigned", this);
            }
            else
            {
                capsuleHome = capsule.position;
                capsuleLocalEuler = capsule.localEulerAngles;
            }

            if (cubeRenderer == null)
            {
                Debug.LogError("cubeRenderer not assigned", this);
            }
            else
            {
                cubeMaterial = cubeRenderer.material;
                propertyBlock = new MaterialPropertyBlock();
            }

            if (demoCamera == null)
            {
                Debug.LogError("demoCamera not assigned", this);
            }
            else
            {
                fovHome = demoCamera.fieldOfView;
            }

            if (pointLight == null)
            {
                Debug.LogError("pointLight not assigned", this);
            }
            else
            {
                lightHome = pointLight.intensity;
            }

            if (statusLabel == null) Debug.LogError("statusLabel not assigned", this);
            if (capsuleAnimator == null) Debug.LogError("capsuleAnimator not assigned", this);

            if (easeCubes == null || easeCubes.Length == 0)
            {
                Debug.LogError("easeCubes not assigned", this);
            }
            else
            {
                easeHomes = new Vector3[easeCubes.Length];
                for (int i = 0; i < easeCubes.Length; i++)
                {
                    easeHomes[i] = easeCubes[i] != null ? easeCubes[i].position : Vector3.zero;
                }
            }
        }

        void Start()
        {
            Wire(moveButton, OnMove);
            Wire(spinButton, OnSpin);
            Wire(pulseButton, OnPulse);
            Wire(jumpButton, OnJump);
            Wire(colorButton, OnColor);
            Wire(metalButton, OnMetal);
            Wire(shakeButton, OnShake);
            Wire(punchButton, OnPunch);
            Wire(fovButton, OnFov);
            Wire(lightButton, OnLight);
            Wire(sequenceButton, OnSequence);
            Wire(easingButton, OnEasing);
            Wire(loopButton, OnLoop);
            Wire(animatorButton, OnAnimator);
            Wire(pauseButton, OnPause);
            Wire(resumeButton, OnResume);
            Wire(killButton, OnKillAll);
        }

        void Wire(Button button, UnityAction handler)
        {
            if (button != null)
            {
                button.onClick.AddListener(handler);
            }
            else
            {
                Debug.LogError("Button not assigned on " + name, this);
            }
        }

        void SetStatus(string message)
        {
            if (statusLabel != null)
            {
                statusLabel.text = message;
            }
            else
            {
                Debug.LogError("statusLabel not assigned", this);
            }
        }

        void StopSequence()
        {
            if (seqHandle.IsActive) seqHandle.Kill();
        }

        void OnMove()
        {
            if (cube == null) return;
            StopSequence();
            if (moveHandle.IsActive) moveHandle.Kill();
            cube.position = cubeHome;
            moveHandle = RTween.Move(cube, cubeHome, cubeHome + new Vector3(0f, 1.6f, 0f), 0.55f)
                .SetEase(EaseType.OutBack)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.Move - OutBack yoyo");
        }

        void OnSpin()
        {
            if (cube == null) return;
            StopSequence();
            if (spinHandle.IsActive) spinHandle.Kill();
            if (loopActive)
            {
                if (loopHandle.IsActive) loopHandle.Kill();
                loopActive = false;
            }

            Vector3 current = cube.eulerAngles;
            spinHandle = RTween.EulerRotation(cube, current, current + new Vector3(0f, 360f, 0f), 1f)
                .SetEase(EaseType.InOutQuad);
            SetStatus("RTween.EulerRotation - 360 spin");
        }

        void OnPulse()
        {
            if (sphere == null) return;
            StopSequence();
            if (pulseHandle.IsActive) pulseHandle.Kill();
            if (punchHandle.IsActive) punchHandle.Kill();
            sphere.localScale = sphereScale;
            pulseHandle = RTween.Scale(sphere, sphereScale, sphereScale * 1.45f, 0.35f)
                .SetEase(EaseType.OutQuad)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.Scale - pulse");
        }

        void OnJump()
        {
            if (cube == null) return;
            StopSequence();
            if (jumpHandle.IsActive) jumpHandle.Kill();
            if (moveHandle.IsActive) moveHandle.Kill();
            cube.position = cubeHome;
            jumpHandle = RTween.Jump(cube, cubeHome, cubeHome, 2.2f, 2, 1f)
                .SetEase(EaseType.Linear);
            SetStatus("RTween.Jump - 2 hops");
        }

        void OnColor()
        {
            if (cubeMaterial == null) return;
            StopSequence();
            if (colorHandle.IsActive) colorHandle.Kill();
            int next = (colorIndex + 1) % Palette.Length;
            colorHandle = RTween.Color(cubeMaterial, cubeMaterial.color, Palette[next], 0.5f)
                .SetEase(EaseType.InOutQuad);
            colorIndex = next;
            SetStatus("RTween.Color - Material");
        }

        void OnMetal()
        {
            if (cubeRenderer == null || propertyBlock == null) return;
            StopSequence();
            if (metalHandle.IsActive) metalHandle.Kill();
            metalHandle = RTween.MaterialPropertyFloat(cubeRenderer, "_Metallic", 0f, 1f, 1f)
                .SetEase(EaseType.InOutQuad)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("MaterialPropertyFloat - _Metallic");
        }

        void OnShake()
        {
            if (sphere == null) return;
            StopSequence();
            RTweenEffects.ShakePosition(sphere, 0.45f, 0.55f, 12, 90f, true);
            SetStatus("RTweenEffects.ShakePosition");
        }

        void OnPunch()
        {
            if (sphere == null) return;
            StopSequence();
            if (punchHandle.IsActive) punchHandle.Kill();
            if (pulseHandle.IsActive) pulseHandle.Kill();
            sphere.localScale = sphereScale;
            punchHandle = RTweenEffects.PunchScale(sphere, new Vector3(0.55f, 0.55f, 0.55f), 0.5f, 6, 1f);
            SetStatus("RTweenEffects.PunchScale");
        }

        void OnFov()
        {
            if (demoCamera == null) return;
            StopSequence();
            if (fovHandle.IsActive) fovHandle.Kill();
            fovHandle = RTween.FieldOfView(demoCamera, fovHome, fovHome - 26f, 0.7f)
                .SetEase(EaseType.InOutCubic)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.FieldOfView - zoom");
        }

        void OnLight()
        {
            if (pointLight == null) return;
            StopSequence();
            if (lightHandle.IsActive) lightHandle.Kill();
            lightHandle = RTween.Intensity(pointLight, lightHome, lightHome + 7f, 0.5f)
                .SetEase(EaseType.InOutQuad)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.Intensity - light pulse");
        }

        void OnSequence()
        {
            if (cube == null || sphere == null || capsule == null) return;
            if (seqHandle.IsActive) seqHandle.Kill();

            Vector3 cubeCurrent = cube.eulerAngles;
            Vector3 bigScale = sphereScale * 1.5f;

            seqHandle = RTween.Sequence()
                .Call(SetSequenceStart)
                .Add(RTween.Jump(capsule, capsuleHome, capsuleHome, 1.8f, 1, 0.6f).SetEase(EaseType.Linear))
                .Wait(0.08f)
                .Add(RTween.Scale(sphere, sphereScale, bigScale, 0.3f).SetEase(EaseType.OutBack))
                .With(RTween.EulerRotation(cube, cubeCurrent, cubeCurrent + new Vector3(0f, 180f, 0f), 0.6f))
                .Wait(0.12f)
                .Add(RTween.Scale(sphere, bigScale, sphereScale, 0.3f).SetEase(EaseType.OutQuad))
                .Call(SetSequenceDone)
                .Play();
        }

        void SetSequenceStart()
        {
            SetStatus("Sequence: jump > pop + spin > settle");
        }

        void SetSequenceDone()
        {
            SetStatus("Sequence complete");
        }

        void OnEasing()
        {
            if (easeCubes == null || easeHomes == null) return;
            StopSequence();
            EaseType ease = EaseCycle[easeIndex];
            for (int i = 0; i < easeCubes.Length; i++)
            {
                if (easeCubes[i] == null) continue;
                EaseType cellEase = i < EaseCycle.Length ? EaseCycle[i] : EaseType.Linear;
                RTween.MoveY(easeCubes[i], easeHomes[i].y, easeHomes[i].y + 2.2f, 0.85f)
                    .SetEase(cellEase)
                    .SetRepeat(1, RepeatType.Yoyo)
                    .SetDelay(i * 0.05f);
            }
            SetStatus("Ease comparison: Linear/OutQuad/OutBack/OutBounce/OutElastic");
            easeIndex = (easeIndex + 1) % EaseCycle.Length;
        }

        void OnLoop()
        {
            if (cube == null) return;
            StopSequence();
            if (loopActive)
            {
                if (loopHandle.IsActive) loopHandle.Kill();
                cube.eulerAngles = cubeEuler;
                loopActive = false;
                SetStatus("Loop stopped");
                return;
            }

            if (spinHandle.IsActive) spinHandle.Kill();
            Vector3 current = cube.eulerAngles;
            loopHandle = RTween.EulerRotation(cube, current, current + new Vector3(0f, 360f, 0f), 1.4f)
                .SetEase(EaseType.Linear)
                .SetRepeat(-1, RepeatType.Restart);
            loopActive = true;
            SetStatus("Infinite loop: SetRepeat(-1, Restart)");
        }

        void OnAnimator()
        {
            if (capsuleAnimator == null) return;
            if (animPlaying)
            {
                capsuleAnimator.Stop();
                animPlaying = false;
                SetStatus("RTweenAnimator.Stop()");
            }
            else
            {
                capsuleAnimator.Stop();
                capsuleAnimator.Play();
                animPlaying = true;
                SetStatus("RTweenAnimator.Play() - no code");
            }
        }

        void OnPause()
        {
            RTween.PauseAll();
            SetStatus("RTween.PauseAll()");
        }

        void OnResume()
        {
            RTween.ResumeAll();
            SetStatus("RTween.ResumeAll()");
        }

        void OnKillAll()
        {
            RTween.KillAll();
            if (capsuleAnimator != null) capsuleAnimator.Stop();
            animPlaying = false;
            loopActive = false;
                        colorIndex = 0;
            easeIndex = 0;
            ResetScene();
            SetStatus("RTween.KillAll() - scene reset");
        }

        void ResetScene()
        {
            if (cube != null)
            {
                cube.position = cubeHome;
                cube.eulerAngles = cubeEuler;
                cube.localScale = cubeScale;
            }

            if (sphere != null)
            {
                sphere.position = sphereHome;
                sphere.localScale = sphereScale;
            }

            if (capsule != null)
            {
                capsule.position = capsuleHome;
                capsule.localEulerAngles = capsuleLocalEuler;
            }

            if (demoCamera != null) demoCamera.fieldOfView = fovHome;
            if (pointLight != null) pointLight.intensity = lightHome;
            if (cubeMaterial != null) cubeMaterial.color = Palette[0];

            if (cubeRenderer != null && propertyBlock != null)
            {
                propertyBlock.Clear();
                cubeRenderer.SetPropertyBlock(propertyBlock);
            }

            if (easeCubes == null || easeHomes == null) return;
            for (int i = 0; i < easeCubes.Length; i++)
            {
                if (easeCubes[i] != null) easeCubes[i].position = easeHomes[i];
            }
        }
    }
}
