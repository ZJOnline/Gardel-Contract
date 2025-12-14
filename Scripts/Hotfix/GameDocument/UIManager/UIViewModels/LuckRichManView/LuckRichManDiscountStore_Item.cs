using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class LuckRichManDiscountStore_Item : UIControllerBase, IUIUpdator, ILoopListItem<ActivityBuyItem>
    {
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("MseExpiredBtn")]
        public UnityEngine.UI.Image MseExpiredBtn_Image;
        [UIFieldInit("MseExpiredBtn")]
        public ButtonEx MseExpiredBtn_ButtonEx;
        [UIFieldInit("Description")]
        public GameClass.UI.LinkImageText Description;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.GridLayoutGroup RewardGrid_GridLayoutGroup;
        [UIFieldInit("Started")]
        public UnityEngine.UI.VerticalLayoutGroup Started;
        [UIFieldInit("NotStarted")]
        public UnityEngine.UI.Image NotStarted_Image;
        [UIFieldInit("NotStarted")]
        public ButtonEx NotStarted_ButtonEx;
        [UIFieldInit("discountItem")]
        public UnityEngine.UI.Image discountItem;
        [UIFieldInit("discountText")]
        public GameClass.UI.LocalizationText discountText;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("BuyText")]
        public GameClass.UI.LocalizationText BuyText;
        [UIFieldInit("btn_buy")]
        public UnityEngine.UI.Image btn_buy_Image;
        [UIFieldInit("btn_buy")]
        public ButtonEx btn_buy_ButtonEx;
        [UIFieldInit("RemainingTime")]
        public UnityEngine.UI.Text RemainingTime;
        [UIFieldInit("TimeGroup")]
        public UnityEngine.UI.HorizontalLayoutGroup TimeGroup;
        [UIFieldInit("Name")]
        public GameClass.UI.LinkImageText Name;
        [UIFieldInit("originalPrice")]
        public ETHotfix.ConsumeBar originalPrice_ConsumeBar;
        [UIFieldInit("originalPrice")]
        public UnityEngine.UI.HorizontalLayoutGroup originalPrice_HorizontalLayoutGroup;
        [UIFieldInit("originalPrice")]
        public UnityEngine.UI.ContentSizeFitter originalPrice_ContentSizeFitter;
        [UIFieldInit("originalPrice")]
        public SimpleRaycast originalPrice_SimpleRaycast;
        [UIFieldInit("consumeTip")]
        public GameClass.UI.LocalizationText consumeTip;



        public Action UpdateDataAction;
        public Action<ActivityBuyItem, int> recvAction;
        private ActivityBuyItem info;
        List<long> pricList = new List<long>() { 0, 0, 0 };
        protected override void OnAwake()
        {
            MseExpiredBtn_Image.SetUIGray();
            btn_buy_ButtonEx.onClick.Add(OnBuy);
        }
        protected override void OnShow()
        {
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
            GameDocument.Instance.BagManager.BagItemsUpdate += BagManager_BagItemsUpdate;
        }

        private void BagManager_BagItemsUpdate(List<int> obj)
        {
            if (info.Price.Type == RewardTypeEnum.RteItem && obj.Contains(info.Price.Id))
            {
                UpdateView();
            }
        }

        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (info.Price.Type == (RewardTypeEnum)moneyType)
                UpdateView();
        }

        private void OnBuy()
        {
            buyShopingItem.InvokeActivity(info, (s) =>
            {
                recvAction?.Invoke(info, s);
            });
        }
        public void SetData(ActivityBuyItem data)
        {
            if (info != null)
            {
                info.OnDataUpdated -= OnDataUpdated;
            }
            if (data != null)
            {
                data.OnDataUpdated += OnDataUpdated;
            }
            info = data;
            UpdateView();
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= PlayerManager_OnMoneyUpdate;
            GameDocument.Instance.BagManager.BagItemsUpdate -= BagManager_BagItemsUpdate;
            if (info != null)
            {
                info.OnDataUpdated -= OnDataUpdated;
            }
        }
        void UpdateView()
        {
            if (info == null)
                return;

            Name.text = info.Title;
            discountItem.gameObject.SetActive(info.discount < 100);
            pricList[0] = (int)info.Price.Type;
            pricList[1] = info.Price.Id;
            pricList[2] = info.Price.Num;
            discountText.text = info.Title;
            //折扣
            //discountText.text = string.Format(GameDocument.Instance.StrLib[4035], (info.discount / 10f).ToString());//折扣
            Description.text = string.Format(GameDocument.Instance.StrLib[4038], info.LimitBuyCount - info.AlreadBuyTimes, info.LimitBuyCount);
            RewardView originalPrice = new RewardView(info.Price.Type, info.Price.Id, (int)(info.Price.Num / (info.discount / 100f))) { };
            if (info.Price.Num == 0)
            {
                BuyText.text = GameDocument.Instance.StrLib[1343];
                btn_buy_Image.SetSprite(UISpriteLoader.UIBase._common_button_lv);
            }
            else
            {
                consumeBar_ConsumeBar.SetRewardView(info.Price, false);
                originalPrice_ConsumeBar.SetRewardView(originalPrice, false);
                BuyText.text = GameDocument.Instance.StrLib[4039];
                btn_buy_Image.SetSprite(UISpriteLoader.UIBase._common_button_huang_xiao);
            }
            //consumeTip.color = ResUtil.EnoughRes(info.Price) ? ColorStringUtil.ToColor(ColorStringUtil.greenFromat) : ColorStringUtil.ToColor(ColorStringUtil.redFromat);
            consumeTip.color = ColorStringUtil.ToColor(ColorStringUtil.greenFromat);
            if (info.LimitBuyCount <= info.AlreadBuyTimes || !GameDocument.Instance.LuckRichManManager.GetActivity().IsCanBuyItem())
            {//已购买完
                btn_buy_ButtonEx.interactable = false;
            }
            else
            {
                btn_buy_ButtonEx.interactable = true;
            }
            List<RewardView> list = new List<RewardView>();
            RewardGrid_UIControlPool.UpdateList<RewardView, CommItem>(info.RewardList, (it) => it.OpenEffectByActivity());

            Started.gameObject.SetActive(info.IsStart);
            NotStarted_ButtonEx.gameObject.SetActive(!info.IsStart);
            if (info.IsStart)
            {
                //Mask.gameObject.SetActive(info.State == MissionStatusEnum.MseFinishedAndClaim || info.State == MissionStatusEnum.MseExpired);
                MseExpiredBtn_ButtonEx.gameObject.SetActive(info.IsExpired);
                TimeGroup.gameObject.SetActive(info.IsTimelimitMission);
            }
            else
            {
                TimeGroup.gameObject.SetActive(false);
                Mask.gameObject.SetActive(false);
            }
        }
        float time = 0.09f;
        float nowTime;
        public void OnUpdate()
        {
            if (Time.realtimeSinceStartup - nowTime > time)
            {
                RemainingTime.text = "(" + info.EndTimeRemain.ToStr(ShowTimeType.NotShowSeceond) + ")";
                nowTime = Time.realtimeSinceStartup;
            }

        }
        private void OnDataUpdated()
        {
            if (info != null)
            {
                UpdateView();
                UpdateDataAction?.Invoke();
            }
        }
    }

}

