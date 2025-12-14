using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("MistScoreReward", EnumUIType.Window)]
    public partial class MistScoreReward : UIViewModelBase, IUIUpdator
    {
        //private GPCommon.Timer remainUITimer;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }


        private void UpdateMissionStep()
        {
            var listData = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetMilestoneScroeReward();
            listData = listData.OrderBy(s => s.GetWeight()).ToList();

            ScrollRect_LoopListView.UpdateList<DailyMissionInfo, MissionViewItem>(this, listData, (uiItem) =>
            {
                uiItem.action = OnClickMissionItem;
            });
        }

        private void OnClickMissionItem(DailyMissionInfo info)
        {
            GameDocument.Instance.MissionManager.ClaimMistSeasonMissionReward(info.MissionId);
        }

        protected override void OnShow()
        {
            //UpdateSeasonRemainUI();
            //remainUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateSeasonRemainUI);
            UpdateMissionStep();
            GameDocument.Instance.MissionManager.OnMistSeasonMissionUpdate += UpdateMissionStep;
        }

        public void OnUpdate()
        {
            scrollTip_Image.gameObject.SetActive(ScrollRect_ScrollRect.verticalNormalizedPosition > 0.0001);
        }

        protected override void OnHide()
        {
            //remainUITimer?.TryKill();
            GameDocument.Instance.MissionManager.OnMistSeasonMissionUpdate -= UpdateMissionStep;
        }

        private void UpdateSeasonRemainUI()
        {
            var timeNow = CommonTools.ServerTime;
            var startTime = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.SeasonStartTime;
            var endTime = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.SeasonEndTime;
            TimeSpan timeRemain;
            if (timeNow < startTime)
            {
                timeRemain = startTime - timeNow;
                BattleSeasonTip_Text.text = string.Format(GameDocument.Instance.StrLib[2309], timeRemain.ToAutoDayOrHMS());
            }
            else
            {
                timeRemain = endTime - timeNow;
                if (timeRemain.Ticks > 0)
                    BattleSeasonTip_Text.text = string.Format(GameDocument.Instance.StrLib[2010], timeRemain.ToAutoDayOrHMS());
                else
                    BattleSeasonTip_Text.text = GameDocument.Instance.StrLib[2308];
            }
        }
    }
}
