using UnityEngine;
using UnityEngine.EventSystems;

namespace BrawlTwo
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public static Vector2 Value { get; private set; }
        public RectTransform Knob;
        private RectTransform rect;

        private void Awake() { rect=GetComponent<RectTransform>(); }

        public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,eventData.position,eventData.pressEventCamera,out local))
            {
                Vector2 half=rect.sizeDelta*0.5f;
                Value=Vector2.ClampMagnitude(new Vector2(local.x/half.x,local.y/half.y),1f);
                if (Knob!=null) Knob.anchoredPosition=Value*(half.x*0.48f);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value=Vector2.zero;
            if (Knob!=null) Knob.anchoredPosition=Vector2.zero;
        }
    }
}
