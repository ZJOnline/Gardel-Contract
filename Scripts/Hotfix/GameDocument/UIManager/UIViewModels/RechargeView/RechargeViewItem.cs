using Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using GameClass;
using GameClass.UI;
using GPCommon;

namespace ETHotfix
{
    public class RechargeViewItem : UIControllerBase, ILoopListItem<RechargeClientInfo>
    {
        [UIFieldInit("di")]
        public ButtonEx diBtn;
        [UIFieldInit("Rmb")]
        public Text Rmb;
        [UIFieldInit("Number")]
        public Text Number;
        [UIFieldInit("GiftText")]
        public Text GiftText;
        [UIFieldInit("ResIcon")]
        public Image ResIcon;
        [UIFieldInit("recommend")]
        public Image recommend;
        [UIFieldInit("recommendText")]
        public Text recommendText;

        [UIFieldInit("recommend2")]
        public GameObject recommend2;
        [UIFieldInit("recommendDay")]
        public Text recommendDay;
        [UIFieldInit("soldOut")]
        public Image soldOut;

        [UIFieldInit("RebateNode")]
        public UnityEngine.GameObject RebateNode;
        [UIFieldInit("RebateText")]
        public LinkImageText RebateText;


        public Action<RechargeClientInfo> Clickaction;
        private RechargeClientInfo recharge;
        protected override void OnAwake()
        {
            diBtn.onClick.Add(() =>
            {
                if (recharge.soldOut == false)
                {
                    Clickaction?.Invoke(recharge);
                }
            });
        }
        public void SetData(RechargeClientInfo data)
        {
            if (data != null)
            {
                string tips = string.Empty;

                switch (Defines.channelType)
                {
                    case GameClass.ChannelType.Firebase:
                       var Productid= GameDocument.Instance.RechargeManager.FindProductIdConfigById(data.rechargeProductId);
                        tips = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(Productid);
                        break;
                    default:
                        tips = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(data.RechargeId).ToString() + GameDocument.Instance.StrLib[8917];
                        break;
                }
                Rmb.text = string.IsNullOrEmpty(tips) ? GameDocument.Instance.StrLib[data.rechargeAmountName] : tips;
                recharge = data;
                ResIcon.SetSprite(data.ImagRes, true);
                Number.text = $"{data.NumberOfDiamonds}{GameDocument.Instance.StrLib[133]}";
                recommend.gameObject.SetActive(data.GiftDiamonds != 0);
                GiftText.gameObject.SetActive(data.GiftDiamonds != 0);
                soldOut.gameObject.SetActive(data.soldOut);
                if (data.GiftDiamonds != 0)  //4001剩余{0}天 4002限购{0}次  268 首冲翻倍
                {
                    recommendText.text = data.GiftDiamonds == data.NumberOfDiamonds ? GameDocument.Instance.StrLib[268] : string.Format(GameDocument.Instance.StrLib[4002], 1);
                    //}
                    //else
                    //{
                    GiftText.text = string.Format(GameDocument.Instance.StrLib[4000], data.GiftDiamonds);
                }
                recommend2.gameObject.SetActive(data.rechargeType == 1);
                recommendDay.text = string.Format(GameDocument.Instance.StrLib[4001], (data.endTime - CommonTools.ServerTime).Days);
                
                int rebateDiamond = 0;
                if (GameDocument.Instance.ActivityManager.RechargeRebateActivity != null)
                {
                    rebateDiamond += (int) (data.NumberOfDiamonds *
                                    (GameDocument.Instance.ActivityManager.RechargeRebateActivity.RebateRate / 100.0f));
                }

                if (GameDocument.Instance.LuckRichManManager.GetRebate() > 0)
                {
                    rebateDiamond += (int)(data.NumberOfDiamonds * (GameDocument.Instance.LuckRichManManager.GetRebate()/100.0f));
                }
                RebateNode.gameObject.SetActiveEx(rebateDiamond > 0);
                if (rebateDiamond > 0)
                {
                    RebateText.text = $"{GameDocument.Instance.StrLib[2858]}{rebateDiamond.IntToString()}";
                }
            }
        }
    }
}
