
using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace GameEditor
{
    internal class FloderAtlasHeaderInspector : IHeaderInspector
    {
        private Object target;
        private bool isSetAtlas;
        private string atlasConfigPath;//图集配置路径
        private string atlasSaveDir;//图集保存路径
        private AtlasData atlasData;
        private AtlasItem atlasItem;
        private FilterMode textureFilterMode;

        void IHeaderInspector.OnStart(Object target)
        {
            this.target = target;

            atlasConfigPath = EditorConfig.Get.atlasConfigPath;
            atlasSaveDir = Path.GetDirectoryName(atlasConfigPath) + "/atlasitems";
            if (!File.Exists(atlasConfigPath))
            {
                atlasData = ScriptableObject.CreateInstance<AtlasData>();
                AssetDatabase.CreateAsset(atlasData, atlasConfigPath);
                AssetDatabase.Refresh();
                AssetDatabase.SaveAssets();
            }
            else
                atlasData = AssetDatabase.LoadAssetAtPath<AtlasData>(atlasConfigPath);
            if (atlasData.atlasList == null) atlasData.atlasList = new();

            atlasItem = atlasData.atlasList.Find(v => v.bindFloder == this.target);
            isSetAtlas = atlasItem != null;

            if (atlasItem != null && atlasItem.atlas != null)
            {
                SpriteAtlasImporter atlasImport = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(atlasItem.atlas)) as SpriteAtlasImporter;
                textureFilterMode = atlasImport.textureSettings.filterMode;
            }
            else
            {
                textureFilterMode = FilterMode.Bilinear;
            }
        }


        //更新图集
        private void UpdateAtlas()
        {
            if (isSetAtlas && atlasItem != null) return;
            if (!isSetAtlas && atlasItem == null) return;

            if (isSetAtlas)
            {
                atlasItem = new() { bindFloder = this.target, atlas = CreataeAtlas() };
                atlasData.atlasList.Add(atlasItem);
                SetAtlasSpriteFormat();
            }
            else
            {
                if (atlasItem.atlas != null)
                    AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(atlasItem.atlas));
                atlasData.atlasList.Remove(atlasItem);
                atlasItem = null;
            }
            EditorUtility.SetDirty(atlasData);
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();
        }

        private void SetAtlasSpriteFormat()
        {
            string dir = AssetDatabase.GetAssetPath(target);
            if (!Directory.Exists(dir)) return;

            var guids = AssetDatabase.FindAssets("t:Sprite", new string[] { dir });
            foreach (var guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter textureImporter = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (textureImporter != null && textureImporter.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    // 设置压缩为 None
                    textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
                    textureImporter.SaveAndReimport();
                }
            }
        }

        //创建图集资源
        private SpriteAtlas CreataeAtlas()
        {
            if (!Directory.Exists(atlasSaveDir)) Directory.CreateDirectory(atlasSaveDir);
            string path = $"{atlasSaveDir}/{AssetDatabase.GUIDFromAssetPath(AssetDatabase.GetAssetPath(target))}.spriteatlasv2";
            var atlas = new SpriteAtlasAsset();
            atlas.Add(new Object[] { target });
            SpriteAtlasAsset.Save(atlas, path);
            AssetDatabase.Refresh();
            AtlasSetting(path);
            return AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);
        }

        //图集设置
        private void AtlasSetting(string path, FilterMode filterMode = FilterMode.Bilinear)
        {
            SpriteAtlasImporter atlasImport = AssetImporter.GetAtPath(path) as SpriteAtlasImporter;
            if (atlasImport == null)
            {
                Debug.Log("图集设置错误:" + path);
                return;
            }
            atlasImport.packingSettings = new SpriteAtlasPackingSettings
            {
                blockOffset = atlasImport.packingSettings.blockOffset,
                enableAlphaDilation = true,
                enableRotation = false,
                enableTightPacking = false,
                padding = 2,
            };

            atlasImport.textureSettings = new SpriteAtlasTextureSettings
            {
                filterMode = filterMode
            };

            atlasImport.SetPlatformSettings(new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 2048,
                format = TextureImporterFormat.ASTC_5x5
            });

            atlasImport.SetPlatformSettings(new TextureImporterPlatformSettings
            {
                name = "iPhone",
                overridden = true,
                maxTextureSize = 2048,
                format = TextureImporterFormat.ASTC_5x5
            });

            atlasImport.SaveAndReimport();
        }

        void IHeaderInspector.OnHeaderGUI()
        {
            EUIContent.DrawHorLine(1);
            GUILayout.Space(5);
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Space(5);
            GUILayout.Label("Atlas:",  GUILayout.Width(45));
            GUILayout.Space(5);
            bool b = GUILayout.Toggle(isSetAtlas, "", GUILayout.Width(20));
            if (b && atlasItem != null)
                EditorGUILayout.ObjectField(atlasItem.atlas, typeof(Object), false);
            GUILayout.EndHorizontal();
            GUILayout.Space(4);
            if (b != isSetAtlas)
            {
                isSetAtlas = b;
                UpdateAtlas();
            }

            if (isSetAtlas && atlasItem != null)
            {
                DrawSetting();
            }
            GUILayout.EndVertical();
        }

        private void DrawSetting()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(5);
            GUILayout.Label("Filter:",GUILayout.Width(45));
            GUILayout.Space(5);
            var mode = (FilterMode)EditorGUILayout.EnumPopup(textureFilterMode);
            GUILayout.EndHorizontal();
            if (textureFilterMode != mode)
            {
                textureFilterMode = mode;
                if (atlasItem != null && atlasItem.atlas != null)
                {
                    AtlasSetting(AssetDatabase.GetAssetPath(atlasItem.atlas), textureFilterMode);
                }
            }

        }
    }
}
