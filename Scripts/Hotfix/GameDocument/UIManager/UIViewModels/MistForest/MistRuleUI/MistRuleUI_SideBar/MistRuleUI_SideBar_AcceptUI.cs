using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel.Proto;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_AcceptUI : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("visualRoot")]
        public RectTransform theVisualRoot;
        [UIFieldInit("Name")]
        public Text MessageSenderName;
        [UIFieldInit("Btn_Refuse")]
        public Button RefuseButton;
        [UIFieldInit("Btn_Accept")]
        public Button AcceptButton;
        [UIFieldInit("Text")]
        public Text Title;

        protected override void OnAwake()
        {
            RefuseButton.onClick.Add(OnClickRefuse);
            AcceptButton.onClick.Add(OnClickAccept);
        }

        protected override void OnShow()
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv == null) return;

            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.OnReceiveNewJoinTeamRequest += UpdateUI;
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.OnReceivedJoinTeamInvation += UpdateUI;
        }

        public void OnUpdate()
        {
            var env = GameDocument.Instance.MistBattleManager.MistEnv;
            if (env == null) return;


            if (m_isOpen)
            {
                if (env.IsInTeam &&
                    env.ReceivedJoinTeamRequest.Count == 0)
                    SwitchClose();
                else if (!env.IsInTeam &&
                    env.ReceivedJoinTeamInvition.Count == 0)
                    SwitchClose();
            }
            else
            {
                if (env.IsInTeam &&
                    env.ReceivedJoinTeamRequest.Count > 0)
                    SwitchOpen();
                else if (!env.IsInTeam &&
                    env.ReceivedJoinTeamInvition.Count > 0)
                    SwitchOpen();
            }
        }

        protected override void OnHide()
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.OnReceiveNewJoinTeamRequest -= UpdateUI;
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.OnReceivedJoinTeamInvation -= UpdateUI;
            }
        }

        private bool m_isOpen = false;
        private TweenerCore<Vector2, Vector2, VectorOptions> ani;

        public SC_ApplyToMistTeamRet CurrentRequestInfo { get; private set; }
        public SC_InviteJoinMistTeamRet CurrentInvationInfo { get; private set; }

        private void SwitchOpen()
        {
            m_isOpen = true;

            ani?.Kill();
            ani = null;

            ani = ILDotween.To(
                () => theVisualRoot.anchoredPosition,
                (x) => theVisualRoot.anchoredPosition = x,
                Vector2.zero,
                0.2f).SetEase(Ease.InOutQuint);

            UpdateUI();
        }

        private void SwitchClose()
        {
            m_isOpen = false;

            ani?.Kill();
            ani = null;

            ani = ILDotween.To(
                () => theVisualRoot.anchoredPosition,
                (x) => theVisualRoot.anchoredPosition = x,
                new Vector2(theVisualRoot.rect.width, 0),
                0.2f).SetEase(Ease.InOutQuint);
        }

        private void UpdateUI()
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam &&
                GameDocument.Instance.MistBattleManager.MistEnv.ReceivedJoinTeamRequest.Count > 0)
            {
                CurrentInvationInfo = null;
                CurrentRequestInfo = GameDocument.Instance.MistBattleManager.MistEnv.ReceivedJoinTeamRequest.Peek();
                MessageSenderName.text = GameDocument.Instance.MistBattleManager.GetPlayerInfo(CurrentRequestInfo.ApplicantId).PlayerName;
                Title.text = GameDocument.Instance.StrLib[2084];
            }
            else if (!GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam &&
                GameDocument.Instance.MistBattleManager.MistEnv.ReceivedJoinTeamInvition.Count > 0)
            {
                CurrentRequestInfo = null;
                CurrentInvationInfo = GameDocument.Instance.MistBattleManager.MistEnv.ReceivedJoinTeamInvition.Peek();
                MessageSenderName.text = GameDocument.Instance.MistBattleManager.GetPlayerInfo(CurrentInvationInfo.InviterId).PlayerName;
                Title.text = GameDocument.Instance.StrLib[2081];

                AudioManager.PlaySound(62);
            }
        }


        private void OnClickAccept()
        {
            if (CurrentRequestInfo != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.AcceptJoinTeam(CurrentRequestInfo);
            }
            else if (CurrentInvationInfo != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.AcceptJoinTeamInvation(CurrentInvationInfo);
            }
            UpdateUI();
        }

        private void OnClickRefuse()
        {
            if (CurrentRequestInfo != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.RefuseJoinTeam(CurrentRequestInfo);
            }
            else if (CurrentInvationInfo != null)
            {
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.RefuseJoinTeamInvation(CurrentInvationInfo);
            }
            UpdateUI();
        }
    }
}
