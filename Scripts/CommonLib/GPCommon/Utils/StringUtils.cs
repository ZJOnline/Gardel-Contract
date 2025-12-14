using System;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GPCommon
{
    public static class StringUtils
    {
        private static readonly string[] SizeSuffixes =
            {"bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB"};

        /// <summary>
        /// Caution:This method have bad performance on device
        /// </summary>
        /// <param name="value"></param>
        /// <param name="decimalPlaces"></param>
        /// <returns></returns>
        public static string ToSizeSuffix(this object value, int decimalPlaces = 1)
        {
            var v = 0L;
            long.TryParse(value.ToString(), out v);

            if (v < 0)
                return "-" + ToSizeSuffix(-v);

            var i = 0;
            var t = (decimal) v;
            while (Math.Round(t, decimalPlaces) >= 1000)
            {
                t /= 1024;
                i++;
            }

            return string.Format("{0:n" + decimalPlaces + "} {1}", t, SizeSuffixes[i]);
        }

        public static string ToRepeatStr(this string s, int count)
        {
            return new StringBuilder().Insert(0, s, count).ToString();
        }

        public static float FindFloat(this string content)
        {
            if (string.IsNullOrEmpty(content))
                return 0f;

            var r = new Regex(@"\d+(\.\d+)?");
            var matchStr = r.Match(content).Value;

            if (string.IsNullOrEmpty(matchStr))
                return 0f;

            float result;
            float.TryParse(matchStr, out result);

            return result;
        }

        public static string Colored(this string content, string color = "cyan")
        {
            return $"<color={color}>{content}</color>";
        }

        public static string LastStr(this string s, int count)
        {
            var c = Mathf.Min(s.Length, count);
            return s.Substring(s.Length - c, c);
        }
    }
}