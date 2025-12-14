using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.GameManager.MistBattleRank;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TheWarRankView", EnumUIType.Window)]
    public partial class TheWarRankView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => 
            {
                Hide();
            });
            rankToogle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    rankList();
                }
            });

            rewardToogle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    rewardList();
                }
            });

            CdTime_RemainTimeCounter.OnTimeCounterOver += CdTime_RemainTimeCounter_OnTimeCounterOver;
        }

        private void CdTime_RemainTimeCounter_OnTimeCounterOver()
        {
            CdTime_RemainTimeCounter.gameObject.SetActive(GameDocument.Instance.TheWarManager.CurrentPlan.EndTime.TotalSeconds > 0);
        }

        protected override void OnHide()
        {
            CdTime_RemainTimeCounter.OnTimeCounterOver -= CdTime_RemainTimeCounter_OnTimeCounterOver;
        }

        protected override void OnShow()
        {
            rankToogle_Toggle.isOn = true;
            rankList();
            CdTime_RemainTimeCounter.gameObject.SetActive(GameDocument.Instance.TheWarManager.CurrentPlan.EndTime.TotalSeconds>0);
            CdTime_RemainTimeCounter.StartCount(GameDocument.Instance.TheWarManager.CurrentPlan.EndTime);
            //CdTime_Text.text= GameDocument.Instance.TheWarManager.CurrentPlan.EndTime.ToAutoDayOrHMS();
        }

        private async void rankList()
        {
            var rankData = await GameDocument.Instance.TheWarManager.ClaimRankTheWarRanking();
            List<RankData> rankingList = new List<RankData>();
            foreach (var item in rankData)
            {
                rankingList.Add(new RankData
                {
                    PlayerIdx = item.PlayerIdx,
                    TitleId = item.TitleId,
                    AvatarBorder = item.AvatarBorder,
                    AvatarRankIndex = item.AvatarBorderRank,
                    Avater = item.PlayerAvatar,
                    Level = item.PlayerLv,
                    Name = item.PlayerName,
                    Rank = item.Ranking,
                    Score = item.RankingScore
                });
            }
            RankList_LoopListView.UpdateList<RankData, MistForestRankItem>(this, rankingList);
            KillNumber_Text.text = GameDocument.Instance.TheWarManager.SelfKill.ToString();
            MyRank.text = GameDocument.Instance.TheWarManager.SelfRank != -1 ? GameDocument.Instance.TheWarManager.SelfRank.ToString() : GameDocument.Instance.StrLib[1068];
        }

        private void rewardList()
        {
            List<RankRewardData> rewardData = new List<RankRewardData>();
            foreach (var item in GameDocument.Instance.TheWarManager.TheWarSeasonRankRewarList)
            {
                rewardData.Add(new RankRewardData() { RankEnd = item.endranking, RankStart = item.startranking, RewardList = CommonTools.GetRewardView(item.rewards) });
            }
            RewardList_LoopListView.UpdateList<RankRewardData, MistRankView_RewardItem>(this, rewardData);
        }
    }
}
