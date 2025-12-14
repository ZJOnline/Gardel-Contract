using System;
using System.Collections.Generic;

namespace GPCommon
{
    public static class RandomUtils
    {
        public static bool RandomHit(float percent = 0.5f)
        {
            return UnityEngine.Random.Range(0f, 1f) < percent;
        }

        public static string RandomStr(int size)
        {
            var random = new Random((int) DateTime.Now.Ticks);

            var builder = new System.Text.StringBuilder();

            for (var i = 0; i < size; i++)
            {
                var ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }

            return builder.ToString();
        }

        public static int RandomInt(int min, int max)
        {
            var random = new Random((int) DateTime.Now.Ticks);
            return random.Next(min, max);
        }

        public static T RandomItem<T>(this List<T> list)
        {
            var i = UnityEngine.Random.Range(0, list.Count);

            // if (i < 0 || i >= list.Count)
            //     return default(T);

            return list[i];
        }

        public static List<T> RandomItems<T>(this List<T> list, int count)
        {
            var result = new List<T>();
            var t = new List<T>(list);

            for (var i = 0; i < count && t.Count > 0; i++)
            {
                var randomInt = UnityEngine.Random.Range(0, t.Count);
                result.Add(t[randomInt]);
                t.RemoveAt(randomInt);
            }

            return result;
        }
    }
}