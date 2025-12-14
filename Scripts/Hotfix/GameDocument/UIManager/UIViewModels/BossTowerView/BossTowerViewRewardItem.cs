using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class BossTowerViewRewardItem : UIControllerBase, ILoopListItem<BossTowerReward>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("First")]
        public GameClass.UI.LocalizationImage First;

        public void SetData(BossTowerReward data)
        {
            CommItem.SetData(data.Reward);
            First.gameObject.SetActive(data.IsFirst);
        }
    }
}

