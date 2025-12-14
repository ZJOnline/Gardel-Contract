using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class RewardFrameItem : UIControllerBase, ILoopListItem<RewardFrameItem.IRewardFrameItemDataContext>
    {
        [UIFieldInit("rewardFrame")]
        public Button rewardFrame_Button;
        [UIFieldInit("rewardFrame")]
        public Image rewardFrame;
        [UIFieldInit("rewardABorder")]
        public Image rewardABorder;
        protected override void OnAwake()
        {

        }

        public void SetData(IRewardFrameItemDataContext data)
        {
            throw new System.NotImplementedException();
        }
        public interface IRewardFrameItemDataContext
        {

        }
    }
}