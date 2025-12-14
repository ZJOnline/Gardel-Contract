using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("UniversalRankRangeReward", EnumUIType.Window)]
    public partial class UniversalRankRangeReward : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        public async void SetData(RankInstance rankInstance)
        {
            TitleText_LocalizationText.text = rankInstance.RankName;
            var rewards = rankInstance.GetRangeRewardInfo();
            RewardList_LoopListView.UpdateList<RankRewardData, MistRankView_RewardItem>(this, rewards);
            RewardList_LoopListView.MovePanelToItemIndex(0, 0);

            MyRank.gameObject.SetActiveEx(false);
            var rankingInfo = await rankInstance.GetRankingInfo();
            if (gameObject != null)
            {
                MyRank.gameObject.SetActiveEx(true);
                if (rankingInfo.PlayerRanking > 0)
                    MyRank.text = rankingInfo.PlayerRanking.ToString();
                else
                    MyRank.text = GameDocument.Instance.StrLib[1068];
            }
        }
    }
}
