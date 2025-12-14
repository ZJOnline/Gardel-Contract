using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("FeatUnlockView", EnumUIType.Window)]
    public partial class FeatUnlockView : UIViewModelBase, IRevertableUI
    {
        public string ProductId;

        public FeatInfo FeatInfo;
        public void RevertUI()
        {
            BuyBtn_ButtonEx.interactable = FeatInfo.State == FeatManager.EnumFeatServiceState.Normal;
        }

        protected override void OnAwake()
        {
            ProductId = string.Empty;
            btn_close_ButtonEx.onClick.Add(Hide);
            BuyBtn_ButtonEx.onClick.Add(OnClickBuyButton);
            //ProductId = GameDocument.Instance.RechargeManager.FindProductIdConfigById(GameDocument.Instance.GameConfig.featspricerechargeproductid);
            //consumeBar_ConsumeBar.SetRewardView(GameDocument.Instance.FeatManager.BuyExtraPrice, true, true);
        }

        protected override void OnShow()
        {
            
        }

        public void SetData(FeatInfo ifeatInfo)
        {
            FeatInfo = ifeatInfo;
            BuyBtn_ButtonEx.interactable = FeatInfo.State == FeatManager.EnumFeatServiceState.Normal;
            ProductId = GameDocument.Instance.RechargeManager.FindProductIdConfigById(ifeatInfo.Rechargeproductid);
            GameDocument.Instance.FeatManager.GetExtraBonusWhenBuyExtra(ifeatInfo.FeatType,
                out List<RewardView> allExtraBonus,
                out List<RewardView> canClaimBonus);
       
            ImmateBonus_FeatUnlockView_RewardList.SetData(allExtraBonus);
            UnlockBonus_FeatUnlockView_RewardList.SetData(canClaimBonus);
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Firebase:
                    var Productid = GameDocument.Instance.RechargeManager.FindProductIdConfigById(ifeatInfo.Rechargeproductid);
                    BtnRmbTxt_LocalizationText.text = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(Productid);
                    break;
                default:
                    BtnRmbTxt_LocalizationText.text = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(ifeatInfo.Rechargeproductid).ToString() + GameDocument.Instance.StrLib[8917];
                    break;
            }

        }

        private async void OnClickBuyButton()
        {
            //var response = await GameDocument.Instance.FeatManager.BuyExtra();
            //if (response)
            //    Hide();
            if (!string.IsNullOrEmpty(ProductId)&& FeatInfo!=null)
            {
                GameDocument.Instance.RechargeManager.PurchaseByRechargeProductConfigId(FeatInfo.Rechargeproductid);
            }
            else
            {
                Debug.Log("productId is empty");
            }
        }
    }
}
