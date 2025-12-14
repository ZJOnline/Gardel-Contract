using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;

namespace ETHotfix
{
    public class MistRuleUI_StateBar : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("lockedFlag_peace")]
        public UnityEngine.GameObject lockedFlag_peace;
        [UIFieldInit("lockedFlag_rob")]
        public UnityEngine.GameObject lockedFlag_rob;
        [UIFieldInit("lockedFlag_fight")]
        public UnityEngine.GameObject lockedFlag_fight;
        [UIFieldInit("btn_peace")]
        public UnityEngine.UI.Image btn_peace_Image;
        [UIFieldInit("btn_peace")]
        public ButtonEx btn_peace_ButtonEx;
        [UIFieldInit("btn_rob")]
        public UnityEngine.UI.Image btn_rob_Image;
        [UIFieldInit("btn_rob")]
        public ButtonEx btn_rob_ButtonEx;
        [UIFieldInit("btn_fight")]
        public UnityEngine.UI.Image btn_fight_Image;
        [UIFieldInit("btn_fight")]
        public ButtonEx btn_fight_ButtonEx;
        [UIFieldInit("peace_selectSign")]
        public UnityEngine.UI.Image peace_selectSign;
        [UIFieldInit("rob_selectSign")]
        public UnityEngine.UI.Image rob_selectSign;
        [UIFieldInit("fight_selectSign")]
        public UnityEngine.UI.Image fight_selectSign;
        [UIFieldInit("CD_peace")]
        public RemainTimeCounter cd_peace;
        [UIFieldInit("CD_rob")]
        public RemainTimeCounter cd_rob;
        [UIFieldInit("CD_fight")]
        public RemainTimeCounter cd_fight;
        [UIFieldInit("Gird")]
        public UnityEngine.UI.ContentSizeFitter Gird_ContentSizeFitter;
        [UIFieldInit("Gird")]
        public UnityEngine.UI.HorizontalLayoutGroup Gird_HorizontalLayoutGroup;
 


        private MistBattleManager m_battleManager => GameDocument.Instance.MistBattleManager;
        bool IsFightModeLocked =>
            m_battleManager.MistEnv.MapLevel > 0 &&
            m_battleManager.MistEnv.MapLevel < GameDocument.Instance.GameConfig.mistunlockpvplevel;

    
        protected override void OnAwake()
        {
            var girdRect = Gird_HorizontalLayoutGroup.transform as RectTransform;

            btn_fight_ButtonEx.onClick.Add(FightBtnClicked);
            btn_peace_ButtonEx.onClick.Add(PeaceBtnClicked);
            btn_rob_ButtonEx.onClick.Add(RobBtnClicked);

 
            lockedFlag_peace.SetActiveEx(false);
            lockedFlag_rob.SetActiveEx(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistLocalPlayerAttackModeChanged, OnLocalPlayerAttackModeChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistLocalPlayerAttackModeChanged, OnLocalPlayerAttackModeChanged);
        }

        private void OnLocalPlayerAttackModeChanged()
        {
            UpdateAttackModeUI(false);
         
        }

        public void UpdateAttackModeUI(bool onlyRefresh)
        {
            if (m_battleManager.MistEnv == null) return;
            if (m_battleManager.MistEnv.LocalPlayer == null) return;
 
            peace_selectSign.gameObject.SetActiveEx(false);
            rob_selectSign.gameObject.SetActiveEx(false);
            fight_selectSign.gameObject.SetActiveEx(false);

            //判断是否锁定对决按钮
            var level = m_battleManager.MistEnv.MapLevel;
            lockedFlag_fight.SetActiveEx(IsFightModeLocked);

            switch (m_battleManager.MistEnv.LocalPlayer.AttackMode)
            {
                case ETModel.Proto.MistAttackModeEnum.EamePeace:
                    peace_selectSign.gameObject.SetActiveEx(true);
                    if (!onlyRefresh)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2385]);
                        AudioManager.PlaySound(4);
                    }
                    break;
                case ETModel.Proto.MistAttackModeEnum.EamePlunder:
                    rob_selectSign.gameObject.SetActiveEx(true);
                    if (!onlyRefresh)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2386]);
                        AudioManager.PlaySound(54);
                    }
                    break;
                case ETModel.Proto.MistAttackModeEnum.EameAttack:
                    fight_selectSign.gameObject.SetActiveEx(true);
                    if (!onlyRefresh)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2387]);
                        AudioManager.PlaySound(55);
                    }
                    break;
            }

            _updateCD();
        }

        private void _updateCD()
        {
            var localPlayer = m_battleManager.MistEnv.LocalPlayer;

            cd_fight.gameObject.SetActiveEx(false);
            cd_peace.gameObject.SetActiveEx(false);
            cd_rob.gameObject.SetActiveEx(false);
            if (localPlayer != null && localPlayer.AttackMode == ETModel.Proto.MistAttackModeEnum.EameAttack && !localPlayer.EnableCancelAttack)
            {
                cd_peace.gameObject.SetActiveEx(true);
                cd_rob.gameObject.SetActiveEx(true);
                var cd = GameDocument.Instance.GameConfig.mistpkchangeinterval;
                cd_peace.StartCount(localPlayer.RemainCancelAttackCD, cd);
                cd_rob.StartCount(localPlayer.RemainCancelAttackCD, cd);
            }
        }

        private void RobBtnClicked()
        {
            if (m_battleManager == null) return;
            if (m_battleManager.MistEnv == null) return;
            if (m_battleManager.MistEnv.LocalPlayer == null) return;
            if (m_battleManager.MistEnv.LocalPlayer.BeWanted) return;

            m_battleManager.MistEnv.EventInvoker.RequestChangeAttackState(
                m_battleManager.MistEnv.LocalPlayer,
                ETModel.Proto.MistAttackModeEnum.EamePlunder);

        }

        private void PeaceBtnClicked()
        {
            if (m_battleManager == null) return;
            if (m_battleManager.MistEnv == null) return;
            if (m_battleManager.MistEnv.LocalPlayer == null) return;
            if (m_battleManager.MistEnv.LocalPlayer.BeWanted) return;


            m_battleManager.MistEnv.EventInvoker.RequestChangeAttackState(
                m_battleManager.MistEnv.LocalPlayer,
                ETModel.Proto.MistAttackModeEnum.EamePeace);
        }

        private void FightBtnClicked()
        {
            if (m_battleManager == null) return;
            if (m_battleManager.MistEnv == null) return;
            if (m_battleManager.MistEnv.LocalPlayer == null) return;

            if (IsFightModeLocked)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[3472], GameDocument.Instance.GameConfig.mistunlockpvplevel));
                return;
            }

            MessageBox.Invoke(GameDocument.Instance.StrLib[3669],
                GameDocument.Instance.StrLib[3935],
                MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                (flag) =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        m_battleManager.MistEnv.EventInvoker.RequestChangeAttackState(
                            m_battleManager.MistEnv.LocalPlayer,
                            ETModel.Proto.MistAttackModeEnum.EameAttack);
                    }
                });
        }

        public void Refresh()
        {
            UpdateAttackModeUI(true);
        }
    }
}
