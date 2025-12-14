using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("MistMazeEntryView", EnumUIType.Page)]
    public partial class MistMazeEntryView : UIViewModelBase
    {/// <summary>
    /// 
    /// </summary>
        private GPCommon.Timer remainUITimer;
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });

            Btn_collect_ButtonEx.onClick.Add(() => 
            {
                if (GameDocument.Instance.MistBattleManager.RuleLoader.MazeRule!=null)
                {
                    GameDocument.Instance.UIManager.ShowUI<MistMazeMissionView>().SetData(GameDocument.Instance.MistBattleManager.RuleLoader.MazeRule.mazeMissionListLoader);
                }
            });
            Btn_exchange_ButtonEx.onClick.Add(() => 
            {
                var activity = GameDocument.Instance.ActivityManager.FindActivtyByTag(ActivityTagEnum.TagMazeExchange);
                if (activity != null)
                {
                    GameDocument.Instance.ActivityManager.ShowAcitivty(activity);
                }
            });
            Btn_gift_ButtonEx.onClick.Add(() => 
            {
                var activity = GameDocument.Instance.ActivityManager.FindActivtyByTag(ActivityTagEnum.TagMazeShop);
                if (activity != null)
                {
                    GameDocument.Instance.ActivityManager.ShowAcitivty(activity);
                }
            });


            BtnEnter_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ActivityManager.MistMazeActivity != null &&
                    GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting)
                    GameDocument.Instance.MistBattleManager.BeginJoinMistForest(EnumMistRuleKind.EmrkMaze);
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8802]);
                }

            });
        }

        protected async override void OnShow()
        {
            tip1.text = GameDocument.Instance.StrLib[8810];
            tip2.text = GameDocument.Instance.StrLib[8811];
            EventManager.Regist(HotfixEventId.MistMazeItemCollectTimesChanged, ItemCollectTimesChanged);
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            goldCurrencyBar.SetType(MoneyType.Gold);
            await GameDocument.Instance.MistBattleManager.RuleLoader.MazeRule.GetMazeNextRefreshTime();
            UpdateRemainUI();
            remainUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainUI);
            var itemInfo = GameDocument.Instance.BagManager.GetItemByCfgId((int)ItemIDEnum.MazeBrokenPicture);
            Num.text = $"{(itemInfo != null ? itemInfo.Num :0)}";
            ItemCollectTimesChanged();

            if (GameDocument.Instance.ActivityManager.MistMazeActivity != null)
                grid_UIControlPool.UpdateList<RewardView, CommItem>(GameDocument.Instance.ActivityManager.MistMazeActivity.DisplayRewards);
        }
        private void ItemCollectTimesChanged()
        {
            Num2.text = $"{GameDocument.Instance.MistBattleManager.RuleLoader.MazeRule.CollectCount}";
        }

        private void UpdateRemainUI()
        {
            if (GameDocument.Instance.ActivityManager.MistMazeActivity != null)
            {
                var timeSpan = GameDocument.Instance.ActivityManager.MistMazeActivity.GetStateRelativeTimeSpan();
                if (GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.CommingSoon)
                {
                    BattleActivityTip.text = $"{GameDocument.Instance.StrLib[8806]}{ timeSpan.ToStr(ShowTimeType.AutoDayOrHMS).ColoredByUse(ByUseColor.Sufficient)}";
                }
                else if (GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting)
                {
                    BattleActivityTip.text = $"{GameDocument.Instance.StrLib[8807]}{ timeSpan.ToStr(ShowTimeType.AutoDayOrHMS).ColoredByUse(ByUseColor.Sufficient)}";
                }
                else
                {
                    BattleActivityTip.text = GameDocument.Instance.StrLib[2308];
                }

                if (GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.CommingSoon)
                {
                    NextRefreshTimeTip.text = $"{GameDocument.Instance.StrLib[8802]}";
                }
                else if(GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting)
                {
                    var spanText = GameDocument.Instance.MistBattleManager.RuleLoader.MazeRule.NextRefreshTime - CommonTools.ServerTime;
                    NextRefreshTimeTip.text = $"{GameDocument.Instance.StrLib[8808]} { spanText.ToStr(ShowTimeType.AutoDayOrHMS).ColoredByUse(ByUseColor.Sufficient)}";
                    if (spanText.TotalSeconds<=0)
                    {
                        GameDocument.Instance.MistBattleManager.RuleLoader.MazeRule.GetMazeNextRefreshTime();
                    }
                }
            }
            else
            {
                BattleActivityTip.text = GameDocument.Instance.StrLib[2308];
            }

        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistMazeItemCollectTimesChanged, ItemCollectTimesChanged);
            remainUITimer?.TryKill();
            remainUITimer = null;
        }
    }
}
