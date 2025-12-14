using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class GeneralBuyItemActivityItem : UIControllerBase, IUIUpdator, ILoopListItem<IActivityBuyItem>, ILoopListItem<ActivityBuyItem>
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
        public UnityEngine.UI.Image consumeBar_Image;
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



        public Action UpdateDataAction;
        public Action<IActivityBuyItem> recvAction;
        private IActivityBuyItem info;
        List<long> pricList = new List<long>() { 0, 0, 0 };
        protected override void OnAwake()
        {
            MseExpiredBtn_Image.SetUIGray();
            btn_buy_ButtonEx.onClick.Add(OnBuy);
        }

        private void OnBuy()
        {
            if (pricList[2] == 0 || ResUtil.TryUseResNotShowTip(pricList))
                recvAction?.Invoke(info);
        }
        public void SetData(IActivityBuyItem data)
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
            discountText.text = CommonTools.GetDiscountStr(info.discount);//折扣
            pricList[0] = (int)info.Price.Type;
            pricList[1] = info.Price.Id;
            pricList[2] = info.Price.Num;
            Description.text = string.Format(GameDocument.Instance.StrLib[1341], info.LimitBuyCount - info.AlreadBuyTimes, info.LimitBuyCount);
            if (info.Price.Num == 0)
            {
                consumeBar_ConsumeBar.Hide();
                BuyText.text = GameDocument.Instance.StrLib[1343];
                btn_buy_Image.SetSprite(UISpriteLoader.UIBase._common_button_lv);
            }
            else
            {
                consumeBar_ConsumeBar.Show();
                consumeBar_ConsumeBar.SetRewardView(info.Price,false);
                BuyText.text = string.Empty;
                //BuyText.text = GameDocument.Instance.StrLib[1344];
                btn_buy_Image.SetSprite(UISpriteLoader.UIBase._common_button_huang_xiao);
            }
            if (info.LimitBuyCount <= info.AlreadBuyTimes)
            {//已购买完
                BuyText.text = GameDocument.Instance.StrLib[1345];
                consumeBar_ConsumeBar.Hide();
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

        public void SetData(ActivityBuyItem data)
        {
            SetData((IActivityBuyItem)data);
        }
    }

}

