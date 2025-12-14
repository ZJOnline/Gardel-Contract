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
using static ETHotfix.GameManager.MistBattleRank;

namespace ETHotfix
{
    [UIViewModel("MistNewRankView", EnumUIType.Window)]
    public partial class MistNewRankView : UIViewModelBase, IUIUpdator
    {

        List<CommToggleData> commToggleDatas = new List<CommToggleData>();
        MistNewRankData RankData;
        int defalutType = 1;
        int currentType = 1;
        private GPCommon.Timer remainUITimer;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            RewardBtn_ButtonEx.onClick.Add(OnRewardClick);
            RankData = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NewRankData;

            foreach (MistRankingCfg it in RankData.MistRankCfg)
            {
                CommToggleData toggleData = new CommToggleData() { Name = GameDocument.Instance.StrLib[it.name], ToggleGroup = ToggleGroup_ToggleGroup, parameter = it.type };
                commToggleDatas.Add(toggleData);
            }
            ToggleGroup_UIControlPool.UpdateList<CommToggleData, CommToggle>(commToggleDatas, (s) =>
            {
                s.ChoesAction = OnChoesIt;
                if ((int)s.parameter == defalutType)
                {
                    s.ChoesIt();
                }
            });
        }

        private void OnChoesIt(object arg1, bool arg2)
        {
            if (arg2)
            {
                if (arg1 is int type)
                {
                    SetRankType(type);
                }
            }
        }
        protected override void OnShow()
        {
            SetRankType(currentType);
            UpdateSeasonRemainUI();
            remainUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateSeasonRemainUI);

            var timeNow = CommonTools.ServerTime;
            var endTime = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.SeasonEndTime;
            if (timeNow > endTime)
            {
                GameDocument.Instance.MistBattleManager.UpdateMistLevel();
            }
        }

        protected override void OnHide()
        {
            remainUITimer?.TryKill();
            remainUITimer = null;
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
                Time.text = timeRemain.ToStr(ShowTimeType.AutoDayOrHMS);
            }
            else
            {
                timeRemain = endTime - timeNow;
                if (timeRemain.Ticks > 0)
                    Time.text = timeRemain.ToStr(ShowTimeType.AutoDayOrHMS);
                else
                    Time.text = GameDocument.Instance.StrLib[2308];
            }
        }

        private async void SetRankType(int type)
        {
            currentType = type;
            RankList_LoopListView.gameObject.SetActive(false);
            MyRank.text = string.Empty;

            await UpdateRankListUI();
            RankList_LoopListView.gameObject.SetActive(true);
        }
        private void OnRewardClick()
        {
            GameDocument.Instance.UIManager.ShowUI<MistRankRewardView>().SetData(RankData.RankingRewards[currentType], RankData.SelfRanks[currentType].Rank);
        }

        private async ETTask UpdateRankListUI()
        {
            head_score_LocalizationText.text = GameDocument.Instance.StrLib[RankData.GetRankingCfg(currentType).numbername];
            (RankData selfData, List<RankData> RankList) rankData = default;
            //rankData = await RankData.GetRankListData(currentType);
            MyRank.text = rankData.selfData.Rank > 0 ? rankData.selfData.Rank.ToString() : GameDocument.Instance.StrLib[1068];
            RankList_LoopListView.UpdateList<RankData, MistForestRankItem>(this, rankData.RankList);
            RankList_LoopListView.MovePanelToItemIndex(0, 0);
        }

        public void OnUpdate()
        {
            if (RankData.NeedUpdate(currentType))
            {
                UpdateRankListUI();
            }
        }
    }
}