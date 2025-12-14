using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ArenaRewardsView", EnumUIType.Window)]
    public partial class ArenaRewardsView : UIViewModelBase
    {
        ArenaManager manager;
        List<ArenaRankingReward> arenaRankingRewards;
        bool isEveryday = false;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            manager = GameDocument.Instance.ArenaManager;

            Toggle_EveryDay_Toggle.onValueChanged.Add(OnEveryDay);
            Toggle_Week_Toggle.onValueChanged.Add(OnWeek);
            isEveryday = Toggle_EveryDay_Toggle.isOn;
        }

        private void OnWeek(bool obj)
        {
            if (obj)
            {
                isEveryday = false;
                UpdateView();
            }
        }

        private void OnEveryDay(bool obj)
        {
            if (obj)
            {
                isEveryday = true;
                UpdateView();
            }
        }

        protected override void OnShow()
        {

            UpdateView();
        }

        public void UpdateView()
        {
            arenaRankingRewards = manager.DanRankingRewardsDic[manager.dan];
            RewardList_LoopListView.UpdateList<ArenaRankingReward, ArenaRewardItem>(this, arenaRankingRewards, (it) => it.SetEveryDay(isEveryday));
            RewardList_LoopListView.MovePanelToItemIndex(0, 0);
            SelfRank_Text.text = manager.PlayerRanking > 0 ? manager.PlayerRanking.ToString() : GameDocument.Instance.StrLib[1068];
            SelfScore_Text.text = manager.PlayerScore.ToString();

            if (isEveryday)
            {
                countDownPlayer_CountDownPlayerCtrl.SetEndTime(CommonTools.NextRefreshTime.DateTimeToTimestamp(), (timeNumber) =>
                {
                    string str = null;
                    if (timeNumber >= 0)
                        str = GameDocument.Instance.StrLib[1281] + TimeSpan.FromMilliseconds(timeNumber).ToAutoDayOrHMS();
                    else
                        str = string.Empty;
                    return str;
                });
            }
            else
            {
                countDownPlayer_CountDownPlayerCtrl.SetEndTime(CommonTools.WeeklyRefreshTime.DateTimeToTimestamp(), (timeNumber) =>
                  {
                      string str = null;
                      if (timeNumber >= 0)
                          str = string.Format(GameDocument.Instance.StrLib[1304], TimeSpan.FromMilliseconds(timeNumber).ToAutoDayOrHMS());
                      else
                          str = string.Empty;
                      return str;
                  });
            }
        }


    }
}