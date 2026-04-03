
using UnityEngine.UI;
using UnityEngine;
using System.Collections.Generic;

namespace GameFramework.UGUIEx
{
    public class SwitchImage : PivotImage
    {
        [System.Serializable]
        public class SpriteData
        {
            public int key;
            public string strKey;
            public Sprite sprite;
        }

        public bool nativeSize = false;
        [SerializeField]
        private List<SpriteData> spriteDataList;

        public void Switch(int key)
        {
            var data= spriteDataList.Find(v => v.key == key);
            Set(data);
        }

        public void Switch(string key)
        {
            var data = spriteDataList.Find(v => v.strKey == key);
            Set(data);
        }

        private void Set(SpriteData data)
        {
            if (data != null && data.sprite != null)
            {
                this.sprite = data.sprite;
                if (nativeSize)
                    SetNativeSize();
            }
            else
            {
                Debug.LogError("未找到对应的Sprite");
            }
        }

        public void Clear()
        {
            spriteDataList.Clear();
        }
    }
}
