using UnityEngine;

namespace GPCommon
{
    public static class GizmosUtils
    {
        public static void DrawBox(Vector2 position, Vector2 s)
        {
            var size = s / 2;

            var upperLeft = new Vector2(position.x - size.x, position.y + size.y);
            var upperRight = new Vector2(position.x + size.x, position.y + size.y);
            var lowerRight = new Vector2(position.x + size.x, position.y - size.y);
            var lowerLeft = new Vector2(position.x - size.x, position.y - size.y);

            UnityEngine.Debug.DrawLine(upperLeft, upperRight);
            UnityEngine.Debug.DrawLine(upperRight, lowerRight);
            UnityEngine.Debug.DrawLine(lowerRight, lowerLeft);
            UnityEngine.Debug.DrawLine(lowerLeft, upperLeft);
        }

        public static void DrawArrow(Vector3 pos, Vector3 direction, float arrowHeadLength = 0.25f,
            float arrowHeadAngle = 20.0f)
        {
            Gizmos.DrawRay(pos, direction);
            DrawArrowEnd(pos, direction, Gizmos.color, arrowHeadLength, arrowHeadAngle);
        }

        public static void DrawArrow(Vector3 pos, Vector3 direction, Color color, float arrowHeadLength = 0.25f,
            float arrowHeadAngle = 20.0f)
        {
            Gizmos.DrawRay(pos, direction);
            DrawArrowEnd(pos, direction, color, arrowHeadLength, arrowHeadAngle);
        }

        private static void DrawArrowEnd(Vector3 pos, Vector3 direction, Color color,
            float arrowHeadLength = 0.25f, float arrowHeadAngle = 20.0f)
        {
            var right = Quaternion.LookRotation(direction) * Quaternion.Euler(arrowHeadAngle, 0, 0) * Vector3.back;
            var left = Quaternion.LookRotation(direction) * Quaternion.Euler(-arrowHeadAngle, 0, 0) * Vector3.back;
            var up = Quaternion.LookRotation(direction) * Quaternion.Euler(0, arrowHeadAngle, 0) * Vector3.back;
            var down = Quaternion.LookRotation(direction) * Quaternion.Euler(0, -arrowHeadAngle, 0) * Vector3.back;


            Gizmos.color = color;
            Gizmos.DrawRay(pos + direction, right * arrowHeadLength);
            Gizmos.DrawRay(pos + direction, left * arrowHeadLength);
            Gizmos.DrawRay(pos + direction, up * arrowHeadLength);
            Gizmos.DrawRay(pos + direction, down * arrowHeadLength);
        }
    }
}