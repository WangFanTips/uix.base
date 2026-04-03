using System.Collections.Generic;
using UnityEngine;

namespace GameFramework
{
    public class ColorCom : MonoBehaviour
    {
        [System.Serializable]
        public class ColorData
        {
            public string name;
            public int id;
            public Color color = Color.white;
        }

        public List<ColorData> list;

        public Color GetColor(string name)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].name == name)
                {
                    return list[i].color;
                }
            }
            return Color.white;
        }

        public Color GetColor(int id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].id == id)
                {
                    return list[i].color;
                }
            }
            return Color.white;
        }

        public string GetHex(string name)
        {
            return ToArgbHex(GetColor(name));
        }

        public string GetHex(int id)
        {
            return ToArgbHex(GetColor(id));
        }

        public static string ToArgbHex(Color color)
        {
            // 将颜色分量转换为0-255范围的整数
            byte a = (byte)(Mathf.Clamp01(color.a) * 255);
            byte r = (byte)(Mathf.Clamp01(color.r) * 255);
            byte g = (byte)(Mathf.Clamp01(color.g) * 255);
            byte b = (byte)(Mathf.Clamp01(color.b) * 255);

            // 格式化为8位ARGB十六进制字符串
            return $"{r:X2}{g:X2}{b:X2}{a:X2}";
        }


    }
}
