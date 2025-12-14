using ETHotfix;
using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class MainLineItemRewardItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public CommItem commItemTf;

        public void SetData(RewardView view)
        {
            commItemTf.SetRewardView(view);
        }
    }
}
