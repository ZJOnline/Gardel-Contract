/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:25:18
* 文件名：CPPlayerInvitationListItem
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
    /// 新擂台赛可邀请列表item
    /// </summary>
    public class CPPlayerInvitationItem : UIControllerBase, ILoopListItem<CPTeamPlayer>
    {
        [UIFieldInit("Name")]
        public TextEx Name;
        [UIFieldInit("invitationBtn")]
        public CImage invitationBtn_Image;
        [UIFieldInit("invitationBtn")]
        public ButtonEx invitationBtn_ButtonEx;
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("invitationBtnText")]
        public GameClass.UI.LocalizationText invitationBtnText;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;

        CPTeamPlayer m_data;
        protected override void OnAwake()
        {
            invitationBtn_ButtonEx.onClick.Add(OnInvitation);
        }
        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.InvitePlayerListUpdateAction += CrossArenaCPManager_InvitePlayerListUpdateAction;
        }

        private void CrossArenaCPManager_InvitePlayerListUpdateAction()
        {
            UpdateBtnText();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.InvitePlayerListUpdateAction -= CrossArenaCPManager_InvitePlayerListUpdateAction;
        }

        private void OnInvitation()
        {
            GameDocument.Instance.CrossArenaCPManager.ReqCS_InvitePlayerJoinTeam(m_data.PlayerIdx);
        }

        public void SetData(CPTeamPlayer data)
        {
            m_data = data;
            PlayerHeadItem.SetInfo(data.BorderId, data.Header, 0, data.PlayerIdx);
            Name.text = data.PlayerName;
            BattlePower_Text.text = data.Ability.ToKMString();
            UpdateBtnText();
        }
        private void UpdateBtnText()
        {
            if (GameDocument.Instance.CrossArenaCPManager.IsLeader)
            {
                if (GameDocument.Instance.CrossArenaCPManager.HasInviteCpPlayers.Contains(m_data.PlayerIdx))
                {
                    invitationBtn_ButtonEx.interactable = false;
                    invitationBtnText.text = GameDocument.Instance.StrLib[1820008];
                }
                else
                {
                    invitationBtn_ButtonEx.interactable = true;
                    invitationBtnText.text = GameDocument.Instance.StrLib[80006];
                }
            }
            else
            {
                invitationBtn_ButtonEx.interactable = false;
                invitationBtnText.text = GameDocument.Instance.StrLib[80006];
            }

        }
    }
}