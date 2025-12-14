/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 17:37:50
* 文件名：CopyPlayerItem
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
    /// 副本玩家
    /// </summary>
    public class CopyPlayerItem : UIControllerBase, IUIPool<CpCopyPlayer>
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("FloorCount")]
        public UnityEngine.UI.Text FloorCount;
        [UIFieldInit("name")]
        public UnityEngine.UI.Text name;
        [UIFieldInit("outLine")]
        public CImage outLine;
        [UIFieldInit("CopyStarItem")]
        public UnityEngine.UI.HorizontalLayoutGroup CopyStarItem_HorizontalLayoutGroup;
        [UIFieldInit("CopyStarItem")]
        public UnityEngine.UI.ContentSizeFitter CopyStarItem_ContentSizeFitter;
        [UIFieldInit("CopyStarItem")]
        public ETHotfix.CopyStarItem CopyStarItem_CopyStarItem;
        [UIFieldInit("battleFail")]
        public CImage battleFail;
        [UIFieldInit("reviveAble")]
        public CImage reviveAble;
        [UIFieldInit("outGame")]
        public CImage outGame;
        [UIFieldInit("CopyPlayerItem")]
        public ButtonEx CopyPlayerItem_ButtonEx;
        [UIFieldInit("CopyPlayerItem")]
        public SimpleRaycast CopyPlayerItem_SimpleRaycast;
        [UIFieldInit("reviveTime")]
        public UnityEngine.UI.Text reviveTime;



        CpCopyPlayer m_data;
        protected override void OnAwake()
        {
            CopyPlayerItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.CrossArenaCPManager.TryShowReviveMsgBox();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.CopyPlayerUpdateAction += CrossArenaCPManager_CopyPlayerUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.CopyOnlineAction += CrossArenaCPManager_CopyOnlineAction;
            GameDocument.Instance.CrossArenaCPManager.PlayerUpdateAction += CrossArenaCPManager_PlayerUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.ReviveTimesUpdateAction += CrossArenaCPManager_ReviveTimesUpdateAction; ;

        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.CopyPlayerUpdateAction -= CrossArenaCPManager_CopyPlayerUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.CopyOnlineAction -= CrossArenaCPManager_CopyOnlineAction;
            GameDocument.Instance.CrossArenaCPManager.PlayerUpdateAction -= CrossArenaCPManager_PlayerUpdateAction;
            GameDocument.Instance.CrossArenaCPManager.ReviveTimesUpdateAction -= CrossArenaCPManager_ReviveTimesUpdateAction; ;
        }


        private void CrossArenaCPManager_PlayerUpdateAction(SC_UpdatePlayerState obj)
        {
            if (obj.PlayerIdx == m_data.PlayerIdx)
                RefreshView();
        }

        private void CrossArenaCPManager_CopyOnlineAction(string playerIdx)
        {
            if (playerIdx == m_data.PlayerIdx)
                RefreshView();
        }

        private void CrossArenaCPManager_CopyPlayerUpdateAction(CpCopyPlayer obj)
        {
            if (obj.PlayerIdx == m_data.PlayerIdx)
                RefreshView();
        }


        private void CrossArenaCPManager_ReviveTimesUpdateAction(string obj)
        {
            if (obj == m_data.PlayerIdx)
                RefreshReviveTime();
        }
        private void RefreshView()
        {

            outLine.gameObject.SetActive(m_data.IsLeave);
            FloorCount.text = string.Format(GameDocument.Instance.StrLib[3030], m_data.PassPoint.Count);
            CopyStarItem_CopyStarItem.SetStar(m_data.StarScore);
            name.text = m_data.PlayerName;
            switch (m_data.State)
            {
                case CpCopyPlayerState.CcpsNull:
                    break;
                case CpCopyPlayerState.CcpsSurvive:
                    outLine.gameObject.SetActive(false);
                    battleFail.gameObject.SetActive(false);
                    reviveAble.gameObject.SetActive(false);
                    outGame.gameObject.SetActive(false);
                    break;
                case CpCopyPlayerState.CcpsFail:
                    outLine.gameObject.SetActive(false);
                    battleFail.gameObject.SetActive(true);
                    reviveAble.gameObject.SetActive(false);
                    outGame.gameObject.SetActive(false);
                    break;
                case CpCopyPlayerState.CcpsOut:
                    outLine.gameObject.SetActive(false);
                    battleFail.gameObject.SetActive(false);
                    reviveAble.gameObject.SetActive(false);
                    outGame.gameObject.SetActive(true);

                    break;
                case CpCopyPlayerState.CcpsReviveAble:
                    outLine.gameObject.SetActive(false);
                    battleFail.gameObject.SetActive(false);
                    reviveAble.gameObject.SetActive(true);
                    outGame.gameObject.SetActive(false);
                    break;
                default:
                    break;
            }
            bool canClick = m_data.PlayerIdx == GameDocument.Instance.PlayerManager.PlayerId
                            && (m_data.State == CpCopyPlayerState.CcpsReviveAble || m_data.State == CpCopyPlayerState.CcpsFail);
            CopyPlayerItem_ButtonEx.interactable = canClick;
            if (canClick)
            {
                PlayerHeadItem.SetInfo(m_data.BorderId, m_data.Header, 0, m_data.PlayerIdx, OnHeadClick);
            }
            else
            {
                PlayerHeadItem.SetInfo(m_data.BorderId, m_data.Header, 0, m_data.PlayerIdx);
            }
            RefreshReviveTime();
        }
        void RefreshReviveTime()
        {
            reviveTime.text = string.Format(GameDocument.Instance.StrLib[1820024], m_data.ReviveTimes, m_data.LimitReviveTimes);
        }
        void OnHeadClick(string str)
        {
            OnClick();
        }
        public void PoolSetData(CpCopyPlayer data)
        {
            m_data = data;
            RefreshView();
        }
    }
}