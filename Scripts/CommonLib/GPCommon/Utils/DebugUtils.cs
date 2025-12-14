using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace GPCommon
{
    public class PropertyStr
    {
        private readonly string _content;

        public PropertyStr(string name, object value)
        {
            _content = Build(name, value);
        }

        private PropertyStr(string content)
        {
            _content = content;
        }

        public PropertyStr And(string name, object value)
        {
            return new PropertyStr($"{_content}\n{Build(name, value)}");
        }

        private string Build(string name, object value)
        {
            return $"{name} = {value}";
        }

        public override string ToString()
        {
            return _content;
        }

        public static implicit operator string(PropertyStr input)
        {
            return input.ToString();
        }
    }

    public static class DebugUtils
    {
        public static string ThreadingInfo() =>
            $"Managed:{System.Threading.Thread.CurrentThread.ManagedThreadId}, Native:{AppDomain.GetCurrentThreadId()}";

        /// <summary>
        /// Designed to assist programmers to calculate the runtime performance of a piece of code.
        /// return milli sec
        /// </summary>
        public static long TimeMeasure(Action doSomething)
        {
            var start = Stopwatch.GetTimestamp();
            doSomething();
            var end = Stopwatch.GetTimestamp();
            var span = end - start; // C# ticks, 1 ticks = 100 nano sec
            return span / 10000; // ticks => milli sec
        }

        public static void Log(params object[] objects)
        {
            UnityEngine.Debug.Log(string.Join(", ", objects.Select(x => x.ToString()).ToList()));
        }

        public static string ToDebuggingStr(this IEnumerable enumerable, string separator = ", ")
        {
            var list = new List<string>();
            foreach (var o in enumerable)
            {
                list.Add(o.ToString());
            }

            return $"[{string.Join(separator, list)}]";
        }

        public static string ToDebuggingStr(this IDictionary enumerable)
        {
            var strList = new List<string>();

            foreach (DictionaryEntry item in enumerable)
                strList.Add($"{item.Key}:{item.Value}");

            return $"[{string.Join(", ", strList.ToArray())}]";
        }

        public static void DrawRect(Vector2 pA, Vector2 pB, Color lineColor)
        {
            var pointA = pA;
            var pointB = new Vector2(pB.x, pA.y);
            var pointC = pB;
            var pointD = new Vector2(pA.x, pB.y);

            UnityEngine.Debug.DrawLine(pointA, pointB, lineColor);
            UnityEngine.Debug.DrawLine(pointB, pointC, lineColor);
            UnityEngine.Debug.DrawLine(pointC, pointD, lineColor);
            UnityEngine.Debug.DrawLine(pointD, pointA, lineColor);
        }

        public static void DrawArrow(Vector3 pos, Vector3 direction, Color color, float arrowHeadLength = 0.25f,
            float arrowHeadAngle = 20.0f)
        {
            UnityEngine.Debug.DrawRay(pos, direction);

            var right = Quaternion.LookRotation(direction) * Quaternion.Euler(arrowHeadAngle, 0, 0) * Vector3.back;
            var left = Quaternion.LookRotation(direction) * Quaternion.Euler(-arrowHeadAngle, 0, 0) * Vector3.back;
            var up = Quaternion.LookRotation(direction) * Quaternion.Euler(0, arrowHeadAngle, 0) * Vector3.back;
            var down = Quaternion.LookRotation(direction) * Quaternion.Euler(0, -arrowHeadAngle, 0) * Vector3.back;

            UnityEngine.Debug.DrawRay(pos + direction, right * arrowHeadLength, color);
            UnityEngine.Debug.DrawRay(pos + direction, left * arrowHeadLength, color);
            UnityEngine.Debug.DrawRay(pos + direction, up * arrowHeadLength, color);
            UnityEngine.Debug.DrawRay(pos + direction, down * arrowHeadLength, color);
        }
    }
}