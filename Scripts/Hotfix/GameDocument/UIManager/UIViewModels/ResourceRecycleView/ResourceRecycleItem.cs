using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class ResourceRecycleItem : UIControllerBase, ILoopListItem<ResourceRewardInfo>
    {
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("TextEx_title")]
        public TextEx TextEx_title;
        protected override void OnAwake()
        {
            
        }
        public void SetData(ResourceRewardInfo info)
        {
            TextEx_title.text = GameDocument.Instance.StrLib[info.config.functionname];
            RewardGrid_UIControlPool.UpdateList<RewardView, CommItem>(info.rewardlist);
        }
    }
}
