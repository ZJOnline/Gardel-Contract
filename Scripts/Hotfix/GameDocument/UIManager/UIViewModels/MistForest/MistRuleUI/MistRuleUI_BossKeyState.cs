using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_BossKeyState : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("ClickBtn")]
        public Button ClickBtn;
        [UIFieldInit("bossremain_Text")]
        public Text bossremain_Text;
        [UIFieldInit("remainBg")]
        public GameObject remainBg;
        [UIFieldInit("BossOutAndNotLooted")]
        public GameObject BossOutAndNotLooted;
        [UIFieldInit("BossOutAndLooted")]
        public GameObject BossOutAndLooted;
        [UIFieldInit("KeyRemain")]
        public Image KeyRemain;

        GPCommon.Timer bossRemainTimer;

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClickBossKey);
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnBossKeyStateChanged, UpdateBossRemainTimeUI);
        }

        protected override void OnHide()
        {
            bossRemainTimer?.TryKill();
            bossRemainTimer = null;
            EventManager.UnRegist(EventId.OnBossKeyStateChanged, UpdateBossRemainTimeUI);
        }

        private void OnClickBossKey()
        {
            if (MistBattleEnvironment.Instance != null)
            {
                if (MistBattleEnvironment.Instance.BossKeyState == 0)
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[2329]);
                else if (MistBattleEnvironment.Instance.BossKeyState == 1)
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[2330]);
                else if (MistBattleEnvironment.Instance.BossKeyState == 2)
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[2597]);
            }
        }

        private void UpdateBossRemainTimeUI()
        {
            if (gameObject == null)
            {
                if (bossRemainTimer != null)
                {
                    bossRemainTimer.TryKill();
                    bossRemainTimer = null;
                }
                return;
            }

            if (GameDocument.Instance.MistBattleManager.MistEnv != null)
            {
                var bossState = GameDocument.Instance.MistBattleManager.MistEnv.BossKeyState;

                bossremain_Text.gameObject.SetActiveEx(bossState == 0 || bossState == 2);
                remainBg.gameObject.SetActiveEx(bossState == 0 || bossState == 2);
                BossOutAndNotLooted.SetActiveEx(bossState == 1);
                BossOutAndLooted.SetActiveEx(bossState == 2);

                switch (bossState)
                {
                    case 0: KeyRemain.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_boss_yishiqu); break;
                    case 1: KeyRemain.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_boss); break;
                    case 2: KeyRemain.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_boss_yishiqu); break;
                }

                if (bossremain_Text.gameObject.activeSelf && bossRemainTimer == null)
                {
                    Action updateAction = () =>
                    {
                        if (bossremain_Text == null) return;
                        if (GameDocument.Instance.MistBattleManager.MistEnv == null) return;

                        var remainTime = GameDocument.Instance.MistBattleManager.MistEnv.BossKeyReleativeTime;
                        var ts = TimeSpan.FromSeconds(remainTime);
                        bossremain_Text.text = string.Format("{0}:{1:00}:{2:00}", ts.Hours, ts.Minutes, ts.Seconds);
                    };
                    updateAction.Invoke();
                    bossRemainTimer = GPCommon.Timer.EndlessRepeat(1, updateAction);
                }
                else if (!bossremain_Text.gameObject.activeSelf)
                {
                    bossRemainTimer?.TryKill();
                    bossRemainTimer = null;
                }

            }
        }

        public void Refresh()
        {
            UpdateBossRemainTimeUI();
        }
    }
}
