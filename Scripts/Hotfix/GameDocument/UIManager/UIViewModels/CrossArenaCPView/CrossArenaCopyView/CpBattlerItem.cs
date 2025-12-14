/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 18:03:42
* 文件名：CpBattlerItem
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
    /// 
    /// </summary>
    public class CpBattlerItem : UIControllerBase, IUIPool<CpCopyPoint>
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("petIcon")]
        public CImage petIcon;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("Button")]
        public SimpleRaycast Button_SimpleRaycast;
        [UIFieldInit("ChoesIt")]
        public CImage ChoesIt;
        [UIFieldInit("FighttingMark")]
        public CImage FighttingMark;
        [UIFieldInit("Finsh")]
        public UnityEngine.GameObject Finsh;
        [UIFieldInit("OutLine")]
        public CImage OutLine;
        [UIFieldInit("CpBattlerItem")]
        public ButtonEx CpBattlerItem_ButtonEx;
        [UIFieldInit("CpBattlerItem")]
        public SimpleRaycast CpBattlerItem_SimpleRaycast;
        [UIFieldInit("target")]
        public CImage target;
        [UIFieldInit("CopyStarItem")]
        public UnityEngine.UI.HorizontalLayoutGroup CopyStarItem_HorizontalLayoutGroup;
        [UIFieldInit("CopyStarItem")]
        public UnityEngine.UI.ContentSizeFitter CopyStarItem_ContentSizeFitter;
        [UIFieldInit("CopyStarItem")]
        public ETHotfix.CopyStarItem CopyStarItem_CopyStarItem;



        List<ReadyFightPetInfo> readyFights = new List<ReadyFightPetInfo>();
        CpCopyFloor m_floor;
        bool canClick = false;

        CrossArenaCPManager manager;
        public CpCopyPoint Data { get => m_data; }
        CpCopyPoint m_data;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            Button_ButtonEx.onClick.Add(OnPetClick);
        }

        private void ShowReadyFightView(SC_QueryPointMonster s)
        {
            readyFights.Clear();
            foreach (var item in s.Pets)
            {
                PetDisplay petDisplay = new PetDisplay(item.PetId, item.PetLv, item.Rarity);
                readyFights.Add(new ReadyFightPetInfo(petDisplay, BattleSubTypeEnum.BsteLtcpTeam, -1));
            }
            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetDataBase(BattleSubTypeEnum.BsteLtcpTeam, readyFights, null, string.Empty, GameDocument.Instance.StrLib[608], 0, s.Ability, m_data.PointId.ToString());

        }

        private void SetCanClick()
        {
            var self = manager.SelfCopyPlayer;
            int selfFloor = manager.SelfLastPassFloor;
            if (selfFloor == m_floor.Floor - 1)
            {
                canClick = true;
                var find = manager.CopyPlayers.FirstOrDefault(s => s.PassPoint.Contains(m_data.PointId));
                if (find != null)
                {//已经打过的点不能再打
                    canClick = false;
                }
            }
            else
            {
                canClick = false;
            }
            CpBattlerItem_ButtonEx.interactable = canClick;
            if (!canClick)
            {
                if (self.PassPoint.Contains(m_data.PointId))//已通过不变灰
                {
                    target.gameObject.RecoveryInChildren();
                }
                else
                {
                    target.gameObject.SetUIGrayInChildren();
                }
            }
            else
            {

                target.gameObject.RecoveryInChildren();
            }
        }

        private void OnPetClick()
        {
            if (canClick)
            {
                if (!string.IsNullOrEmpty(m_data.FightingPlayerIdx))
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[80028]);
                }
                else
                {
                    if (manager.SelfCopyPlayer.State != CpCopyPlayerState.CcpsSurvive)
                    {
                        GameDocument.Instance.CrossArenaCPManager.TryShowReviveMsgBox();
                    }
                    else
                    {
                        GameDocument.Instance.CrossArenaCPManager.ReqCS_QueryPointMonster(m_data.PointId, ShowReadyFightView);
                    }
                }
            }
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

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.CopyFloorUpdateAction -= CrossArenaCPManager_CopyFloorUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.PassPointAction -= CrossArenaCPManager_PassPointAction;
        }



        private void CrossArenaCPManager_PassPointAction(int obj)
        {
            var floor = manager.GetFloorByPointId(obj);
            if (floor + 1 == m_floor.Floor)
                RefreshView();
        }


        private void RefreshView()
        {
            FighttingMark.gameObject.SetActive(!string.IsNullOrEmpty(m_data.FightingPlayerIdx));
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
                    OutLine.gameObject.SetActive(player.State != CpCopyPlayerState.CcpsSurvive);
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
                if (player == null)
                {
                    Debug.LogError($"not find playerid {m_data.FightingPlayerIdx} 服务器数据异常");
                }
                PlayerHeadItem.Show();
                PlayerHeadItem.SetInfo(player.BorderId, player.Header, 0, player.PlayerIdx);
                OutLine.gameObject.SetActive(player.IsLeave);
            }
            switch (m_data.Event)
            {
                case CpFunctionEvent.CfeNull:
                    break;
                case CpFunctionEvent.CfeBattle:
                    {
                        var diffcultyCfg = manager.GetDifficultyConfig(m_data.Difficult);
                        petIcon.SetSprite(diffcultyCfg.icon);
                    }
                    break;
                case CpFunctionEvent.CfeRandom:
                    petIcon.SetSprite(UISpriteLoader.UIBase._wenhao);
                    break;
                default:
                    var cfg = GameDocument.Instance.CrossArenaCPManager.GetEventCfg((int)m_data.Event);
                    if (cfg != null)
                    {
                        petIcon.SetSprite(cfg.icon);
                    }
                    break;
            }
            CopyStarItem_CopyStarItem.SetStar(manager.BattleRewardStar[m_data.Difficult]);
            SetCanClick();
        }

        public void PoolSetData(CpCopyPoint data)
        {
            m_data = data;
            if (m_floor != null)
                RefreshView();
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
            PlayerHeadItem.Hide();
            Finsh.gameObject.SetActive(false);
        }
    }
}