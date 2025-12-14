using UnityEngine;

namespace GameClass
{
    public struct CornerPoint
    {
        /// <summary>
        /// Create corner point from specified camera
        /// </summary>
        public static CornerPoint GetCameraCorner(Camera camera)
        {
            Vector3[] corners = new Vector3[4];
            Transform tx = camera.transform;
            float distance = Mathf.Abs(camera.transform.position.z);
            float halfFOV = (camera.fieldOfView * 0.5f) * Mathf.Deg2Rad;
            float aspect = camera.aspect;

            float height = distance * Mathf.Tan(halfFOV);
            float width = height * aspect;

            // UpperLeft
            corners[0] = tx.position - (tx.right * width);
            corners[0] += tx.up * height;
            corners[0] += tx.forward * distance;

            // UpperRight
            corners[1] = tx.position + (tx.right * width);
            corners[1] += tx.up * height;
            corners[1] += tx.forward * distance;

            // LowerLeft
            corners[2] = tx.position - (tx.right * width);
            corners[2] -= tx.up * height;
            corners[2] += tx.forward * distance;

            // LowerRight
            corners[3] = tx.position + (tx.right * width);
            corners[3] -= tx.up * height;
            corners[3] += tx.forward * distance;

            var cornerPoint = new CornerPoint();
            cornerPoint.Parse(corners);

            return cornerPoint;
        }

        public float Width
        {
            get
            {
                return UpperRight.x - UpperLeft.x;
            }
        }

        public float Height
        {
            get
            {
                return UpperLeft.y - LowerLeft.y;
            }
        }

        public Vector3 UpperLeft { get; set; }
        public Vector3 UpperRight { get; set; }
        public Vector3 LowerLeft { get; set; }
        public Vector3 LowerRight { get; set; }

        public bool IsNaN
        {
            get
            {
                if (
                    float.IsNaN(UpperLeft.x) ||
                    float.IsNaN(UpperLeft.y) ||
                    float.IsNaN(UpperLeft.z) ||
                    float.IsNaN(UpperRight.x) ||
                    float.IsNaN(UpperRight.y) ||
                    float.IsNaN(UpperRight.z) ||
                    float.IsNaN(LowerLeft.x) ||
                    float.IsNaN(LowerLeft.y) ||
                    float.IsNaN(LowerLeft.z) ||
                    float.IsNaN(LowerRight.x) ||
                    float.IsNaN(LowerRight.y) ||
                    float.IsNaN(LowerRight.z)
                    )
                {
                    return true;
                }

                return false;
            }
        }

        public void GizmoDraw(Color c)
        {
            Gizmos.color = c;
            Gizmos.DrawLine(UpperLeft, UpperRight);
            Gizmos.DrawLine(UpperRight, LowerRight);
            Gizmos.DrawLine(LowerRight, LowerLeft);
            Gizmos.DrawLine(LowerLeft, UpperLeft);
        }

        public void Parse(Vector3[] source)
        {
            if (source.Length < 4)
                throw new System.Exception("CornerPoint Parse::source.Length < 4");

            UpperLeft = source[0];
            UpperRight = source[1];
            LowerLeft = source[2];
            LowerRight = source[3];
        }

        public Vector3[] ToArray()
        {
            Vector3[] corners = new Vector3[4];
            corners[0] = UpperLeft;
            corners[1] = UpperRight;
            corners[2] = LowerLeft;
            corners[3] = LowerRight;

            return corners;
        }
    }
}
