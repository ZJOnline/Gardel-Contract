using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("MistRankRewardView", EnumUIType.Window)]
    public partial class MistRankRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        public void SetData(List<RankRewardData> RankRewardList,int myRank)
        {
            RewardList_LoopListView.UpdateList<RankRewardData, MistRankView_RewardItem>(this, RankRewardList);
            RewardList_LoopListView.MovePanelToItemIndex(0, 0);
            if (myRank > 0)
            {
                MyRank.text = myRank.ToString();
            }
            else {
                MyRank.text = GameDocument.Instance.StrLib[1068];
            }

        }
    }
}