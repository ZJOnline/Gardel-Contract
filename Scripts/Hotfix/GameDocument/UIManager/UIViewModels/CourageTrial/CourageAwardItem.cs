using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class CourageAwardItem : UIControllerBase, ILoopListItem<RewardView>
    {
        [UIFieldInit("CommItem")]
        public CommItem CommItem;

        public void SetData(RewardView data)
        {
            CommItem.SetRewardView(data);
        }
    }
}