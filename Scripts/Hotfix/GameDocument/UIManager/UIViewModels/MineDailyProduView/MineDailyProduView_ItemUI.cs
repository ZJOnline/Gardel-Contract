using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public partial class MineDailyProduView_ItemUI : UIControllerBase, ILoopListItem<DailyProducLimit>
    {
        [UIFieldInit("CommItem")]
        public CommItem RewardItem;
        [UIFieldInit("RewardName")]
        public Text RewardName;
        [UIFieldInit("progressSlider2")]
        public Slider LimitProgress;
        [UIFieldInit("ProgressValue")]
        public Text LimitValue;

        public void SetData(DailyProducLimit data)
        {
            RewardItem.SetData(data.TargetReward);
            RewardName.text = data.TargetReward.Name;
            LimitProgress.maxValue = data.FinalLimitValue;
            LimitProgress.value = data.CurrentValue;
            LimitValue.text = $"{data.CurrentValue.ColoredByUse(ByUseColor.Sufficient)}/{data.FinalLimitValue}";
        }
    }
}
