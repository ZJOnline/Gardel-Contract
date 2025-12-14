using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using System.Collections.Generic;
using System.Linq;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("MistGhostBusterActivityView", EnumUIType.Page)]
    public partial class MistGhostBusterActivityView : UIViewModelBase
    {
        private GPCommon.Timer remainUITimer;
        protected override void OnAwake()
        {

            Btn_Close_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });

            BtnEnter_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null &&
                    GameDocument.Instance.ActivityManager.MistGhostBusterActivity.State == Activity.EnumActivityState.Activiting)
                    if (GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.DailyFreeEntryCount > 0)
                        GameDocument.Instance.MistBattleManager.BeginJoinMistForest(EnumMistRuleKind.EmrkGhostBuster);
                    else
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[4207], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, new RewardView(RewardTypeEnum.RteItem, (int)ItemIDEnum.MistGhostBusterticket, 1), (flag) =>
                           {
                               if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                               {
                                   if (ResUtil.TryUseResNotShowTip((int)RewardTypeEnum.RteItem, (int)ItemIDEnum.MistGhostBusterticket, 1))
                                   {
                                       GameDocument.Instance.MistBattleManager.BeginJoinMistForest(EnumMistRuleKind.EmrkGhostBuster);
                                   }
                               }
                           });
                    }
            });
            MoreBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistGhostBusterHistoryView>();

            });
            entryTickBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.MistGhostBusterticket);
        }

        protected async override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistDailyFreeEntryCountChanged, OnMistDailyFreeEntryCountChanged);
            EventManager.Regist(HotfixEventId.MistGhostBusterTotalScoreChaned, ScoreChange);
            await GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.ClaimGhostBusterRecord();

            UpdateFreeCountValue();
            BestNode.gameObject.SetActive(GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords != null);
            EmptyNode.SetActive(GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords == null);
            if (GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords != null)
            {
                BestPointText.text = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords.Score.ToString();
                BestRankText.text = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords.RankIndex.ToString();
                BestTimeText.text = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords.DateTime.ToString();
            }
            ScoreChange();
            remainUITimer?.TryKill();
            UpdateRemainUI();
            remainUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainUI);
        }

        private void UpdateRemainUI()
        {
            BtnEnter_ButtonEx.interactable = GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null;
            if (GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null)
            {
                InitListView();
                enterTip.text = GameDocument.Instance.ActivityManager.MistGhostBusterActivity.GetActivityTimeDescribe().timeRange;
                var timeSpan = GameDocument.Instance.ActivityManager.MistGhostBusterActivity.GetStateRelativeTimeSpan();
                if (GameDocument.Instance.ActivityManager.MistGhostBusterActivity.State == Activity.EnumActivityState.CommingSoon)
                {
                    OpenTimeTip.text = $"{GameDocument.Instance.StrLib[8806]}{ timeSpan.ToStr(ShowTimeType.AutoDayOrHMS)}";
                }
                else if (GameDocument.Instance.ActivityManager.MistGhostBusterActivity.State == Activity.EnumActivityState.Activiting)
                {
                    OpenTimeTip.text = $"{GameDocument.Instance.StrLib[8807]}{ timeSpan.ToStr(ShowTimeType.AutoDayOrHMS)}";
                }
                var timeRange = GameDocument.Instance.ActivityManager.MistGhostBusterActivity.ActivityTime;
                BtnEnter_ButtonEx.interactable = CommonTools.ServerTimeByTimeZone > timeRange.start && CommonTools.ServerTimeByTimeZone <= timeRange.end;
            }
        }

        private void InitListView()
        {
            if (GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null)
            {
                var list = GameDocument.Instance.ActivityManager.MistGhostBusterActivity.MissionList.OrderBy(s =>
                  {
                      switch (s.State)
                      {
                          case MissionStatusEnum.MseFinished:
                              return 2;
                          case MissionStatusEnum.MseUnFinished:
                              return 3;
                          case MissionStatusEnum.MseFinishedAndClaim:
                              return 4;
                      }
                      return 5;
                  }).ToList();
                RewardScroll_LoopListView.UpdateList<IActivityMission, MistGhostBusterRewardController>(this, list, (item) =>
                {
                    item.recvAction = OnRecve;
                    item.UpdateDataAction = OnItemUpdateAction;
                });
            }
        }

        private void OnItemUpdateAction()
        {
            InitListView();
        }
        private async void OnRecve(IActivityMission obj)
        {
            ActivityMission activityMission = (ActivityMission)obj;
            var response = await activityMission.ClaimRewardAsync();
            if (response.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode_);
            }
        }
        private void ScoreChange()
        {
            ScoreValue_Text.text = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhoseTotalScore.ToString();
        }

        private void UpdateFreeCountValue()
        {
            freeCountValue_Text.text = $"{GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.DailyFreeEntryCount}/{GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.DailyFreeEntryCountMax}";
        }
        private void OnMistDailyFreeEntryCountChanged(object rule)
        {
            EnumMistRuleKind ruleKind = (EnumMistRuleKind)rule;
            if (ruleKind == EnumMistRuleKind.EmrkGhostBuster)
            {
                UpdateFreeCountValue();
            }
        }
        protected override void OnHide()
        {
            remainUITimer?.TryKill();
            remainUITimer = null;
            EventManager.UnRegist(HotfixEventId.MistGhostBusterTotalScoreChaned, ScoreChange);
            EventManager.UnRegist(HotfixEventId.MistDailyFreeEntryCountChanged, OnMistDailyFreeEntryCountChanged);
        }
    }
}
