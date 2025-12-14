using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class FeatUnlockView_RewardList : UIControllerBase
    {
        [UIFieldInit("TotalGroup")]
        public Transform group;

        private List<CommItem> m_runtimeItem = new List<CommItem>();

        public void SetData(List<RewardView> rewardList)
        {
            foreach (var itemUI in m_runtimeItem)
                itemUI.gameObject.SetActive(false);

            for (int i = 0; i < rewardList.Count; i++)
            {
                if (m_runtimeItem.Count - 1 < i)
                {
                    m_runtimeItem.Add(CreateChildController<CommItem>(CommItem.AssetList.CommItem, group));
                }

                m_runtimeItem[i].gameObject.SetActive(true);
                m_runtimeItem[i].SetData(rewardList[i]);
                m_runtimeItem[i].OpenEffect();
            }
        }
    }
}
