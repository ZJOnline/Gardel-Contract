using ETHotfix.GameManager;
using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ETHotfix.GameManager.MistBattleRank;

namespace ETHotfix
{
    [UIViewModel("MistRankView", EnumUIType.Window)]
    public partial class MistRankView : UIViewModelBase
    {
        //private EnumMistRankType m_rankType;
        private long m_scroe = -1;
        private GPCommon.Timer remainUITimer;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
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
                BattleSeasonTip_Text.text = string.Format(GameDocument.Instance.StrLib[2309], timeRemain.ToStr(ShowTimeType.AutoDayOrHMS));
            }
            else
            {
                timeRemain = endTime - timeNow;
                if (timeRemain.Ticks > 0)
                    BattleSeasonTip_Text.text = string.Format(GameDocument.Instance.StrLib[2010], timeRemain.ToStr(ShowTimeType.AutoDayOrHMS));
                else
                    BattleSeasonTip_Text.text = GameDocument.Instance.StrLib[2308];
            }
        }

        //public async void SetRankType(EnumMistRankType RankType)
        //{
        //    m_rankType = RankType;
        //    RankList_LoopListView.gameObject.SetActive(false);
        //    SelfRank_Text.text = string.Empty;
        //    SelfScore_Text.text = string.Empty;
        //    m_scroe = -1;

        //    string toggleText = m_rankType == EnumMistRankType.EmrtLocalServerRank ?
        //        GameDocument.Instance.StrLib[2009] :
        //        GameDocument.Instance.StrLib[2008];
        //    Name_Toggle.text = toggleText;
        //    Name_Toggle2_Text.text = toggleText;

        //    //生成排名奖励列表
        //    var rewardData = m_rankType == EnumMistRankType.EmrtLocalServerRank ?
        //        GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.RegionRankRewardList :
        //        GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.GlobalRankRewardList;
        //    RewardList_LoopListView.UpdateList<RankRewardData, MistRankView_RewardItem>(this, rewardData);

        //    await UpdateRankListUI();

        //    RankList_LoopListView.gameObject.SetActive(true);
        //}

        //private async ETTask UpdateRankListUI()
        //{
        //    (RankData selfData, List<RankData> RankList) rankData = default;

        //    if (m_rankType == EnumMistRankType.EmrtLocalServerRank)
        //    {
        //        rankData = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.GetRegionRankData();
        //    }
        //    else if (m_rankType == EnumMistRankType.EmrtTransServerRank)
        //    {
        //        rankData = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.GetGlobalRankData();
        //    }

        //    SelfRank_Text.text = rankData.selfData.Rank > 0 ? rankData.selfData.Rank.ToString() : GameDocument.Instance.StrLib[1068];
        //    RankList_LoopListView.UpdateList<RankData, MistForestRankItem>(this, rankData.RankList);
        //}

        //public void OnUpdate()
        //{
        //    if (GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BattleRank.NeedUpdate)
        //    {
        //        UpdateRankListUI();
        //    }

        //    if (m_scroe != GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerScore)
        //    {
        //        m_scroe = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerScore;
        //        SelfScore_Text.text = m_scroe.ToString();
        //    }
        //}
    }
}