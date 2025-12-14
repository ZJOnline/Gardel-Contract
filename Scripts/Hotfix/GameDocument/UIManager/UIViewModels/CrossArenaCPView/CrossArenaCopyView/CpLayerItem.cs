/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 17:48:50
* 文件名：CpLayerItem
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
using GameClass.UI;
namespace ETHotfix
{

    /// <summary>
    /// 副本楼层
    /// </summary>
    public class CpLayerItem : UIControllerBase, ILoopListItem<CPLayerData>, IUILateUpdator
    {
        [UIFieldInit("CpBattlerLayer")]
        public ETHotfix.CpBattlerLayer CpBattlerLayer_CpBattlerLayer;
        [UIFieldInit("CpBattlerLayer")]
        public UnityEngine.UI.LayoutElement CpBattlerLayer_LayoutElement;
        [UIFieldInit("CpEventLayer")]
        public ETHotfix.CpEventLayer CpEventLayer_CpEventLayer;
        [UIFieldInit("CpEventLayer")]
        public UnityEngine.UI.LayoutElement CpEventLayer_LayoutElement;
        [UIFieldInit("EndPoint")]
        public UnityEngine.UI.LayoutElement EndPoint;
        [UIFieldInit("Line_BattleToEvent")]
        public ETHotfix.UIControlPool Line_BattleToEvent_UIControlPool;
        [UIFieldInit("Line_BattleToEvent")]
        public UnityEngine.UI.LayoutElement Line_BattleToEvent_LayoutElement;
        [UIFieldInit("Line_EventToEnd")]
        public ETHotfix.UIControlPool Line_EventToEnd_UIControlPool;
        [UIFieldInit("Line_EventToEnd")]
        public UnityEngine.UI.LayoutElement Line_EventToEnd_LayoutElement;
        [UIFieldInit("Line_StartToBattle")]
        public ETHotfix.UIControlPool Line_StartToBattle_UIControlPool;
        [UIFieldInit("Line_StartToBattle")]
        public UnityEngine.UI.LayoutElement Line_StartToBattle_LayoutElement;
        [UIFieldInit("StartPoint")]
        public UnityEngine.UI.LayoutElement StartPoint;



        public float smallHeight = 720;
        public float bigHeight = 720;



        int m_BattleIndex;
        int m_EventIndex;
        int m_NextIndex;
        /// <summary>
        /// 已经通过的事件点索引 key value 点的索引 玩家索引 
        /// </summary>
        Dictionary<int, int> m_EventPassPointIndexDic = new Dictionary<int, int>();
        /// <summary>
        /// 已经通过的战斗点索引 key value 点的索引 玩家索引 
        /// </summary>
        Dictionary<int, int> m_BattlePassPointIndexDic = new Dictionary<int, int>();
        /// <summary>
        /// 下一层楼的 已经事件点索引 key value 点的索引 玩家索引 
        /// </summary>
        Dictionary<int, int> m_NextBattlePassPointIndexDic = new Dictionary<int, int>();
        CrossArenaCPManager manager;
        List<LineData> StartToBattleLines = new List<LineData>();
        List<LineData> BattleToEventLines = new List<LineData>();
        List<LineData> EventToEndpointLines = new List<LineData>();
        CPLayerData m_data;


        RectTransform rectTransform;
        protected override void OnAwake()
        {
            rectTransform = gameObject.transform as RectTransform;
            manager = GameDocument.Instance.CrossArenaCPManager;
            m_data.battleLayerIndex = -1;
        }

        protected override void OnShow()
        {
            manager.PassPointAction += Manager_PassPointAction;
            //EventManager.Regist(HotfixEventId.CrossArenaCopyDrawOneLineEnd, OnCrossArenaCopyDrawOneLineEnd);
            EventManager.Regist(HotfixEventId.CrossArenaCopyRefreshPoint, OnCrossArenaCopyRefreshPoint);
            EventManager.Regist(HotfixEventId.PreCrossArenaCopyStartShowLine, OnPreCrossArenaCopyStartShowLine);

        }

        protected override void OnHide()
        {
            m_data.battleLayerIndex = -1;
            manager.PassPointAction -= Manager_PassPointAction;
            //EventManager.UnRegist(HotfixEventId.CrossArenaCopyDrawOneLineEnd, OnCrossArenaCopyDrawOneLineEnd);
            EventManager.UnRegist(HotfixEventId.CrossArenaCopyRefreshPoint, OnCrossArenaCopyRefreshPoint);
            EventManager.UnRegist(HotfixEventId.PreCrossArenaCopyStartShowLine, OnPreCrossArenaCopyStartShowLine);
        }


        private void OnPreCrossArenaCopyStartShowLine(object obj)
        {
            if (obj is int lineIndex)
            {
                if (IfPointInLayer(lineIndex))
                {
                    SetView();
                }
            }
        }
        /// <summary>
        /// 该点是否在该楼层里（包含战斗楼层和事件楼层）
        /// </summary>
        /// <param name="pointId"></param>
        /// <returns></returns>
        private bool IfPointInLayer(int pointId)
        {
            var floor = manager.GetFloorByPointId(pointId);
            return IfFloorInLayer(floor);
        }
        private bool IfFloorInLayer(int floor)
        {
            return (m_BattleIndex >= 0 && floor == manager.AllFloors[m_BattleIndex].Floor ||
            m_EventIndex >= 0 && floor == manager.AllFloors[m_EventIndex].Floor);
        }

        private void Manager_PassPointAction(int pointId)
        {
            if (IfPointInLayer(pointId))
                SetView();
        }

