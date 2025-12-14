using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("MistDropWindow", EnumUIType.Window)]
    public partial class MistDropWindow : UIViewModelBase
    {
        private List<CommItem> m_runtimeCommItem = new List<CommItem>();

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_OK_ButtonEx.onClick.Add(Hide);

            CommItemTemplate.gameObject.SetActiveEx(false);
        }

        protected override void OnShow()
        {
            SetDropItem(MistLootPack.CachedDropedItem);
            MistLootPack.CachedDropedItem.Clear();
        }

        public void SetDropItem(List<RewardView> droppedItemList)
        {
            foreach (var item in m_runtimeCommItem)
                item.gameObject.SetActiveEx(false);

            for (int i = 0; i < droppedItemList.Count; i++)
            {
                var data = droppedItemList[i];
                if (m_runtimeCommItem.Count <= i)
                {
                    var go = GameObject.Instantiate(CommItemTemplate.gameObject, CommItemTemplate.gameObject.transform.parent);
                    var itemUI = AddMissingController<CommItem>(go);
                    m_runtimeCommItem.Add(itemUI);
                }
                m_runtimeCommItem[i].SetData(data);
                m_runtimeCommItem[i].gameObject.SetActiveEx(true);
            }
        }
    }
}
