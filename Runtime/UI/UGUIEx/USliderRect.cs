using UnityEngine;
using UnityEngine.Events;

namespace GameFramework
{
    public class USliderRect : MonoBehaviour
    {
        [SerializeField] float minValue = 0.0f;
        [SerializeField] float maxValue = 0.0f;
        [SerializeField][Range(0.0f, 1.0f)][InspectorName("value")] float m_value;
        [SerializeField] bool isHorizontal;

        private RectTransform m_rect;
        private RectTransform rect
        {
            get
            {
                if (m_rect == null)
                    m_rect = GetComponent<RectTransform>();
                return m_rect;
            }
        }
        public float value
        {
            get
            {
                return m_value;
            }
            set
            {
                m_value = Mathf.Clamp(value, 0.0f, 1.0f);
                UpdateRect();
            }
        }

        public UnityEvent<float> onChangeValue;

        private void UpdateRect()
        {
            if (maxValue < 1.0f) maxValue = 1.0f;
            Vector2 size = rect.sizeDelta;
            int hor = isHorizontal ? 1 : 0;
            int ver = 1 - hor;
            float v = Mathf.Clamp01((hor * size.x + ver * size.y) / maxValue);
            if (Mathf.Abs(v - m_value) < 0.0001f) return;
            float target = Mathf.Lerp(minValue, maxValue, m_value);
            rect.sizeDelta = new Vector2(size.x * ver + target * hor, size.y * hor + target * ver);
            onChangeValue?.Invoke(m_value);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UpdateRect();
        }
#endif
    }
}
