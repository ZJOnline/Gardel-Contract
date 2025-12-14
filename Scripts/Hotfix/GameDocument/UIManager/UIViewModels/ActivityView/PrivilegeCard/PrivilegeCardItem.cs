using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class PrivilegeCardItem : UIControllerBase
    {
        [UIFieldInit("ImageIcon")]
        public CImage ImageIcon;
        [UIFieldInit("LayoutItem")]
        public UnityEngine.UI.HorizontalLayoutGroup LayoutItem_HorizontalLayoutGroup;
        [UIFieldInit("LayoutItem")]
        public ETHotfix.UIControlPool LayoutItem_UIControlPool;
        [UIFieldInit("BuyBtn")]
        public CImage BuyBtn_Image;
        [UIFieldInit("BuyBtn")]
        public ButtonEx BuyBtn_ButtonEx;
        [UIFieldInit("BtnRmbTxt")]
        public GameClass.UI.LocalizationText BtnRmbTxt_LocalizationText;
        [UIFieldInit("BtnRmbTxt")]
        public UnityEngine.UI.ContentSizeFitter BtnRmbTxt_ContentSizeFitter;
        [UIFieldInit("TextDesc")]
        public GameClass.UI.LocalizationTextEx TextDesc;

        public string productId = string.Empty;
        private PrivilegedCardCfg config;

        protected override void OnAwake()
        {
            BuyBtn_ButtonEx.onClick.Add(OnBuy);
        }

        protected override void OnShow()
        {
        }

        public void SetData(PrivilegedCardCfg _config)
        {
            config = _config;
            List<RewardView> rvlist = new List<RewardView>();
            for (int i = 0; i < config.instantreward.Count; i++)
            {
                rvlist.Add(new RewardView(config.instantreward[i]));
            }
            LayoutItem_UIControlPool.UpdateList<RewardView, CommItem>(rvlist);
            string desc = "";
            for (int i = 0; i < config.addcount.Count; i++)
            {
                desc += GetDesc(config.addcount[i]);
            }
            desc = desc.TrimEnd('\n');
            TextDesc.text = desc;
            if (GameDocument.Instance.MonthlyCardManager.privilegeCardDic.ContainsKey(config.id))
            {
                //已经购买了
                productId = string.Empty;
                BtnRmbTxt_LocalizationText.text = GameDocument.Instance.StrLib[9002];
            }
            else
            {
                productId = GameDocument.Instance.RechargeManager.FindProductIdConfigById(config.rechargeproductid);
                switch (Defines.channelType)
                {
                    case GameClass.ChannelType.Firebase:
                        BtnRmbTxt_LocalizationText.text = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(productId);
                        break;
                    default:
                        BtnRmbTxt_LocalizationText.text = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(config.rechargeproductid).ToString() + GameDocument.Instance.StrLib[8917];
                        break;
                }
            }
        }

        private string GetDesc(List<int> list)
        {
            if (list.Count < 2)
            {
                return "";
            }
            int type = list[0];
            int num = list[1];
            string str = "";
            switch (type)
            {
                case (int)PrivilegedCardFunction.PcfFreeOnHook:
                    str = string.Format(GameDocument.Instance.StrLib[7932]/*"{0}次免费挂机副本领取"*/, num) + "\n";
                    break;
                case (int) PrivilegedCardFunction.PcfExOnHookTimes:
                    str = string.Format(GameDocument.Instance.StrLib[7933]/*"{0}次额外挂机领取购买次数"*/, num) + "\n";
                    break;
                case (int)PrivilegedCardFunction.PceResCopyBuyTime:
                    str = string.Format(GameDocument.Instance.StrLib[7934]/*"资源副本额外{0}次购买次数"*/, num) + "\n";
                    break;
            }
            return str;
        }

        private void OnBuy()
        {
            if (!string.IsNullOrEmpty(productId))
            {
                GameDocument.Instance.RechargeManager.PurchaseByRechargeProductConfigId(config.rechargeproductid);
            }
        }
    }
}
