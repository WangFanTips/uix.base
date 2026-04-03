using UnityEngine;
using UnityEngine.UI;

namespace GameFramework
{
    public class PivotImage : Image
    {
        public bool isSetPivot = false;
        public new Sprite sprite
        {
            get
            {
                return base.sprite;
            }

            set
            {
                base.sprite = value;
                if (isSetPivot) UpdatePivot();
            }
        }

        public void ResetPivot()
        {
            if (!isSetPivot) return;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
        }

        public void UpdatePivot()
        {
            if (!isSetPivot) return;
            var sp = base.sprite;
            if (sp == null) return;
            rectTransform.pivot = new Vector2(sp.pivot.x / sp.rect.width, sp.pivot.y / sp.rect.height);
        }
    }
}
