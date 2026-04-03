using System;
using System.Collections.Generic;
using System.Text;
using GameFramework;
using UnityEngine;

namespace GameRuntime
{
    public static class TextUtil
    {
        // 修改为 double 避免计算时转换
        private static readonly double[] _times = { 1000000.0, 1000.0 };
        private static readonly string[] _timesNames = { "M", "K" };
        // 缓存格式字符串，避免每次生成
        private static readonly string[] _smartFormats = { "F0", "F1", "F2", "F3" };

        /// <summary>
        /// 数字转字符串
        /// </summary>
        public static string NumberToString(long value, int precision = 1)
        {
            if (value == 0) return "0";

            // 处理由 long.MinValue 取绝对值导致的溢出问题
            if (value == long.MinValue) return "-9.22E"; // 极端边界情况处理
            long absValue = Math.Abs(value);
            int formatIndex = Math.Clamp(precision, 0, _smartFormats.Length - 1);
            for (int i = 0; i < _times.Length; i++)
            {
                if (absValue >= _times[i])
                {
                    double convertedValue = value / _times[i]; // 注意：这里直接用带符号的 value 除
                    // 在现代 C# 中，简单的字符串格式化内部已有优化
                    // 直接返回结果，放弃复用 StringBuilder，因为 return string 本身就是大头
                    return convertedValue.ToString(_smartFormats[formatIndex]) + _timesNames[i];
                }
            }

            return value.ToString();
        }

        // 预计算 10 的幂次，避免循环计算，支持到 6 位小数（float 精度极限）
        private static readonly float[] _pow10 = { 1f, 10f, 100f, 1000f, 10000f, 100000f, 1000000f };

        /// <summary>
        /// 截断转字符串（不四舍五入，自动去零）
        /// </summary>
        /// <param name="v">数值</param>
        /// <param name="extNum">保留小数位数 (0-6)</param>
        public static string CutToString(this float v, int extNum = 1)
        {
            // 边界检查
            if (extNum <= 0) return Mathf.Floor(v).ToString("F0");

            // 确保索引不越界
            int index = extNum < _pow10.Length ? extNum : _pow10.Length - 1;
            float p = _pow10[index];

            // 执行截断逻辑
            // 使用 Mathf.Floor 对正负数处理逻辑可能不同，通常游戏数值采用 (int) 强转截断
            float l = Mathf.Floor(v * p) / p;

            // 直接格式化为 "G" 格式：
            // "G" 格式会自动去除末尾无效的 0，且在精度范围内表现良好
            // 如果需要严格限制最大位数，再使用 ToString
            return l.ToString();
        }



        /// <summary>
        /// 检测昵称是否合法
        /// </summary>
        /// <returns></returns>
        public static bool CheckNickname(string nickname)
        {
            int len = nickname.Length;
            if (len < 3 || len > 25) return false;
            return true;
        }

        private static Dictionary<char, int> spriteNumMap = new()
        {
            { '0',0},
            { '1',1},
            { '2',2},
            { '3',3},
            { '4',4},
            { '5',5},
            { '6',6},
            { '7',7},
            { '8',8},
            { '9',9},
            { '+',10},
            { '-',11},
            { '%',12},
            { '(',13},
            { ')',14},
            { '.',15},
            { 'k',16},
            { 'K',16},
            { 'm',17},
            { 'M',17},

        };
        public static string CanvertSpriteText(string str, Color color)
        {
            StringBuilder sb = new();
            string colorTag = $"color=#{ToArgbHex(color)}";
            foreach (var c in str)
            {
                if (!spriteNumMap.TryGetValue(c, out int index)) continue;
                sb.Append($"<sprite={index} {colorTag}>");
            }
            return sb.ToString();//FEFFB6
        }

        public static string CanvertSpriteText(long value, Color color, bool fullSymbol = false)
        {
            string str = NumberToString(value);
            if (fullSymbol && value > 0) str = "+" + str;
            StringBuilder sb = new();
            string colorTag = $"color=#{ToArgbHex(color)}";
            foreach (var c in str)
            {
                if (!spriteNumMap.TryGetValue(c, out int index)) continue;
                sb.Append($"<sprite={index} {colorTag}>");
            }
            return sb.ToString();
        }

        public static string CanvertSpriteText(string str, string colroHex = "ffffff")
        {
            StringBuilder sb = new();
            string colorTag = $"color=#{colroHex}";
            foreach (var c in str)
            {
                if (!spriteNumMap.TryGetValue(c, out int index)) continue;
                sb.Append($"<sprite={index} {colorTag}>");
            }
            return sb.ToString();//FEFFB6
        }

        private static string ToArgbHex(Color color)
        {
            // 将颜色分量转换为0-255范围的整数
            byte a = (byte)(Mathf.Clamp01(color.a) * 255);
            byte r = (byte)(Mathf.Clamp01(color.r) * 255);
            byte g = (byte)(Mathf.Clamp01(color.g) * 255);
            byte b = (byte)(Mathf.Clamp01(color.b) * 255);

            // 格式化为8位ARGB十六进制字符串
            return $"{r:X2}{g:X2}{b:X2}{a:X2}";
        }


        // 预读 StringBuilder 缓存，避免高频调用时的内存分配
        // 注意：如果是多线程环境（通常 UI 不会），请移除 static 缓存
        private static readonly StringBuilder _sb = new StringBuilder(16);

        /// <summary>
        /// 格式化倒计时：超过 1 天显示 XdXh，否则显示 00:00:00
        /// </summary>
        public static string ConvertCDTime(int second)
        {
            second = second < 0 ? 0 : second; // 替代 Mathf.Clamp 提升微量性能

            _sb.Clear();

            // 如果超过 24 小时 (86400秒)
            if (second > 86400)
            {
                int d = second / 86400;
                int h = (second % 86400) / 3600;
                return _sb.Append(d).Append('d').Append(h.ToString("D2")).Append('h').ToString();
            }

            int hours = second / 3600;
            int minutes = (second % 3600) / 60;
            int seconds = second % 60;

            // 使用自定义格式化逻辑减少 ToString 调用
            return _sb.Append(hours.ToString("D2")).Append(':')
                      .Append(minutes.ToString("D2")).Append(':')
                      .Append(seconds.ToString("D2")).ToString();
        }

        /// <summary>
        /// 格式化为 MM:SS (允许 MM 超过 60)
        /// </summary>
        public static string ConvertCDTimeMin(int second)
        {
            second = second < 0 ? 0 : second;

            int minutes = second / 60;
            int seconds = second % 60;

            _sb.Clear();
            return _sb.Append(minutes.ToString("D2")).Append(':')
                      .Append(seconds.ToString("D2")).ToString();
        }

    }
}
