using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPCommon
{
    public static class TransfUtils
    {
        public class QuadraticBezierCurve
        {
            private readonly Vector3 _from;
            private readonly Vector3 _to;
            private readonly Vector3 _bezierPos;
            private readonly float _angle;

            public QuadraticBezierCurve(Vector3 from, Vector3 to, float height)
            {
                _from = from;
                _to = to;

                _bezierPos = Vector3.Lerp(_from, _to, 0.5f);
                _bezierPos.y += Vector3.Distance(_from, _to) * height;

                _angle = Vector3.Angle(_to - _from, _bezierPos - _from);
            }

            public Vector3 EvaluatePos(float t)
            {
                var t2 = 1 - t;
                var r = t2 * t2 * _from + 2 * t2 * t * _bezierPos + t * t * _to;
                return r;
            }

            public float EvaluateAngle(float t)
            {
                return Mathf.Lerp(-_angle, _angle, t);
            }
        }

        public static void LookAtDirection(this Transform transform, Vector3 direction)
        {
            transform.LookAt(transform.position + direction);
        }

        public static float LinearStep(this float from, float to, float step)
        {
            var num = to - from;
            var move = Mathf.Min(Mathf.Abs(num), step) * Mathf.Sign(num);

            return from + move;
        }

        public static float SmoothStep(this float from, float to, float standStep, float standDistance, float minStepRatio = 0.01f)
        {
            var num = to - from;
            var step = Mathf.Max(minStepRatio, Mathf.Abs(num) / standDistance) * standStep;
            var move = Mathf.Min(Mathf.Abs(num), step) * Mathf.Sign(num);

            return from + move;
        }

        public static float DegreesStep(this float from, float to, float step)
        {
            var num = from.AngleOffset(to);

            var move = Mathf.Min(Mathf.Abs(num), step) * Mathf.Sign(num);

            return from + move;
        }

        public static float DegreesStepRatio(this float from, float to, float ratio)
        {
            var num = from.AngleOffset(to);

            var move = num * ratio;

            return from + move;
        }

        public static float DegreesStepSmoothly(this float from, float to, float standStep, float standDistance,
            float minStepRatio = 0.01f)
        {
            var num = from.AngleOffset(to);
            var step = Mathf.Max(minStepRatio, Mathf.Abs(num) / standDistance) * standStep;
            var move = Mathf.Min(Mathf.Abs(num), step) * Mathf.Sign(num);

            return from + move;
        }

        public static float AngleOffset(this float from, float to)
        {
            var num = Mathf.Repeat(to - from, 360f);
            if (num > 180.0)
                num -= 360f;

            return num;
        }

        public static float AngleDistance(this float from, float to)
        {
            return Mathf.Abs(from.AngleOffset(to));
        }

        public static Vector3 Step(this Vector3 from, Vector3 to, float step)
        {
            if (Vector3.Distance(from, to) < step)
                return to;

            var dir = (to - from).normalized;

            return from + dir * step;
        }

        public static Vector3 StepSmoothly(this Vector3 from, Vector3 to, float standStep, float standDistance,
            float minStepRatio = 0.1f)
        {
            var distance = Vector3.Distance(from, to);
            var step = Mathf.Max(minStepRatio, distance / standDistance) * standStep;

            if (distance < step)
                return to;

            var dir = (to - from).normalized;

            return from + dir * step;
        }

        public static float SimpleDistance(this Vector3 a, Vector3 b)
        {
            return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) + Mathf.Abs(a.z - b.z);
        }

        public static float SimpleMagnitude(this Vector3 a)
        {
            return Mathf.Abs(a.x) + Mathf.Abs(a.y) + Mathf.Abs(a.z);
        }

        public static Matrix4x4 CreateOthoProjectionMatrix(Vector3 dir)
        {
            var n = dir.normalized;

            var m = new Matrix4x4(
                new Vector4(1f - (n.x * n.x), -n.x * n.y, -n.x * n.z, 0f),
                new Vector4(-n.x * n.y, 1f - (n.y * n.y), -n.y * n.z, 0f),
                new Vector4(-n.x * n.z, -n.z * n.y, 1f - (n.z * n.z), 0f),
                new Vector4(0f, 0f, 0f, 1f));

            return m;
        }

        public static float DirToAngle(this Vector3 v)
        {
            return Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
        }

        public static Vector3 AngleToDir(this float angle)
        {
            return angle.ToQuaterY(true) * Vector3.forward;
        }

        // NormalDir is the dir of angle 0
        public static float GetCurWorldScreenAngle(Vector3 normalDir)
        {
            var f = Camera.main.WorldToScreenPoint(Vector3.zero);
            var to = Camera.main.WorldToScreenPoint(normalDir);
            return (to - f).DirToAngle();
        }

        #region Quaternion

        private const int BakeCount = 361; // For 0 -> 360 index

        private static Quaternion[] _bakedQuaterX;
        private static Quaternion[] _bakedQuaterY;
        private static Quaternion[] _bakedQuaterZ;

        public static void BakeAllQuaterion()
        {
            BakeQuaterX();
            BakeQuaterY();
            BakeQuaterZ();
        }

        public static void BakeQuaterX()
        {
            if (_bakedQuaterX != null) return;

            _bakedQuaterX = new Quaternion[BakeCount];
            for (var i = 0; i < BakeCount; i++)
            {
                _bakedQuaterX[i] = Quaternion.Euler(i, 0f, 0f);
            }
        }

        public static void BakeQuaterY()
        {
            if (_bakedQuaterY != null) return;

            _bakedQuaterY = new Quaternion[BakeCount];
            for (var i = 0; i < BakeCount; i++)
            {
                _bakedQuaterY[i] = Quaternion.Euler(0f, i, 0f);
            }
        }

        public static void BakeQuaterZ()
        {
            if (_bakedQuaterZ != null) return;

            _bakedQuaterZ = new Quaternion[BakeCount];
            for (var i = 0; i < BakeCount; i++)
            {
                _bakedQuaterZ[i] = Quaternion.Euler(0f, 0f, i);
            }
        }

        public static Quaternion ToQuaterX(this float degress, bool fromCache)
        {
            if (fromCache && _bakedQuaterX != null)
            {
                var degressInt = Mathf.RoundToInt(Mathf.Repeat(degress, 360f));
                return _bakedQuaterX[degressInt];
            }

            return Quaternion.Euler(degress, 0f, 0f);
        }

        public static Quaternion ToQuaterY(this float degress, bool fromCache)
        {
            if (fromCache && _bakedQuaterY != null)
            {
                var degressInt = Mathf.RoundToInt(Mathf.Repeat(degress, 360f));
                return _bakedQuaterY[degressInt];
            }

            return Quaternion.Euler(0f, degress, 0f);
        }

        public static Quaternion ToQuaterZ(this float degress, bool fromCache)
        {
            if (fromCache && _bakedQuaterZ != null)
            {
                var degressInt = Mathf.RoundToInt(Mathf.Repeat(degress, 360f));
                return _bakedQuaterZ[degressInt];
            }

            return Quaternion.Euler(0f, 0f, degress);
        }

        #endregion
    }
}