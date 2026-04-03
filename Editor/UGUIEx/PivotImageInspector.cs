using GameFramework;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace GameEditor.UGUIEx
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(PivotImage), true)]
    public class PivotImageInspector : ImageEditor
    {
        private PivotImage pivotImage;
        private Sprite curSprite;
        private SerializedProperty isSetPivot;

        protected override void OnEnable()
        {
            base.OnEnable();
            pivotImage = (PivotImage)target;
            curSprite = pivotImage.sprite;
            isSetPivot = serializedObject.FindProperty("isSetPivot");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.PropertyField(isSetPivot);
            if (isSetPivot.boolValue)
            {
                if (curSprite != pivotImage.sprite)
                {
                    pivotImage.UpdatePivot();
                    curSprite = pivotImage.sprite;
                }

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("UpdatePivot"))
                {
                    pivotImage.UpdatePivot();
                }

                if (GUILayout.Button("ResetPivot"))
                {
                    pivotImage.ResetPivot();
                }


                if (GUILayout.Button("PosZeroPivot"))
                {
                    PosZeroPivot();
                }

                GUILayout.EndHorizontal();
            }
            serializedObject.ApplyModifiedProperties();
        }

        private void PosZeroPivot()
        {
            var rectTrasnform = pivotImage.GetComponent<RectTransform>();
            Vector2 pivot = rectTrasnform.pivot;
            Vector2 pos = rectTrasnform.anchoredPosition;
            Vector2 size = rectTrasnform.sizeDelta;
            //pos置为0，修改pivot保持相对位置不变
            Vector2 deltaPivot = new Vector2(pos.x / size.x, pos.y / size.y);
            rectTrasnform.pivot = new Vector2(pivot.x - deltaPivot.x, pivot.y - deltaPivot.y);
            rectTrasnform.anchoredPosition = Vector2.zero;

            string path = AssetDatabase.GetAssetPath(curSprite);
            //设置Sprite的pivot
            TextureImporter textureImporter = TextureImporter.GetAtPath(path) as TextureImporter;
            if (textureImporter != null)
            {
                TextureImporterSettings settings = new TextureImporterSettings();
                textureImporter.ReadTextureSettings(settings);
                //设置Sprite的pivot模式为Custom
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = rectTrasnform.pivot;
                textureImporter.SetTextureSettings(settings);
                textureImporter.SaveAndReimport();
            }
        }
    }
}