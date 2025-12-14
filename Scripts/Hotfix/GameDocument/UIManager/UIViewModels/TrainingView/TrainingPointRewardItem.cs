using System.Collections.Generic;
using ETHotfix.GameManager;
using GPCommon;

namespace ETHotfix
{
    public class TrainingPointRewardItem : UIControllerBase, IUIPool<RewardView>, IUIPoolIndex
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Stars")]
        public UnityEngine.UI.HorizontalLayoutGroup Stars;
        [UIFieldInit("StarImages")]
        public List<CImage> StarImages;
        [UIFieldInit("Got")]
        public CImage Got;
        
        private int idx;
        private TrainingPointType pointType;
        
        public void SetIndex(int index)
        {
            idx = index;
        }

        public void SetDataItem(TrainingPointType pointType, int times)
        {
            this.pointType = pointType;
            
            if (pointType == TrainingPointType.BossMonster)
            {
                Stars.gameObject.SetActiveEx(true);
                SetStar(idx + 1);
            }
            else
            {
                Stars.gameObject.SetActiveEx(false);
            }
            Got.gameObject.SetActiveEx(idx < times);
        }

        private void SetStar(int starNum)
        {
            for (int i = 0; i < StarImages.Count; i++)
            {
                var img = StarImages[i];
                img.gameObject.SetActiveEx(i < starNum);
            }
        }
        public void PoolSetData(RewardView data)
        {
            CommItem.SetData(data);
        }
    }
}