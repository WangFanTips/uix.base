using UnityEngine.UI;

namespace GameFramework.SDK
{
    public class SDKFontText : Text
    {
        protected override void Start()
        {
            base.Start();
            if (SDKF.Get != null && SDKF.Get.font != null)
                font = SDKF.Get.font;
        }
    }
}