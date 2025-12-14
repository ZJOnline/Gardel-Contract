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
    public class CPPlayerInvitationListItem : UIControllerBase, ILoopListItem<CpFriendPlayer>
    {
        [UIFieldInit("Lvl")]
        public UnityEngine.UI.Text Lvl;
        [UIFieldInit("Name")]
        public TextEx Name;
        [UIFieldInit("invitationBtn")]
        public CImage invitationBtn_Image;
        [UIFieldInit("invitationBtn")]
        public ButtonEx invitationBtn_ButtonEx;
        [UIFieldInit("online")]
        public UnityEngine.GameObject online;
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("offline")]
        public UnityEngine.UI.Text offline;
        [UIFieldInit("invitationBtnText")]
        public GameClass.UI.LocalizationText invitationBtnText;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;



        CpFriendPlayer m_data;
        protected override void OnAwake()
        {
            invitationBtn_ButtonEx.onClick.Add(OnInvitation);
        }

        private void OnInvitation()
        {
            GameDocument.Instance.CrossArenaCPManager.ReqCS_InvitePlayerJoinTeam(m_data.PlayerIdx);
        }

        private void UpdateBtnText()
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

        public void SetData(CpFriendPlayer data)
        {
            m_data = data;
            PlayerHeadItem.SetInfo(data.BorderId, data.HeadId, 0, data.PlayerIdx);
            Name.text = data.PlayerName;
            Lvl.text = CommonTools.GetLvlString(data.PlayerLevel);
            if (data.OfflineTime > 0)
            {
                offline.gameObject.SetActive(true);
                online.gameObject.SetActive(false);
                //var offlineTime = (long)CommonTools.CurrentTimestamp - data.OfflineTime;
                offline.text = string.Format(GameDocument.Instance.StrLib[80018], TimeSpan.FromMilliseconds(data.OfflineTime).ToAutoDHMS());

            }
            else
            {
                offline.gameObject.SetActive(false);
                online.gameObject.SetActive(true);
            }
            BattlePower_Text.text = data.Ability.ToKMString();
            //if (data.Robot)
            //{
            //    invitationBtnText.text = GameDocument.Instance.StrLib[80027];
            //}
            //else
            //{
            //    invitationBtnText.text = GameDocument.Instance.StrLib[80006];
            //}
            UpdateBtnText();

        }
    }
}