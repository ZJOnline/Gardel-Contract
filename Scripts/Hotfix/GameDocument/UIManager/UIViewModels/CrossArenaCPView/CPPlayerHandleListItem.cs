/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:22:08
* 文件名：CPPlayerHandleListItem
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
    ///  新擂台赛组队处理组队申请和组队邀请列表Item
    /// </summary>
    public class CPPlayerHandleListItem : UIControllerBase, ILoopListItem<InviteCpPlayer>
    {
        [UIFieldInit("Lvl")]
        public UnityEngine.UI.Text Lvl;
        [UIFieldInit("noBtn")]
        public CImage noBtn_Image;
        [UIFieldInit("noBtn")]
        public ButtonEx noBtn_ButtonEx;
        [UIFieldInit("yesBtn")]
        public CImage yesBtn_Image;
        [UIFieldInit("yesBtn")]
        public ButtonEx yesBtn_ButtonEx;
        [UIFieldInit("Name")]
        public TextEx Name;
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;


        InviteCpPlayer m_data;
        CPPlayerHandleListView.ViewType m_viewType;
        protected override void OnAwake()
        {
            noBtn_ButtonEx.onClick.Add(OnNo);
            yesBtn_ButtonEx.onClick.Add(OnYes);
        }

        private void ReqReply(bool isAgree)
        {
            switch (m_viewType)
            {
                case CPPlayerHandleListView.ViewType.Apply:
                    GameDocument.Instance.CrossArenaCPManager.ReqCS_ReplyJoinTeamRequest(m_data.PlayerIdx, isAgree);
                    break;
                case CPPlayerHandleListView.ViewType.Invitation:
                    GameDocument.Instance.CrossArenaCPManager.ReqCS_ReplyCpInvite(m_data.PlayerIdx, isAgree);
                    break;
            }
        }

        private void OnYes()
        {
            ReqReply(true);
        }

        private void OnNo()
        {
            ReqReply(false);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        internal void SetType(CPPlayerHandleListView.ViewType viewType)
        {
            m_viewType = viewType;
        }

        public void SetData(InviteCpPlayer data)
        {
            m_data = data;
            PlayerHeadItem.SetInfo(data.BorderId, data.Header, 0, data.PlayerIdx);
            Name.text = data.PlayerName;
            Lvl.text = CommonTools.GetLvlString(data.PlayerLevel);
            BattlePower_Text.text = data.Ability.ToKMString();
            switch (m_viewType)
            {
                case CPPlayerHandleListView.ViewType.Apply:
                    noBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.CrossArenaCPManager.IsLeader); ;
                    yesBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.CrossArenaCPManager.IsLeader);
                    break;
                case CPPlayerHandleListView.ViewType.Invitation:
                    noBtn_ButtonEx.gameObject.SetActive(true); ;
                    yesBtn_ButtonEx.gameObject.SetActive(true);
                    break;
            }
        }
    }
}