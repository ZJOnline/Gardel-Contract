using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace GPCommon
{
    public static class CommonUtils
    {
        public static readonly float ToleranceFloat = 0.001f;

        public static List<T> GetDuplicatedItems<T>(this List<T> list)
        {
            return list.GroupBy(s => s).Where(x => x.ToList().Count > 1)
                .SelectMany(x => x.ToList()).ToList();
        }

        public static List<T> GetDuplicatedItems<T, Y>(this List<T> list, Func<T, Y> selector)
        {
            return list.GroupBy(selector).Where(x => x.ToList().Count > 1)
                .SelectMany(x => x.ToList()).ToList();
        }

        public static void SafeInvokeOneshot(ref Action action)
        {
            if (action == null) return;

            var t = action;
            action = null;
            t.Invoke();
        }

        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        public static bool IsNullOrAllSpace(this string str)
        {
            if (str.IsNullOrEmpty())
            {
                return true;
            }

            for (var i = 0; i < str.Length; i++)
            {
                var chr = str[i];
                if (chr != ' ' && chr != '\r')
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsNearZero(this float f, float tolerance = 0.001f)
        {
            return Math.Abs(f) < tolerance;
        }

        public static bool IsNear(this float f1, float f2, float tolerance = 0.001f)
        {
            return Math.Abs(f1 - f2) < tolerance;
        }

        public static float RoundStep(this float t, float step)
        {
            return Mathf.RoundToInt(t / step) * step;
        }

        public static Dictionary<T, Y> InitEnumDictionary<T, Y>()
        {
            return Enum.GetValues(typeof(T)).Cast<T>().ToDictionary(x => x, x => Activator.CreateInstance<Y>());
        }

        public static List<T> TakeLast<T>(this List<T> source, int count, bool keepOrder = true)
        {
            var t = new List<T>();

            for (var i = 0; i < source.Count && i < count; i++)
                t.Add(source[source.Count - 1 - i]);

            if (keepOrder)
                t.Reverse();

            return t;
        }

        private static readonly string HashStrFormat = "x2";

        public static string ComputeHash(string filePath)
        {
            var hashMd5 = string.Empty;
            if (!File.Exists(filePath)) return hashMd5;

            using (var fs =
                new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                var calculator = MD5.Create();
                var buffer = calculator.ComputeHash(fs);
                calculator.Clear();

                var stringBuilder = new StringBuilder();
                for (var i = 0; i < buffer.Length; i++)
                    stringBuilder.Append(buffer[i].ToString(HashStrFormat));

                hashMd5 = stringBuilder.ToString();
            }

            return hashMd5;
        }

        public static string ComputeHash(byte[] b)
        {
            var sb = new StringBuilder();
            var source = MD5.Create().ComputeHash(b);
            foreach (var t in source)
                sb.Append(t.ToString(HashStrFormat));

            return sb.ToString();
        }


        public static void Loop(Action action, int count)
        {
            for (var i = 0; i < count; i++)
                action();
        }

        public static void LoopEnum<T>(Action<T> action)
        {
            foreach (var t in Enum.GetValues(typeof(T)))
                action((T) t);
        }

        public static void LoopEnum<T>(Action<T, int, int> action)
        {
            var arr = Enum.GetValues(typeof(T));
            var length = arr.Length;
            for (var i = 0; i < length; i++)
            {
                action((T) arr.GetValue(i), i, length);
            }
        }

        public static string ToText(this byte[] data)
        {
            if (data != null && data.Length > 0)
                return Encoding.UTF8.GetString(data);

            return "";
        }

        public static float PercentByIndex(this ICollection collection, int index)
        {
            return (float) index / (collection.Count - 1);
        }
    }
}