        private void SetViewNotDrawLine()
        {
            CpBattlerLayer_CpBattlerLayer.SetData(m_data.battleLayerIndex);
            CpEventLayer_CpEventLayer.SetData(m_data.eventLayerIndex);
        }

        private void InitData()
        {
            m_BattleIndex = m_data.battleLayerIndex;
            m_EventIndex = m_data.eventLayerIndex;

            m_NextIndex = m_data.eventLayerIndex + 1;
        }

        private async void SetView()
        {

            InitData();

            if (manager.AllFloors.Count <= m_NextIndex)
            { //一层楼的索引，不能大于总楼层
                m_NextIndex = -1;
            }
            SetViewNotDrawLine();
            //await 0.02f;//等待ui布局后划线
            //DrawLine();//不需要连线
        }

        public void SetData(CPLayerData data)
        {
            m_data = data;
            SetView();
        }


        private void OnCrossArenaCopyRefreshPoint(object obj)
        {
            if (obj is int lineIndex)
            {
                if (IfPointInLayer(lineIndex))
                {
                    SetViewNotDrawLine();
                }
            }
        }


        private void FindPassLayer(int index, Dictionary<int, int> dic)
        {
            var floor = GameDocument.Instance.CrossArenaCPManager.AllFloors[index];
            if (floor.Floor > 0)
            {
                for (int i = 0; i < floor.Points.Count; i++)
                {
                    var point = floor.Points[i];
                    var playerIndex = manager.CopyPlayers.FindIndexEx(s => s.PassPoint.Contains(point.PointId));
                    if (playerIndex >= 0)
                    {
                        dic.Add(i, playerIndex);
                    }
                }
            }
        }


        void DrawLine()
        {
            m_EventPassPointIndexDic.Clear();
            m_BattlePassPointIndexDic.Clear();
            m_NextBattlePassPointIndexDic.Clear();

            StartToBattleLines.Clear();
            BattleToEventLines.Clear();
            EventToEndpointLines.Clear();
            if (GameDocument.Instance.CrossArenaCPManager.AllFloors.Count > m_BattleIndex)
            {
                FindPassLayer(m_BattleIndex, m_BattlePassPointIndexDic);
            }
            if (GameDocument.Instance.CrossArenaCPManager.AllFloors.Count > m_EventIndex)
            {
                FindPassLayer(m_EventIndex, m_EventPassPointIndexDic);
            }
            if (m_NextIndex >= 0 && GameDocument.Instance.CrossArenaCPManager.AllFloors.Count > m_NextIndex)
            {
                FindPassLayer(m_EventIndex, m_NextBattlePassPointIndexDic);
            }
            bool lastStartEnable = StartPoint.gameObject.activeSelf;
            bool lastEndEnable = EndPoint.gameObject.activeSelf;
            bool currentStartEnable = m_BattleIndex > 0;
            bool currentEndEnable = m_EventIndex < manager.AllFloors.Count - 1;
            foreach (var item in m_BattlePassPointIndexDic)
            {
                var lineData = new LineData();
                lineData.StartPos = StartPoint.transform.position;
                lineData.EndPos = CpBattlerLayer_CpBattlerLayer.GetPointPos(item.Key);
                lineData.Index = item.Value;
                ///这里LineIndex存放的是终点战斗点的pointId
                lineData.LineIndex = GameDocument.Instance.CrossArenaCPManager.AllFloors[m_BattleIndex].Points[item.Key].PointId;
                StartToBattleLines.Add(lineData);
            }
            foreach (var item in m_EventPassPointIndexDic)
            {
                var lineData = new LineData();
                lineData.StartPos = CpBattlerLayer_CpBattlerLayer.GetPointPos(item.Key);
                lineData.EndPos = CpEventLayer_CpEventLayer.GetPointPos(item.Key);
                ///这里LineIndex存放的是终点事件的pointId
                lineData.Index = item.Value;
                lineData.LineIndex = GameDocument.Instance.CrossArenaCPManager.AllFloors[m_EventIndex].Points[item.Key].PointId;
                BattleToEventLines.Add(lineData);
            }
            foreach (var item in m_NextBattlePassPointIndexDic)
            {
                var lineData = new LineData();
                lineData.StartPos = CpEventLayer_CpEventLayer.GetPointPos(item.Key);
                var localPos = new Vector3(0, rectTransform.sizeDelta.y, 0);
                lineData.EndPos = StartPoint.transform.TransformPoint(localPos);
                lineData.Index = item.Value;
                ///这里LineIndex存放的是起点事件的pointId的相反数
                lineData.LineIndex = -GameDocument.Instance.CrossArenaCPManager.AllFloors[m_EventIndex].Points[item.Key].PointId;
                EventToEndpointLines.Add(lineData);
            }

            Line_StartToBattle_UIControlPool.UpdateList<LineData, CPLine>(StartToBattleLines, (s) =>
            {
                if (s.Data.LineIndex == GameDocument.Instance.CrossArenaCPManager.LastPassPointId)
                {
                    s.HideLine();
                }

            });
            Line_BattleToEvent_UIControlPool.UpdateList<LineData, CPLine>(BattleToEventLines, (s) =>
            {
                if (s.Data.LineIndex == GameDocument.Instance.CrossArenaCPManager.LastPassPointId)
                {
                    s.HideLine();
                }

            });
            Line_EventToEnd_UIControlPool.UpdateList<LineData, CPLine>(EventToEndpointLines, (s) =>
            {
                if (-s.Data.LineIndex == GameDocument.Instance.CrossArenaCPManager.LastPassPointId)
                {
                    s.HideLine();
                }
            });
        }
        public void OnLateUpdate()
        {
            //if (Input.GetKeyDown(KeyCode.A))
            //{
            //    DrawLine();
            //}
        }
    }
}