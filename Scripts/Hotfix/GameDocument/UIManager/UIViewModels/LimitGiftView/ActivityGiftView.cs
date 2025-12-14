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
    public partial class ActivityGiftView : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("ActivityItems")]
        private Transform ActivityItems;
        [UIFieldInit("InfoTip")]
        private Text InfoTip;
        [UIFieldInit("InfoTipTitle")]
        private Text InfoTipTitle;
        [UIFieldInit("RemainingTime")]
        private Text RemainingTime;
        [UIFieldInit("titleTip")]
        private Text titleTip;
        [UIFieldInit("titleImg")]
        private Image titleImg;
        [UIFieldInit("TitleBg")]
        private Image TitleBg;

        [UISerializable]
        public int type = 2;
        private List<GilftActivityItem> limitItems = new List<GilftActivityItem>();

        /// <summary> 活动描述 </summary>
        public string ActivityDescrib => GameDocument.Instance.StrLib[GiftCfg.desc];
        public string Icon => GiftCfg.icon;
        public List<Gift> Gifts => GameDocument.Instance.GiftManager.AllTypeGifts[type];
        public GiftConfig GiftCfg => GameDocument.Instance.GiftManager.GiftConfig[type];

        protected override void OnShow()
        {
            UpdateView();
        }
        private void UpdateView()
        {
            InfoTip.text = ActivityDescrib;
            foreach (var item in limitItems)
            {
                item.gameObject.SetActive(false);
            }
            for (int i = 0; i < Gifts.Count; i++)
            {
                GilftActivityItem item = null;
                if (limitItems.Count <= i)
                {
                    item = CreateChildController<GilftActivityItem>("GilftActivityItem", ActivityItems);
                    limitItems.Add(item);
                }
                else
                {
                    item = limitItems[i];
                    item.gameObject.SetActive(true);
                }
                item.SetData(Gifts[i]);
            }
            titleImg.SetSprite(Icon);
        }
        public void OnUpdate()
        {
            RemainingTime.text = TimeSpan.FromMilliseconds((double)GiftCfg.endtime * 1000 - CommonTools.CurrentTimestamp).ToStr(ShowTimeType.NotShowSeceond);
        }
    }
}