using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    public class MineOccupyView_RewardItem : UIControllerBase, ILoopListItem<MineOccupyView_RewardItem.DataContext>
    {
        [UIFieldInit("CommItem")]
        public CommItem CommItem;

        public void SetData(MineOccupyView_RewardItem.DataContext data)
        {
            var rewardViewClone = new RewardView(data.reward.Type, data.reward.Id, data.reward.Num);
            rewardViewClone.Num = GameDocument.Instance.MinecraftManager.GetMineRewardPlus(rewardViewClone, data.mineQuality);
            CommItem.SetData(rewardViewClone);
        }

        public struct DataContext
        {
            public RewardView reward;
            public EnumMineQuality mineQuality;
        }
    }
}
