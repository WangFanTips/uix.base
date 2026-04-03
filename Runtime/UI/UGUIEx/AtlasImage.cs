using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace GameFramework.UGUIEx
{
    public class AtlasImage : PivotImage
    {
        public bool nativeSize = false;
        public SpriteAtlas atlas;

        public void Swatch(string name)
        {
            if (this.sprite)
            {
                if (string.Equals(this.sprite.name, name))
                    return;
            }

            if (atlas == null)
            {
                if (!this.sprite)
                {
                    Debug.Log("未设置初始Sprite");
                    return;
                }
                atlas = FindAtlasForSprite(this.sprite);
            }
            if (!atlas)
            {
                Debug.Log("未找到图集");
                return;
            }
            var sp = atlas.GetSprite(name);
            if (sp != null)
            {
                sp.name= name;
                this.sprite = sp;
                if (nativeSize)
                    SetNativeSize();
            }
            else
            {
                Debug.Log("图集未找到对应的Sprite:" + name);
            }
        }

        public static SpriteAtlas FindAtlasForSprite(Sprite sprite)
        {
            // 获取所有已加载的 SpriteAtlas
            SpriteAtlas[] atlases = Resources.FindObjectsOfTypeAll<SpriteAtlas>();
            foreach (var atlas in atlases)
            {
                if (atlas.CanBindTo(sprite))
                    return atlas;
            }
            return null;
        }

        protected override void OnDestroy()
        {
            atlas = null;
            base.OnDestroy();
        }
    }
}
