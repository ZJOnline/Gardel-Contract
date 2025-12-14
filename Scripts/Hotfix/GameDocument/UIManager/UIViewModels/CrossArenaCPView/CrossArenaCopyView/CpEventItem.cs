/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 18:01:02
* 文件名：CpEventItem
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
    /// 副本时间点
    /// </summary>
    public class CpEventItem : UIControllerBase, IUIPool<CpCopyPoint>
    {
        [UIFieldInit("Button")]
        public CImage Button_Image;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("eventICon")]
        public CImage eventICon;
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("Finsh")]
        public CImage Finsh;
        [UIFieldInit("OutLine")]
        public CImage OutLine;
        [UIFieldInit("target")]
        public CImage target;





        CpCopyFloor m_floor;

        CrossArenaCPManager manager;
        CpCopyPoint m_data;
        bool canClick;
        public CpCopyPoint Data { get => m_data; }
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            Button_ButtonEx.onClick.Add(OnPetClick);
        }


        private void OnPetClick()
        {
            GameDocument.Instance.CrossArenaCPManager.ReqCS_TriggerCpEvento(m_data.PointId);
        }
        bool CanChoes()
        {
            var self = manager.SelfCopyPlayer;
            if (manager.AllFloors.Count > self.PassPoint.Count && self.PassPoint.Count > 0)
            {
                int currentFloor = manager.SelfLastPassFloor;

                if ((currentFloor + 1) == m_floor.Floor)
                {
                    int currentIndex = m_floor.Points.FindIndexEx((s) => s.PointId == m_data.PointId);
                    int maxPassPoint = self.PassPoint.Max();
                    int lastIndex = manager.AllFloors[currentFloor - 1].Points.FindIndexEx((s) => s.PointId == maxPassPoint);
                    if (lastIndex == currentIndex)
                        return true;
                }
            }
            return false;
        }

        private void CrossArenaCPManager_CopyFloorUpdateAction(CpCopyFloor arg1, CpCopyPoint arg2)
        {
            if (arg2.PointId == m_data.PointId)
            {
                RefreshView();
            }
        }
        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.CopyFloorUpdateAction += CrossArenaCPManager_CopyFloorUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.PassPointAction += CrossArenaCPManager_PassPointAction;
        }

        private void CrossArenaCPManager_PassPointAction(int obj)
        {
            if (obj == m_data.PointId)//
                Button_ButtonEx.gameObject.SetActive(false);
            RefreshView();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.CopyFloorUpdateAction -= CrossArenaCPManager_CopyFloorUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.PassPointAction -= CrossArenaCPManager_PassPointAction;
        }
        void UpdateClick()
        {
            canClick = CanChoes();
            if (canClick)
            {
                target.gameObject.RecoveryInChildren();
            }
            else
            {
                var self = manager.SelfCopyPlayer;
                if (self.PassPoint.Contains(m_data.PointId))//已通过不变灰
                {
                    target.gameObject.RecoveryInChildren();
                }
                else
                {
                    target.gameObject.SetUIGrayInChildren();
                }
            }
            Button_ButtonEx.gameObject.SetActive(canClick);
        }
        private void RefreshView()
        {
            if (string.IsNullOrEmpty(m_data.FightingPlayerIdx))
            {
                CpCopyPlayer player = null;
                bool isFinsh = false;
                foreach (CpCopyPlayer it in GameDocument.Instance.CrossArenaCPManager.CopyPlayers)
                {

                    if (it.PassPoint.count > 0 && (it.PassPoint.Last() == m_data.PointId))
                    {
                        player = it;
                    }

                    foreach (var point in it.PassPoint)
                    {
                        if (point == m_data.PointId)
                        {
                            isFinsh = true;
                            break;
                        }
                    }
                }
                if (player != null)
                {
                    PlayerHeadItem.Show();
                    PlayerHeadItem.SetInfo(player.BorderId, player.Header, 0, player.PlayerIdx);
                    OutLine.gameObject.SetActive(player.IsLeave);
                }
                else
                {
                    PlayerHeadItem.Hide();
                }
                Finsh.gameObject.SetActive(isFinsh);

            }
            else
            {
                CpCopyPlayer player = GameDocument.Instance.CrossArenaCPManager.FindCopyPlayer(m_data.FightingPlayerIdx);
                PlayerHeadItem.Show();
                PlayerHeadItem.SetInfo(player.BorderId, player.Header, 0, player.PlayerIdx);
            }

            switch (m_data.Event)
            {
                case CpFunctionEvent.CfeNull:
                    break;
                case CpFunctionEvent.CfeBattle:
                    break;
                case CpFunctionEvent.CfeRandom:
                    eventICon.SetSprite(UISpriteLoader.UIBase._wenhao);
                    break;
                default:
                    var cfg = GameDocument.Instance.CrossArenaCPManager.GetEventCfg((int)m_data.Event);
                    if (cfg != null)
                    {
                        eventICon.SetSprite(cfg.icon);
                    }
                    break;
            }
            UpdateClick();
        }

        public void PoolSetData(CpCopyPoint data)
        {
            m_data = data;
        }
        public void SetFloorData(CpCopyFloor floor)
        {
            m_floor = floor;
            RefreshView();
        }
        /// <summary>
        /// 设置为未被通过，由于需要做动画
        /// </summary>
        public void SetNotPass()
        {
            eventICon.SetSprite(UISpriteLoader.UIBase._wenhao);
            PlayerHeadItem.Hide();
            Finsh.gameObject.SetActive(false);
            Button_ButtonEx.gameObject.SetActive(false);
        }
    }
}