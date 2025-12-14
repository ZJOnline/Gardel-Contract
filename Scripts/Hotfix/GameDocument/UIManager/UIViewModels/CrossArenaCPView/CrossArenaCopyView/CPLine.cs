/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/29 14:26:30
* 文件名：CPLine
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class CPLine : UIControllerBase, IUIPool<LineData>
    {
        [UIFieldInit("Target")]
        public ETHotfix.UIControlPool Target_UIControlPool;
        [UIFieldInit("Target")]
        public UnityEngine.UI.HorizontalLayoutGroup Target_HorizontalLayoutGroup;

        List<CpLinePointData> list = new List<CpLinePointData>();
        List<CPLinePointItem> itemList = new List<CPLinePointItem>();
        public float minDistance = 15;
        public float cellSize = 44;
        LineData m_data;
        CrossArenaCPManager manager;

        public LineData Data { get => m_data; set => m_data = value; }

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
        }
        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.CrossArenaCopyStartShowLine, OnCrossArenaCopyStartShowLine);
        }

        private void OnCrossArenaCopyStartShowLine(object obj)
        {
            if (obj is int pointId)
            {
                if (Data.LineIndex == pointId)
                    PlayLineAniation();
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.CrossArenaCopyStartShowLine, OnCrossArenaCopyStartShowLine);
        }


        public void DrawLine(Vector3 startPos, Vector3 endPos, int index)
        {
            list.Clear();
            itemList.Clear();
            DrawLineUtils.DrawLineByPrefab(startPos, endPos, gameObject.transform.parent, gameObject);
            var localRotation = gameObject.transform.localEulerAngles;
            var localStartPos = gameObject.transform.InverseTransformPoint(startPos);
            var localEndPos = gameObject.transform.InverseTransformPoint(endPos);
            var distance = Vector3.Distance(localEndPos, localStartPos);
            var length = distance - Target_HorizontalLayoutGroup.padding.left - Target_HorizontalLayoutGroup.padding.right;
            int count = (int)Mathf.Max(1, length / (cellSize + minDistance));
            for (int i = 0; i < count; i++)
            {
                list.Add(new CpLinePointData() { eulerAngles = localRotation, Index = index });
            }
            Target_UIControlPool.UpdateList<CpLinePointData, CPLinePointItem>(list, (s) => itemList.Add(s));

        }

        public async void PlayLineAniation()
        {
            await PlayPointAnimation();
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
            {
                return;
            }
            if (Data.LineIndex > 0)//为负数为虚点
                EventManager.Dispatch(HotfixEventId.CrossArenaCopyDrawRealLineEnd, Data.LineIndex);
            if (Data.LineIndex > 0 && manager.GetCpPointByPointId(Data.LineIndex).Event != CpFunctionEvent.CfeBattle)
            { //通过事件点时需要两段线段，战斗到事件点，结束点
                if (manager.GetFloorByPointId(Data.LineIndex) == manager.AllFloors[manager.AllFloors.Count - 1].Floor)//最后一个线段不需要到结束点
                {
                    EventManager.Dispatch(HotfixEventId.CrossArenaCopyEndLineEnd, Data.LineIndex < 0 ? -Data.LineIndex : Data.LineIndex);
                }
                else
                {
                    EventManager.Dispatch(HotfixEventId.CrossArenaCopyStartShowLine, -Data.LineIndex);
                }

            }
            else
            {
                EventManager.Dispatch(HotfixEventId.CrossArenaCopyEndLineEnd, Data.LineIndex < 0 ? -Data.LineIndex : Data.LineIndex);
            }
        }

        public void PoolSetData(LineData data)
        {
            Data = data;
            DrawLine(data.StartPos, data.EndPos, data.Index);
        }
        public async ETTask PlayPointAnimation()
        {
            var count = itemList.Count;
            for (int i = 0; i < count; i++)
            {
                //if (i == count - 1)
                //{
                //    itemList[i].PlayShowAnimation();
                //}
                //else
                {
                    await itemList[i].PlayShowAnimation();
                }
                if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
                {
                    return;
                }
            }
        }
        /// <summary>
        /// 隐藏线，以备播放动画
        /// </summary>
        public void HideLine()
        {
            var count = itemList.Count;
            for (int i = 0; i < count; i++)
            {
                itemList[i].HidePoint();
            }
        }
    }
}