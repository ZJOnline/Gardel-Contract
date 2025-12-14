using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistForestRewarItem : UIControllerBase,IUIPool<List<int>>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("newIcon")]
        public CImage newIcon;

        public void PoolSetData(List<int> list)
        {
            newIcon.gameObject.SetActive(list.Count == 4);
            CommItem.SetData(new RewardView(list));
        }
    }
}
