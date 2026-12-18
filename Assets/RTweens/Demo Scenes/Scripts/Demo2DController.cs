using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RG.Tweening.Demos
{
    public class Demo2DController : MonoBehaviour
    {
        const string TypeSample = "RTween typewriter demo - reveals text character by character with TMP MaxVisibleCharacters.";

        static readonly Color[] Palette =
        {
                        new Color32(27, 34, 48, 255),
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
            EaseType.OutElastic,
            EaseType.InOutCubic
        };

        static readonly Vector2 DotTravel = new Vector2(60f, 0f);

        [Header("Buttons")]
        [SerializeField] Button fadeButton;
        [SerializeField] Button moveButton;
        [SerializeField] Button resizeButton;
        [SerializeField] Button colorButton;
        [SerializeField] Button typewriterButton;
        [SerializeField] Button shakeButton;
        [SerializeField] Button punchButton;
        [SerializeField] Button sequenceButton;
        [SerializeField] Button easingButton;
        [SerializeField] Button loopButton;
        [SerializeField] Button progressButton;
        [SerializeField] Button delayedButton;
        [SerializeField] Button sliderButton;
        [SerializeField] Button incrementalButton;
        [SerializeField] Button pauseButton;
        [SerializeField] Button resumeButton;
        [SerializeField] Button killButton;

        [Header("Card")]
        [SerializeField] RectTransform card;
        [SerializeField] Image cardImage;
        [SerializeField] CanvasGroup cardGroup;

        [Header("Stage")]
        [SerializeField] TextMeshProUGUI typewriterLabel;
        [SerializeField] Image progressBar;
        [SerializeField] Slider progressSlider;
        [SerializeField] RectTransform[] easeDots;
        [SerializeField] RTweenAnimator badgeAnimator;

        [Header("Feedback")]
        [SerializeField] TextMeshProUGUI statusLabel;

        Vector2 cardHome;
        Vector2 cardSize;
        Vector2[] easeDotHomes;
        int colorIndex;
        int easeIndex;
        bool loopActive;
        bool incrementalActive;

        TweenHandle fadeHandle;
        TweenHandle moveHandle;
        TweenHandle sizeHandle;
        TweenHandle colorHandle;
        TweenHandle typeHandle;
        TweenHandle loopHandle;
        TweenHandle progressHandle;
        TweenHandle sliderHandle;
        TweenHandle seqHandle;
        TweenHandle incrementalHandle;
        TweenHandle delayHandle;

        void Awake()
        {
            if (card == null)
            {
                Debug.LogError("card not assigned", this);
            }
            else
            {
                cardHome = card.anchoredPosition;
                cardSize = card.sizeDelta;
            }

            if (cardImage == null)
            {
                Debug.LogError("cardImage not assigned", this);
            }
            else
            {
                cardImage.color = Palette[0];
            }

            if (cardGroup == null) Debug.LogError("cardGroup not assigned", this);
            if (statusLabel == null) Debug.LogError("statusLabel not assigned", this);
            if (progressBar == null) Debug.LogError("progressBar not assigned", this);
            if (progressSlider == null) Debug.LogError("progressSlider not assigned", this);
            if (badgeAnimator == null) Debug.LogError("badgeAnimator not assigned", this);

            if (typewriterLabel == null)
            {
                Debug.LogError("typewriterLabel not assigned", this);
            }
            else
            {
                typewriterLabel.text = TypeSample;
            }

            if (easeDots == null || easeDots.Length == 0)
            {
                Debug.LogError("easeDots not assigned", this);
            }
            else
            {
                easeDotHomes = new Vector2[easeDots.Length];
                for (int i = 0; i < easeDots.Length; i++)
                {
                    easeDotHomes[i] = easeDots[i] != null ? easeDots[i].anchoredPosition : Vector2.zero;
                }
            }
        }

        void Start()
        {
            Wire(fadeButton, OnFade);
            Wire(moveButton, OnMove);
            Wire(resizeButton, OnResize);
            Wire(colorButton, OnColor);
            Wire(typewriterButton, OnTypewriter);
            Wire(shakeButton, OnShake);
            Wire(punchButton, OnPunch);
            Wire(sequenceButton, OnSequence);
            Wire(easingButton, OnEasing);
            Wire(loopButton, OnLoop);
            Wire(progressButton, OnProgress);
            Wire(delayedButton, OnDelayed);
            Wire(sliderButton, OnSlider);
            Wire(incrementalButton, OnIncremental);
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

        void OnFade()
        {
            if (cardGroup == null) return;
            if (fadeHandle.IsActive) fadeHandle.Kill();
            cardGroup.alpha = 1f;
            fadeHandle = RTween.Alpha(cardGroup, 1f, 0.1f, 0.45f)
                .SetEase(EaseType.InOutQuad)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.Alpha - CanvasGroup fade");
        }

        void OnMove()
        {
            if (card == null) return;
            StopSequence();
            if (moveHandle.IsActive) moveHandle.Kill();
            if (incrementalHandle.IsActive) incrementalHandle.Kill();
            incrementalActive = false;
            card.anchoredPosition = cardHome;
            moveHandle = RTween.UIMove(card, cardHome, cardHome + new Vector2(260f, 0f), 0.6f)
                .SetEase(EaseType.OutBack)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.UIMove - OutBack yoyo");
        }

        void OnResize()
        {
            if (card == null) return;
            StopSequence();
            if (sizeHandle.IsActive) sizeHandle.Kill();
            card.sizeDelta = cardSize;
            sizeHandle = RTween.SizeDelta(card, cardSize, cardSize + new Vector2(80f, -40f), 0.5f)
                .SetEase(EaseType.OutBack)
                .SetRepeat(1, RepeatType.Yoyo);
            SetStatus("RTween.SizeDelta - pulse");
        }

        void OnColor()
        {
            if (cardImage == null) return;
            StopSequence();
            if (colorHandle.IsActive) colorHandle.Kill();
            int next = (colorIndex + 1) % Palette.Length;
            colorHandle = RTween.Color(cardImage, Palette[colorIndex], Palette[next], 0.5f)
                .SetEase(EaseType.InOutQuad);
            colorIndex = next;
            SetStatus("RTween.Color - Image");
        }

        void OnTypewriter()
        {
            if (typewriterLabel == null) return;
            if (typeHandle.IsActive) typeHandle.Kill();
            int length = typewriterLabel.text.Length;
            typewriterLabel.maxVisibleCharacters = 0;
            typeHandle = RTween.MaxVisibleCharacters(typewriterLabel, 0, length, 1.8f);
            SetStatus("RTween.MaxVisibleCharacters - typewriter");
        }

        void OnShake()
        {
            if (card == null) return;
            StopSequence();
            RTweenEffects.ShakeUIPosition(card, 34f, 0.6f, 14, 90f, true);
            SetStatus("RTweenEffects.ShakeUIPosition");
        }

        void OnPunch()
        {
            if (card == null) return;
            StopSequence();
            RTweenEffects.PunchUIPosition(card, new Vector2(42f, 22f), 0.5f, 8, 1f);
            SetStatus("RTweenEffects.PunchUIPosition");
        }

        void OnSequence()
        {
            if (card == null || cardImage == null) return;
            if (seqHandle.IsActive) seqHandle.Kill();
                        if (incrementalHandle.IsActive) incrementalHandle.Kill();
            if (moveHandle.IsActive) moveHandle.Kill();
            if (sizeHandle.IsActive) sizeHandle.Kill();
            incrementalActive = false;
            card.anchoredPosition = cardHome;
            card.sizeDelta = cardSize;

            Vector2 bump = cardHome + new Vector2(0f, -130f);
            Vector2 bigSize = cardSize + new Vector2(60f, -30f);

            seqHandle = RTween.Sequence()
                .Call(SetSequenceStart)
                .Add(RTween.Color(cardImage, Palette[0], Palette[1], 0.35f))
                .Wait(0.1f)
                .Add(RTween.UIMove(card, cardHome, bump, 0.5f).SetEase(EaseType.OutBack))
                .Add(RTween.SizeDelta(card, cardSize, bigSize, 0.4f).SetEase(EaseType.OutQuad))
                .Wait(0.1f)
                .Add(RTweenEffects.PunchUIPosition(card, new Vector2(36f, 18f), 0.45f, 6, 1f))
                .Wait(0.15f)
                .Add(RTween.UIMove(card, bump, cardHome, 0.45f).SetEase(EaseType.InOutCubic))
                .Add(RTween.SizeDelta(card, bigSize, cardSize, 0.4f).SetEase(EaseType.InOutCubic))
                .Call(SetSequenceDone)
                .Play();
        }

        void SetSequenceStart()
        {
            SetStatus("Sequence: color > move > punch > return");
        }

        void SetSequenceDone()
        {
            SetStatus("Sequence complete");
        }

        void OnEasing()
        {
            if (easeDots == null || easeDotHomes == null) return;
            StopSequence();
            EaseType ease = EaseCycle[easeIndex];
            for (int i = 0; i < easeDots.Length; i++)
            {
                if (easeDots[i] == null) continue;
                RTween.UIMove(easeDots[i], easeDotHomes[i], easeDotHomes[i] + DotTravel, 0.85f)
                    .SetEase(ease)
                    .SetRepeat(1, RepeatType.Yoyo)
                    .SetDelay(i * 0.06f);
            }
            SetStatus("Ease comparison: " + ease);
            easeIndex = (easeIndex + 1) % EaseCycle.Length;
        }

        void OnLoop()
        {
            if (card == null) return;
            StopSequence();
            if (loopActive)
            {
                if (loopHandle.IsActive) loopHandle.Kill();
                card.localScale = Vector3.one;
                loopActive = false;
                SetStatus("Loop stopped");
                return;
            }

            loopHandle = RTween.Scale(card, Vector3.one, Vector3.one * 1.16f, 0.45f)
                .SetEase(EaseType.InOutQuad)
                .SetRepeat(-1, RepeatType.Yoyo);
            loopActive = true;
            SetStatus("Infinite loop: SetRepeat(-1, Yoyo)");
        }

        void OnProgress()
        {
            if (progressBar == null) return;
            if (progressHandle.IsActive) progressHandle.Kill();
            progressBar.fillAmount = 0f;
            progressHandle = RTween.Value(0f, 1f, 2.2f, SetProgressVisual)
                .SetEase(EaseType.InOutQuad);
            SetStatus("RTween.Value - drives fillAmount");
        }

        void SetProgressVisual(float value)
        {
            if (progressBar != null) progressBar.fillAmount = value;
        }

        void OnDelayed()
        {
            if (delayHandle.IsActive) delayHandle.Kill();
            delayHandle = RTween.DelayedCall(1.2f, OnDelayedFired);
            SetStatus("RTween.DelayedCall armed (1.2s)...");
        }

        void OnDelayedFired()
        {
            SetStatus("DelayedCall fired!");
        }

        void OnSlider()
        {
            if (progressSlider == null) return;
            if (sliderHandle.IsActive) sliderHandle.Kill();
            sliderHandle = RTween.SliderValue(progressSlider, 0f, 100f, 1.6f)
                .SetEase(EaseType.InOutQuad);
            SetStatus("RTween.SliderValue");
        }

        void OnIncremental()
        {
            if (card == null) return;
            StopSequence();
            if (incrementalActive)
            {
                if (incrementalHandle.IsActive) incrementalHandle.Kill();
                card.anchoredPosition = cardHome;
                incrementalActive = false;
                SetStatus("Incremental stopped");
                return;
            }

            if (moveHandle.IsActive) moveHandle.Kill();
            card.anchoredPosition = cardHome;
            incrementalHandle = RTween.UIMoveY(card, -45f, 0.7f)
                .SetEase(EaseType.OutQuad)
                .SetRepeat(-1, RepeatType.Incremental);
            incrementalActive = true;
            SetStatus("Incremental loop: UIMoveY");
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
            ResetCard();
            loopActive = false;
            incrementalActive = false;
            colorIndex = 0;
            easeIndex = 0;

            if (progressBar != null) progressBar.fillAmount = 0f;
            if (progressSlider != null) progressSlider.value = 0f;
            if (typewriterLabel != null) typewriterLabel.maxVisibleCharacters = typewriterLabel.text.Length;
            if (badgeAnimator != null) badgeAnimator.Play();

            SetStatus("RTween.KillAll() - scene reset");
        }

        void ResetCard()
        {
            if (card != null)
            {
                card.anchoredPosition = cardHome;
                card.sizeDelta = cardSize;
                card.localScale = Vector3.one;
            }

            if (cardGroup != null) cardGroup.alpha = 1f;
            if (cardImage != null) cardImage.color = Palette[0];

            if (easeDots == null || easeDotHomes == null) return;
            for (int i = 0; i < easeDots.Length; i++)
            {
                if (easeDots[i] != null) easeDots[i].anchoredPosition = easeDotHomes[i];
            }
        }
    }
}
