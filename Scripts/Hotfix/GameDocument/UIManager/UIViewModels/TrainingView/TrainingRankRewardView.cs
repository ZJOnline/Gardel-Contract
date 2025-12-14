using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TrainingRankRewardView", EnumUIType.Window)]
    public partial class TrainingRankRewardView : UIViewModelBase
    {
        TrainingManager manager => GameDocument.Instance.TrainingManager;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            manager.action_UpdateRankRewardInfo += UPdateUI;
            UPdateUI();
        }

        public void UPdateUI()
        {
            ScrollView_LoopListView.UpdateList<TrainingRankRewardInfo, TrainingRankRewardItem>(this, manager.RankRewardInfoList);
        }

        protected override void OnHide()
        {
            manager.action_UpdateRankRewardInfo -= UPdateUI;
        }
    }
}
