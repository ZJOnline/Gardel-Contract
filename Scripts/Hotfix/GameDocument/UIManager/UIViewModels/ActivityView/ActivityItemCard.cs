using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    public class ActivityItemCard : UIControllerBase
    {
        [UIFieldInit("CardItem")]
        public List<ETHotfix.ActivityICItem> CardItem;

        private GeneralActivity activity;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ActivityManager.action_UpdateItemCard += ShowItems;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ActivityManager.action_UpdateItemCard -= ShowItems;
        }

        public void SetInfo(GeneralActivity _activity)
        {
            activity = _activity;
            ShowItems();
        }

        private void ShowItems()
        {
            var configlist = GameDocument.Instance.ExcelLoader.GetExcelData<ItemCard>().ToList();
            for (int i = 0; i < CardItem.Count; i++)
            {
                if (i < configlist.Count)
                {
                    CardItem[i].SetData(activity.ID, configlist[i]);
                    CardItem[i].gameObject.SetActive(true);
                }
                else
                {
                    CardItem[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
