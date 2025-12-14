using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_EliteState : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("root")]
        public CImage root;
        [UIFieldInit("ClickBtn")]
        public SimpleRaycast ClickBtn_SimpleRaycast;
        [UIFieldInit("ClickBtn")]
        public ButtonEx ClickBtn_ButtonEx;
        [UIFieldInit("remainBg")]
        public CImage remainBg;
        [UIFieldInit("remainTxt")]
        public UnityEngine.UI.Text remainTxt_Text;
        [UIFieldInit("remainTxt")]
        public UnityEngine.UI.ContentSizeFitter remainTxt_ContentSizeFitter;
        [UIFieldInit("remainTxt")]
        public UnityEngine.UI.Outline remainTxt_Outline;

        GPCommon.Timer _RemainTimer;
        public void Refresh()
        {
            UpdateRemainTimeUI();
        }

        protected override void OnAwake()
        {
            ClickBtn_ButtonEx.onClick.Add(() =>
            {
                var eliteMonster = MistBattleEnvironment.Instance.EliteMonsterUnit;
                if (eliteMonster != null)
                {
                    EventManager.Dispatch(HotfixEventId.MistShowPosEliteEffect);
                    var config = MistBattleEnvironment.GetUnitImageConfig(ETModel.Proto.MistUnitTypeEnum.MutEliteMonster, MistBattleEnvironment.Instance.EliteMonsterUnit.ImageId);
                    if (MistBattleEnvironment.Instance.EliteMonsterUnit.LifeState == ETModel.Proto.LifeStateEnum.LseDead && config != null)
                    {
                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[782121], eliteMonster.ColorName));
                    }
                    else
                    {
                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[782122], eliteMonster.ColorName));
                    }
                    GameDocument.Instance.UIManager.ShowUI<MistEliteMonsterView>().SetData(eliteMonster);
                }
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistBossState, BossEnterLeave);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistBossState, BossEnterLeave);
            _RemainTimer?.TryKill();
            _RemainTimer = null;
        }

        private void UpdateRemainTimeUI()
        {
            root.gameObject.SetActive(MistBattleEnvironment.Instance.ActivityBossUnit == null);
            _RemainTimer?.TryKill();
            Action updateAction = () =>
            {
                var elitUnit = MistBattleEnvironment.Instance.EliteMonsterUnit;
                if (elitUnit != null)
                {
                    remainBg.gameObject.SetActive(elitUnit.LifeState == ETModel.Proto.LifeStateEnum.LseDead);
                    if (elitUnit.LifeState == ETModel.Proto.LifeStateEnum.LseDead)
                    {
                        int alreadyDeadSec = (int)(0.001f * (CommonTools.CurrentTimestamp - elitUnit.DeadTimeStamp));
                        int rebornSec = elitUnit.RebornTime;
                        int remainSec = rebornSec - alreadyDeadSec;

                        if (remainTxt_Text == null) return;
                        if (GameDocument.Instance.MistBattleManager.MistEnv == null) return;
                        var ts = TimeSpan.FromSeconds(remainSec);
                        remainTxt_Text.text = ts.ToAutoDHMS();
                    }
                }
                else
                {
                    remainBg.gameObject.SetActive(false);
                }
            };

            updateAction.Invoke();
            if (_RemainTimer == null)
            {
                _RemainTimer = GPCommon.Timer.EndlessRepeat(1, updateAction);
            }
        }

        private void BossEnterLeave(object arg0, object arg1)
        {
            int State = (int)arg1;
            root.gameObject.SetActive(State == 2 || State == 3);
        }
    }
}
