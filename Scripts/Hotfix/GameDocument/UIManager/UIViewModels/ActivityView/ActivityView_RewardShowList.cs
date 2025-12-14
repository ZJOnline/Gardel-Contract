using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using GPCommon;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class ActivityView_RewardShowList : UIControllerBase
    {
        [UIFieldInit("RewardContent")]
        public Transform Content;

        [UISerializable]
        public float ItemWidth;
        [UISerializable]
        public float ItemHeight;

        private List<CommItem> m_runtimeItems = new List<CommItem>();

        public void SetReward(IList<RewardView> rewards)
        {
            foreach (var itemUI in m_runtimeItems)
                itemUI.gameObject.SetActive(false);

            for (int i = 0; i < rewards.Count; i++)
            {
                if (m_runtimeItems.Count - 1 < i)
                {
                    var item = CreateChildController<CommItem>(UIControllerBase.AssetList.CommItem, Content);
                    m_runtimeItems.Add(item);
                    var rect = item.gameObject.transform as RectTransform;
                    rect.sizeDelta = new Vector2(ItemWidth, ItemHeight);
                    item.AutoSetScale();
                    item.OpenEffectByActivity();
                }

                m_runtimeItems[i].gameObject.SetActive(true);
                m_runtimeItems[i].SetData(rewards[i]);
            }
        }
    }
}
