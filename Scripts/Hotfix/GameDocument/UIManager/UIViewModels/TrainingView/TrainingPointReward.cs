using System.Collections.Generic;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class TrainingPointReward : UIControllerBase
    {
        [UIFieldInit("TitleText")]
        public GameClass.UI.LocalizationText TitleText;
        [UIFieldInit("RewardList")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardList_HorizontalLayoutGroup;
        [UIFieldInit("RewardList")]
        public UnityEngine.UI.LayoutElement RewardList_LayoutElement;
        [UIFieldInit("RewardList")]
        public ETHotfix.UIControlPool RewardList_UIControlPool;
        
        private List<RewardView> data;
        private TrainingPointType pointType;
        private int pointId;
        protected override void OnAwake()
        {
            
        }

        protected override void OnShow()
        {
            
        }
        
        public void SetData(List<RewardView> data, TrainingPointType pointType, int pointId)
        {
            this.data = data;
            this.pointType = pointType;
            this.pointId = pointId;
            if (pointType == TrainingPointType.BossMonster)
            {
                TitleText.text = GameDocument.Instance.StrLib[9441];
            }
            else
            {
                TitleText.text = GameDocument.Instance.StrLib[9450];
            }
            
            RewardList_UIControlPool.UpdateList<RewardView,TrainingPointRewardItem>(data,SetDataItem);
        }

        private void SetDataItem(TrainingPointRewardItem item)
        {
            item.SetDataItem(pointType,GameDocument.Instance.TrainingManager.GetPassPointTimes(pointId));
        }
    }
}