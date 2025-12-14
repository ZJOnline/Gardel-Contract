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
    public interface IPoint
    {
        /// <summary>
        /// 显示的积分
        /// </summary>
        int Point { get; }
    }
    public struct UIPoint : IPoint
    {
        public int Point { get; private set; }
        public UIPoint(int point) {
            Point = point;
        }
    }

    public partial class PointAndProgressPanel : UIControllerBase
    {
        [UIFieldInit("currentPoint")]
        public GameClass.UI.LocalizationText currentPoint;
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider_Slider;
        [UIFieldInit("Points")]
        public ETHotfix.UIControlPool Points;

        /// <summary>
        /// 0 按照分数等距布局 1 表示根据提供的点等距布局
        /// </summary>
        [UISerializable]
        public int Type;
        [UISerializable]
        private float progressOffset = -0.02f;

        public float sliderWidth;
        float pivotX;
        public int maxPoint;
        List<IPoint> PointDatas = new List<IPoint>();

        public int PointValue;
        protected override void OnAwake()
        {
            RectTransform rectTransform = Points.gameObject.transform as RectTransform;
            if (rectTransform != null)
            {
                sliderWidth = rectTransform.rect.width;
                pivotX = rectTransform.pivot.x;
            }
        }



        public void InitAwards<TData, TControl>(int currentPoint, List<TData> list, Action<TControl> action = null) where TData : IPoint where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            if (list == null || list.Count == 0)
            {
                Debug.LogError("传入的数据不能为空");
                return;
            }
            maxPoint = list[list.Count - 1].Point;
            PointDatas.Clear();
            foreach (var it in list)
            {
                PointDatas.Add(it);
            }
            Points.UpdateList<TData, TControl>(list, action);
            switch (Type)
            {
                case 0:
                    NormalLayout<TData, TControl>(list, currentPoint);
                    break;
                case 1:
                    EquidistantDataLayout<TData, TControl>(list, currentPoint);
                    break;
            }
        }


        public void SetProgress(int point)
        {
            PointValue = point;
            if (this.currentPoint != null)
            {
                currentPoint.text = point.ToString();
            }
            switch (Type)
            {
                case 0:
                    NormalSetProgress(point);
                    break;
                case 1:
                    EquidistantDataSetProgress(point);
                    break;

            }
        }
        public void UpdateView<TData, TControl>(int point, List<TData> list) where TData : IPoint where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            Points.UpdateList<TData, TControl>(list);
            SetProgress(point);
        }
        #region 等距分数方式布局（正常情况的布局）
        /// <summary>
        /// 等距点布局
        /// </summary>
        /// <param name="list"></param>
        /// <param name="currentPoint"></param>
        /// <param name=""></param>
        private void NormalLayout<TData, TControl>(List<TData> list, int currentPoint) where TData : IPoint where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            float value = 0;
            if (list[list.Count - 1].Point == 0)
            {
                Debug.LogError("最后个数据分数不能为0");
            }
            else
            {
                value = sliderWidth / list[list.Count - 1].Point;
            }
            int i = 0;
            Points.Forech<TControl>((s) =>
            {
                s.gameObject.transform.localPosition = new Vector3(value * list[i].Point - sliderWidth * pivotX, 0);
                i++;
            });
            SetProgress(currentPoint);
        }

        private void NormalSetProgress(int currentPoint)
        {
            if (maxPoint == 0)
            {
                progressSlider_Slider.value = 1;
                return;
            }
            progressSlider_Slider.value = currentPoint / (float)maxPoint + progressOffset;
        }

        #endregion

        #region 等距数据点方式布局（给定的数据点等距）
        /// <summary>
        /// 等距点布局
        /// </summary>
        /// <param name="list"></param>
        /// <param name="current"></param>
        /// <param name=""></param>
        private void EquidistantDataLayout<TData, TControl>(List<TData> list, int current) where TData : IPoint where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            int space = (int)(sliderWidth / list.Count);
            int i = 1;
            Points.Forech<TControl>((s) =>
            {
                s.gameObject.transform.localPosition = new Vector3(space * i - sliderWidth * pivotX, 0);
                i++;
            });
            SetProgress(current);
        }

        private void EquidistantDataSetProgress(int currentPoint)
        {
            if (PointDatas.Count == 0)
            {
                Debug.LogError("没有点");
                return;
            }
            int sectionLeft = -1;
            int sectionRight = 0;
            if (currentPoint > PointDatas[PointDatas.Count - 1].Point)
            {
                sectionLeft = PointDatas.Count - 1;
            }
            else
            {
                if (currentPoint <= PointDatas[0].Point)
                {
                    sectionLeft = -1;
                    sectionRight = 0;
                }
                else
                {
                    int i = 0;
                    for (; i < PointDatas.Count; i++)
                    {
                        if (currentPoint <= PointDatas[i].Point)
                        {
                            break;
                        }
                    }
                    sectionLeft = i - 1;
                    sectionRight = i;
                }
            }
            if (sectionLeft >= PointDatas.Count - 1)
            {
                progressSlider_Slider.value = 1;
            }
            else
            {
                float leftValue = 0;
                float rightValue = 0;
                int leftPoint = 0;
                int rightPoint = 0;
                if (sectionLeft == -1)
                {
                    leftValue = 0;
                    rightValue = (float)1 / PointDatas.Count;
                    leftPoint = 0;
                    rightPoint = PointDatas[0].Point;
                }
                else
                {
                    int startIndex = 0;
                    if (PointDatas[0].Point != 0)
                    {
                        startIndex = 1;
                    }
                    leftValue = (sectionLeft + startIndex) / (float)PointDatas.Count;
                    rightValue = (sectionRight + startIndex) / (float)PointDatas.Count;
                    leftPoint = PointDatas[sectionLeft].Point;
                    rightPoint = PointDatas[sectionRight].Point;
                }


                float value = ((currentPoint - leftPoint) / (float)(rightPoint - leftPoint)) * (rightValue - leftValue) + leftValue;
                progressSlider_Slider.value = value + progressOffset;
            }
        }

        #endregion
    }
}