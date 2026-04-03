using UnityEditor;
using UnityEngine;
using System;
using System.Reflection;
using System.IO;

namespace GameEditor
{
    public class SObjectConfAttribute : Attribute
    {
        public readonly string file;

        public SObjectConfAttribute(string file)
        {
            this.file = file;
        }
    }

    public abstract class MScriptableObject : ScriptableObject
    {
        public virtual void Initialize() { }
    }

    public class MScriptableObject<T> : MScriptableObject where T : MScriptableObject
    {
        private static T t;
        public static T Get
        {
            get
            {
                if (t == null)
                {
                    string configPath = GetPath();
                    if (string.IsNullOrEmpty(configPath)) return null;

                    if (!File.Exists(configPath))
                    {
                        t = CreateInstance<T>();
                        AssetDatabase.CreateAsset(t, configPath);
                        AssetDatabase.SaveAssetIfDirty(t);
                        EditorUtility.SetDirty(t);
                        AssetDatabase.Refresh();
                    }
                    else
                    {
                        t = AssetDatabase.LoadAssetAtPath<T>(configPath);
                    }
                    t.Initialize();
                }
                return t;
            }
           
        }

        private static string GetPath()
        {
            Type type = typeof(T);
            var soConf = type.GetCustomAttribute<SObjectConfAttribute>();
            if (soConf == null)
            {
                Debug.LogError("未添加属性:[SObjectConfAttribute]");
                return null;
            }
            string configDir = Path.GetDirectoryName(soConf.file);
            if (!Directory.Exists(configDir)) Directory.CreateDirectory(configDir);
            return soConf.file;
        }

        public virtual void Save()
        {
            string configPath = GetPath();
            if (string.IsNullOrEmpty(configPath)) return;

            if (!File.Exists(configPath))
            {
                t = CreateInstance<T>();
                AssetDatabase.CreateAsset(t, configPath);
            }
            else
            {
                t = AssetDatabase.LoadAssetAtPath<T>(configPath);
            }
            EditorUtility.SetDirty(t);
            AssetDatabase.SaveAssetIfDirty(t);
            AssetDatabase.Refresh();
            Debug.Log($"保存完成:{configPath}");
        }
    }
}
