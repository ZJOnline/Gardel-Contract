using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class PointInstanceRewardView_RewardItem_Item : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public CommItem RewardItemController;

        public void SetData(RewardView dataContext)
        {
            if (dataContext != null)
                RewardItemController.SetData(dataContext);
            else
                Hide();
        }
    }
}
