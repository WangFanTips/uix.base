using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.UGUIEx
{
    public class UUGUISlider : Slider
    {
        public Text txt_desc;
        public string start;
        public string end;
        public string format;

        private float nextValue=-1;
        private float animTime;
        private float curSetValueTime;
        private float oldValue;

        protected override void Set(float input, bool sendCallback = true)
        {
            base.Set(input, sendCallback);
            if (!txt_desc) return;
            txt_desc.text = string.Format("{0}{1}{2}", start, value.ToString(format), end);
        }

        public void SetValue(float value,float animTime)
        {
            if (animTime <= 0)
            {
                this.animTime = 0;
                nextValue = -1;
                this.value = value;
            }
            else
            {
                this.nextValue = value;
                this.animTime = animTime;
                curSetValueTime = Time.time;
                oldValue = this.value;
            }
        }

        protected override void Update()
        {
            base.Update();
            if (nextValue <0 || animTime<=0) return;
            float v = animTime / (Time.time - curSetValueTime);
            this.value = Mathf.Lerp(oldValue, nextValue,v);
            if (v >= 1)
            {
                nextValue = -1;
                animTime = 0;
            }
        }
    }
}
