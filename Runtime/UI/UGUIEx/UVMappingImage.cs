using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.UGUIEx
{
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public class UVMappingImage : MonoBehaviour, IMeshModifier
    {
        private Graphic m_Graphic;

        protected void OnEnable()
        {
            m_Graphic = GetComponent<Graphic>();
            if (m_Graphic) m_Graphic.SetVerticesDirty();
        }

        protected void OnValidate()
        {
            if (m_Graphic) m_Graphic.SetVerticesDirty();
        }

        public void ModifyMesh(VertexHelper vh)
        {
            if (!enabled || m_Graphic == null) return;

            Vector4 uvRect = Vector4.zero;

            // 修正：手动判断当前的有效 Sprite
            if (m_Graphic is Image image)
            {
                // 模拟 activeSprite 的逻辑：优先使用 overrideSprite，否则使用原始 sprite
                Sprite currentSprite = image.overrideSprite != null ? image.overrideSprite : image.sprite;

                if (currentSprite != null)
                {
                    Vector4 u = UnityEngine.Sprites.DataUtility.GetOuterUV(currentSprite);
                    // x=MinU, y=MinV, z=Width, w=Height
                    uvRect = new Vector4(u.x, u.y, u.z - u.x, u.w - u.y);
                }
            }

            int count = vh.currentVertCount;
            UIVertex vert = new UIVertex();
            for (int i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vert, i);
                vert.uv1 = uvRect;
                vh.SetUIVertex(vert, i);
            }
        }

        public void ModifyMesh(Mesh mesh) { }
    }
}