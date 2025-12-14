using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using ETModel.Proto;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_PlayerItem : UIControllerBase, IUIUpdator, ILoopListItem<BattlePlayerInfo>
    {
        [UIFieldInit("SendInvite")]
        public Button SendInviteButton;
        [UIFieldInit("ValueText")]
        public Text BattleValue;
        [UIFieldInit("Name")]
        public Text Name;
        [UIFieldInit("MateSign")]
        public GameObject MateSign;

        private BattlePlayerInfo m_dataContext;

        protected override void OnAwake()
        {
            SendInviteButton.onClick.Add(OnClickInviteButton);
        }

        protected override void OnShow()
        {
            SendInviteButton.interactable = true;
            EventManager.Regist(HotfixEventId.OnOtherPlayerRefuseJoinTeam, OnOtherPlayerRefuseJoinTeam);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnOtherPlayerRefuseJoinTeam, OnOtherPlayerRefuseJoinTeam);
        }

        private void OnOtherPlayerRefuseJoinTeam(object targetPlayerId_Obj)
        {
            if (targetPlayerId_Obj is string targetPlayerId)
            {
                if (!SendInviteButton.interactable && m_dataContext.IsValid && m_dataContext.PlayerId.ToString() == targetPlayerId)
                {
                    SendInviteButton.interactable = true;
                }
            }
        }

        public void OnUpdate()
        {
            if (m_dataContext != null)
            {
                var isTeammate = GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.IsTeamMate(m_dataContext.PlayerId);
                if (isTeammate)
                {
                    MateSign.SetActive(isTeammate);
                    SendInviteButton.gameObject.SetActive(!isTeammate);
                }
                else
                {
                    MateSign.SetActive(false);
                    SendInviteButton.gameObject.SetActive(m_dataContext.TeamId == 0);
                }
            }
        }

        private void OnClickInviteButton()
        {
            SendInviteButton.interactable = false;
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.SendInviteJoinTeam(m_dataContext);
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[3654]);
        }

        public async void SetData(BattlePlayerInfo data)
        {
            m_dataContext = data;
            if (m_dataContext != null && !m_dataContext.IsValid)
            {
                while (!m_dataContext.IsValid) await Awaiters.EndOfFrame;
            }
            Name.text = data.PlayerName;
            BattleValue.text = data.BattleValue.ToString();

            SendInviteButton.interactable = true;
        }
    }
}
