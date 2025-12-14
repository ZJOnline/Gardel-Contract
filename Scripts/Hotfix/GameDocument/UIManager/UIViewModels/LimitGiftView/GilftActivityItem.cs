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
using GameClass.Effect;
using GPCommon;

namespace ETHotfix
{
    public class GilftActivityItem : UIControllerBase, ILoopListItem<Gift>
    {
        [UIFieldInit("Mask")]
        public Image Mask;

        [UIFieldInit("BuyBtn")]
        public ButtonEx BuyBtn;

        [UIFieldInit("CommItem")]
        public List<CommItem> CommItems;

        [UIFieldInit("expText")]
        public Text expText;

        [UIFieldInit("BuyCount")]
        public Text BuyCount;

        [UIFieldInit("consumeBar")]
        public ConsumeBar consumeBar;

        [UIFieldInit("BtnText")]
        public Text BtnText_Text;

        public int CanBuyCount
        {
            get
            {
                if (info == null)
                    return 0;
                return manager.GetRestrictionCount(info.type, info.id);
            }
        }
        public Action<Gift> recvAction;
        public Action<Gift> goAction;
        private Gift info;
        GiftManager manager;
        private string enableBtnColor = "#FFF0CF";
        private string enableOutLineBtnColor = "#C96F07";
        private string disableBtnColor = "#B0B0B0";
        private string disableOutLineBtnColor = "#595959";

        private string buySuffCountColor = "#bb9927";
        private string buyLackingCountColor = "#ff0000";
        protected override void OnAwake()
        {
            BuyBtn.onClick.Add(() =>
            {
                if (ResUtil.TryUseResNotShowTip(info.consume))
                {
                    manager.RequestGiftPurchase(info.type, info.id);
                }
            });
            manager = GameDocument.Instance.GiftManager;
        }
        public void SetData(Gift data)
        {
            info = data;
            expText.text = "+" + info.vipexp;
            consumeBar.SetCfgInfo(data.consume);
            foreach (CommItem it in CommItems)
            {
                it.gameObject.SetActive(false);
            }
            for (int i = 0; i < data.reward.Count; i++)
            {
                if (i >= CommItems.Count)
                    break;
                RewardView reward = new RewardView(data.reward[i]);
                CommItems[i].gameObject.SetActive(true);
                CommItems[i].SetData(reward);
            }
            UpdateView();
        }
        protected override void OnShow()
        {
            base.OnShow();
            manager.GiftUpdate += OnUpdateGift;
        }


        protected override void OnHide()
        {
            base.OnHide();
            manager.GiftUpdate -= OnUpdateGift;
        }

        private void OnUpdateGift(int type, int id)
        {
            if (info == null)
                return;
            if (type == info.type && id == info.id)
            {
                UpdateView();
            }
        }

        void UpdateView()
        {
            BuyCount.text = GameDocument.Instance.StrLib[1017] + (CanBuyCount > 0 ? CanBuyCount.ToString().SetColorByForamt(buySuffCountColor) : CanBuyCount.ToString().SetColorByForamt(buyLackingCountColor));
            if (CanBuyCount > 0)
            {
                BtnText_Text.color = enableBtnColor.ToColor();
            }
            else
            {
                BtnText_Text.color = disableBtnColor.ToColor();
            }
            BuyBtn.interactable = CanBuyCount >= 1;
            Mask.gameObject.SetActive(CanBuyCount < 1);
        }
    }
}