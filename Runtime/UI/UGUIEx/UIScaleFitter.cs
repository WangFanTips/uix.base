using GameFramework.UI;
using UnityEngine;

namespace GameFramework.UGUIEx
{
    [RequireComponent(typeof(RectTransform))]
    public class UIScaleFitter : MonoBehaviour
    {
        public enum ScaleType
        {
            Auto,
            Width,
            Height,
        }

        public bool useScale;
        public ScaleType scaleType;
        private RectTransform rect;

        private void Start()
        {
            switch (scaleType)
            {
                case ScaleType.Auto:
                    AutoSet();
                    break;
                case ScaleType.Width:
                    WidthSet();
                    break;
                case ScaleType.Height:
                    HeightSet();
                    break;

            }
        }

        public Vector2 Size
        {
            get
            {
                return rect.sizeDelta * rect.localScale;
            }
        }

        private void AutoSet()
        {
            rect = GetComponent<RectTransform>();
            if (!rect) return;
            Canvas canvas = UICanvas.instance.Canvas;
            if (!canvas) return;
            RectTransform rootRect = canvas.GetComponent<RectTransform>();
            float constScale = 1920f / 1080f;
            float rootScale = rootRect.sizeDelta.y / rootRect.sizeDelta.x;
            if (Mathf.Abs(constScale - rootScale) < 0.01f) return;
            float scale = constScale > rootScale ? constScale / rootScale : rootScale / constScale;

            float heightScale = UICanvas.instance.heightScale;
            if (useScale)
            {
                rect.localScale *= scale * heightScale;
            }
            else
            {
                Vector2 size = rect.sizeDelta * scale * heightScale;
                rect.sizeDelta = size ;
            }
        }

        private void AutoSet1()
        {
            rect = GetComponent<RectTransform>();
            if (!rect) return;
            Canvas canvas = UICanvas.instance.Canvas;
            if (!canvas) return;
            RectTransform rootRect = canvas.GetComponent<RectTransform>();
            Vector2 size = rect.sizeDelta;
            Vector2 rootSize = rootRect.sizeDelta;
            float scale = 1;
            if (size.x < rootSize.x)
                scale = size.x / rootSize.x;
            else if (size.y < rootSize.y)
                scale = size.y / rootSize.y;
            if (scale == 1) return;

            float heightScale = UICanvas.instance.heightScale;
            if (useScale)
            {
                rect.localScale /= scale * heightScale;
            }
            else
            {
                size = size / scale;
                size = new Vector2(size.x, size.y * heightScale);

                rect.sizeDelta = size;
            }
        }

        private void WidthSet()
        {
            rect = GetComponent<RectTransform>();
            if (!rect) return;
            Canvas canvas = UICanvas.instance.Canvas;
            if (!canvas) return;
            RectTransform rootRect = canvas.GetComponent<RectTransform>();
            float scale = rootRect.sizeDelta.x / 1080f;
            if (useScale)
                rect.localScale *= scale;
            else
                rect.sizeDelta *= scale;

        }

        private void HeightSet()
        {
            rect = GetComponent<RectTransform>();
            if (!rect) return;
            Canvas canvas = UICanvas.instance.Canvas;
            if (!canvas) return;
            RectTransform rootRect = canvas.GetComponent<RectTransform>();
            float scale = rootRect.sizeDelta.y / 1920f;
            if (useScale)
                rect.localScale *= scale;
            else
                rect.sizeDelta *= scale;

        }

    }
}
