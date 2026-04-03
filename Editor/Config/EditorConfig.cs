using GameFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace GameEditor
{
    internal class EditorConfigAttribute : Attribute
    {
        internal readonly string name;
        internal EditorConfigAttribute(string name)
        {
            this.name = name;
        }
    }

    internal interface IEditorConfig
    {
        public const string DIR = "Assets/Arts/_config/";
        void Initialize(string savePath);
        void Save();
    }

    internal class EditorConfig<T> : IEditorConfig where T : IEditorConfig, new()
    {
        private string savePath;

        private static T t;
        public static T Get
        {
            get
            {
                if (t == null)
                {
                    string configPath = GetPath();
                    string dir = Path.GetDirectoryName(configPath);
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                    if (string.IsNullOrEmpty(configPath)) return default;
                    if (!File.Exists(configPath))
                        t = new T();
                    else
                        t = JsonObject.Deserialize<T>(File.ReadAllText(configPath));
                    if (t != null)
                        t.Initialize(configPath);
                }
                return t;
            }
        }

        public virtual void Initialize(string savePath)
        {
            this.savePath = savePath;
        }

        public virtual void Save()
        {
            string path = this.savePath;
            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, JsonObject.Serialize(this));
        }

        public void Reset()
        {
            t = default;
        }

        private static string GetPath()
        {
            Type type = typeof(T);
            var soConf = type.GetCustomAttribute<EditorConfigAttribute>();
            if (soConf == null)
            {
                Debug.LogError("未添加属性:[EditorConfigAttribute]");
                return null;
            }
            return $"{soConf.name}.cfg";
        }
    }

    [SObjectConf(IEditorConfig.DIR + "/build_config.asset")]
    public class EditorConfig : MScriptableObject<EditorConfig>
    {
        public string assetRootPath = "Assets/Arts/";//资源根目录
        public string atlasConfigPath = IEditorConfig.DIR + "atlasitems/atlasData.asset";//图集配置路径
    }

}