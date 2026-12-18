using UnityEngine;
using UnityEngine.EventSystems;

namespace RG.Tweening.Demos
{
    [RequireComponent(typeof(RectTransform))]
    public class DemoPressPunch : MonoBehaviour, IPointerDownHandler
    {
        RectTransform rectTransform;
        TweenHandle punchHandle;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (punchHandle.IsActive) punchHandle.Kill();
            punchHandle = RTweenEffects.PunchUIPosition(rectTransform, new Vector2(14f, 14f), 0.35f, 6, 1f);
        }
    }
}
