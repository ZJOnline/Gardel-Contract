using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class ActivityICItem : UIControllerBase
    {
        [UIFieldInit("TextTime")]
        public GameClass.UI.LocalizationTextEx TextTime;
        [UIFieldInit("LayoutDay")]
        public UnityEngine.UI.HorizontalLayoutGroup LayoutDay_HorizontalLayoutGroup;
        [UIFieldInit("LayoutDay")]
        public ETHotfix.UIControlPool LayoutDay_UIControlPool;
        [UIFieldInit("LayoutOther")]
        public UnityEngine.UI.HorizontalLayoutGroup LayoutOther_HorizontalLayoutGroup;
        [UIFieldInit("LayoutOther")]
        public ETHotfix.UIControlPool LayoutOther_UIControlPool;
        [UIFieldInit("ButtonBuy")]
        public CImage ButtonBuy_Image;
        [UIFieldInit("ButtonBuy")]
        public ButtonEx ButtonBuy_ButtonEx;
        [UIFieldInit("TextRMB")]
        public GameClass.UI.LocalizationText TextRMB;
        [UIFieldInit("ButtonGet")]
        public CImage ButtonGet_Image;
        [UIFieldInit("ButtonGet")]
        public ButtonEx ButtonGet_ButtonEx;
        [UIFieldInit("TextGet")]
        public GameClass.UI.LocalizationText TextGet;

        public string productId;

        private long activityId;
        private ItemCard config;

        protected override void OnAwake()
        {
            ButtonBuy_ButtonEx.onClick.Add(OnBuy);
            ButtonGet_ButtonEx.onClick.Add(OnGet);
        }

        protected override void OnShow()
        {

        }

        public void SetData(long _activityId, ItemCard _config)
        {
            activityId = _activityId;
            config = _config;
            if (config.buyreward != 0 && config.reward != 0)
            {
                var rewardconfig = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"][config.buyreward];
                if (rewardconfig != null)
                {
                    List<RewardView> list = new List<RewardView>();
                    for (int i = 0; i < rewardconfig.showreward.Count; i++)
                    {
                        list.Add(new RewardView(rewardconfig.showreward[i]));
                    }
                    LayoutOther_UIControlPool.UpdateList<RewardView, CommItem>(list);
                }
                rewardconfig = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"][config.reward];
                if (rewardconfig != null)
                {
                    List<RewardView> list = new List<RewardView>();
                    for (int i = 0; i < rewardconfig.showreward.Count; i++)
                    {
                        list.Add(new RewardView(rewardconfig.showreward[i]));
                    }
                    LayoutDay_UIControlPool.UpdateList<RewardView, CommItem>(list);
                }
            }

            if (GameDocument.Instance.ActivityManager.itemCardDic.ContainsKey(config.id))
            {
                ItemCardData data = GameDocument.Instance.ActivityManager.itemCardDic[config.id];
                TimeSpan span = CommonTools.TimestampToDateTime(data.Endtime) - CommonTools.ServerTime;
                TextTime.text = GameDocument.Instance.StrLib[1004] + ":" + span.ToAutoDHMS();
                //价格
                ButtonBuy_ButtonEx.gameObject.SetActive(false);
                ButtonGet_ButtonEx.gameObject.SetActive(true);
                productId = string.Empty;
                if(data.Today == 0)
                {
                    TextGet.text = GameDocument.Instance.StrLib[205];
                    ButtonGet_ButtonEx.interactable = true;
                }
                else
                {
                    TextGet.text = GameDocument.Instance.StrLib[72];
                    ButtonGet_ButtonEx.interactable = false;
                }
            }
            else
            {
                TextTime.text = "";
                //价格
                ButtonBuy_ButtonEx.gameObject.SetActive(true);
                ButtonGet_ButtonEx.gameObject.SetActive(false);
                switch (Defines.channelType)
                {
                    case GameClass.ChannelType.Firebase:
                        var Productid = GameDocument.Instance.RechargeManager.FindProductIdConfigById(config.rechargeproductid);
                        TextRMB.text = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(Productid);
                        break;
                    default:
                        TextRMB.text = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(config.rechargeproductid).ToString() + GameDocument.Instance.StrLib[8917];
                        break;
                }

            }
        }

        private void OnBuy()
        {
            if (!string.IsNullOrEmpty(productId))
            {
                GameDocument.Instance.RechargeManager.PurchaseByRechargeProductConfigId(config.rechargeproductid);
            }
            else
            {
                Debug.Log("productId is empty");
            }
        }

        private async void OnGet()
        {
            var response = await MessageSendHelper.CsClaimactivityreward(new CS_ClaimActivityReward { ActivityId = activityId, Index = config.id, BuyCount = 1 });
            if(response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
    }
}
