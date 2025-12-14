using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class PatrolLine : UIControllerBase
    {
        [UIFieldInit("points")]
        private List<PatrolPointItem> points;
        private List<PatrolPointItem> reversePoints = new List<PatrolPointItem>();
        private float minimumZoneError = 3f;
        /// <summary>
        /// 斜线点的位置
        /// </summary>
        private float[] obliquePointPos = new float[] { -5f, -5f };
        /// <summary>
        /// 直线点的位置
        /// </summary>
        private float[] straightPointPos = new float[] { 1f, 1.5f };
        protected override void OnAwake()
        {
            reversePoints.Add(points[1]);
            reversePoints.Add(points[0]);
        }
        public void SetDir(Vector3 dirVector)
        {
            RectTransform rect = (gameObject.transform as RectTransform);
            float weight = rect.sizeDelta.x;
            float angle = gameObject.transform.localEulerAngles.z;
            if (IsStraightLine())
            {
                if (angle < 180)
                {
                    points[0].gameObject.transform.localPosition = new Vector3(weight / 2 - ((points[0].gameObject.transform as RectTransform).sizeDelta.x / 2 + straightPointPos[0]), 0, 0);
                    points[1].gameObject.transform.localPosition = new Vector3(weight / 2 + ((points[1].gameObject.transform as RectTransform).sizeDelta.x / 2 + straightPointPos[0]), 0, 0);
                }
                else
                {
                    points[0].gameObject.transform.localPosition = new Vector3(weight / 2 - ((points[0].gameObject.transform as RectTransform).sizeDelta.x / 2 + straightPointPos[1]), 0, 0);
                    points[1].gameObject.transform.localPosition = new Vector3(weight / 2 + ((points[1].gameObject.transform as RectTransform).sizeDelta.x / 2 + straightPointPos[1]), 0, 0);
                }
            }
            else
            {
                if (angle < 180)
                {
                    points[0].gameObject.transform.localPosition = new Vector3(weight / 2 - ((points[0].gameObject.transform as RectTransform).sizeDelta.x / 2 + obliquePointPos[0]), 0, 0);
                    points[1].gameObject.transform.localPosition = new Vector3(weight / 2 + ((points[1].gameObject.transform as RectTransform).sizeDelta.x / 2 + obliquePointPos[0]), 0, 0);
                }
                else
                {
                    points[0].gameObject.transform.localPosition = new Vector3(weight / 2 - ((points[0].gameObject.transform as RectTransform).sizeDelta.x / 2 + obliquePointPos[1]), 0, 0);
                    points[1].gameObject.transform.localPosition = new Vector3(weight / 2 + ((points[1].gameObject.transform as RectTransform).sizeDelta.x / 2 + obliquePointPos[1]), 0, 0);
                }
            }


            if (points[0].gameObject.transform.position.y > points[1].gameObject.transform.position.y)
            {
                points[0].gameObject.transform.SetAsFirstSibling();
            }
            else
            {
                points[1].gameObject.transform.SetAsFirstSibling();
            }
            points[0].gameObject.transform.eulerAngles = Vector3.zero;
            points[1].gameObject.transform.eulerAngles = Vector3.zero;
        }
        public List<PatrolPointItem> GetPoints(Vector2 dir)
        {
            float angle = GetAngle(dir);
            if (angle <= minimumZoneError)
            {
                return points;
            }
            return reversePoints;
        }
        public float GetAngle(Vector2 dir)
        {

            Vector3 rotationDir = gameObject.transform.localRotation * Vector3.right;
            return Vector3.Angle(rotationDir, dir);
        }
        /// <summary>
        /// 是否是水平直线
        /// </summary>
        /// <returns></returns>
        public bool IsStraightLine()
        {
            return gameObject.transform.localEulerAngles.z <= minimumZoneError || Mathf.Abs(gameObject.transform.localEulerAngles.z - 180) <= minimumZoneError;
        }
        public void HidePoints() {
            foreach(PatrolPointItem patrolPoint in points) {
                patrolPoint.Hide();
            }
        }
    }
}