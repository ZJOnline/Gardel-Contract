using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("PatrolBuffInfoView", EnumUIType.Window)]
    public partial class PatrolBuffInfoView : UIViewModelBase
    {
        public List<BuffItem> buffItems = new List<BuffItem>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        public void SetBuff(List<int> buffItemList)
        {
            tip.gameObject.SetActive(buffItemList.Count == 0);
            foreach (BuffItem it in buffItems) {
                it.Hide();
            }
            for (int i = 0; i < buffItemList.Count; i++)
            {
                if (buffItems.Count <= i)
                {
                    buffItems.Add(CreateChildController<BuffItem>("PatrolbuffItem", parent_VerticalLayoutGroup.transform));
                }
                buffItems[i].SetData(buffItemList[i]);
            }

        }
    }
}