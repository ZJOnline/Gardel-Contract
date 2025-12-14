using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
namespace ETHotfix
{
    public class VipInfoController : UIControllerBase,ILockPay
    {
 
        [UIFieldInit("CurVipLevel")]
        public UnityEngine.UI.Text CurVipLevel_Text;
        [UIFieldInit("CurVipLevel")]
        public UnityEngine.UI.ContentSizeFitter CurVipLevel_ContentSizeFitter;
        [UIFieldInit("NeedVipExp")]
        public UnityEngine.UI.Text NeedVipExp_Text;
        [UIFieldInit("NeedVipExp")]
        public UnityEngine.UI.ContentSizeFitter NeedVipExp_ContentSizeFitter;
        [UIFieldInit("NextVIPLevel")]
        public UnityEngine.UI.Text NextVIPLevel_Text;
        [UIFieldInit("NextVIPLevel")]
        public UnityEngine.UI.ContentSizeFitter NextVIPLevel_ContentSizeFitter;
        [UIFieldInit("NextVIPLevel")]
        public ETHotfix.PaymentControlItem NextVIPLevel_PaymentControlItem;
        [UIFieldInit("VipExpSlider")]
        public UnityEngine.UI.Image VipExpSlider_Image;
        [UIFieldInit("VipExpSlider")]
        public UnityEngine.UI.Slider VipExpSlider_Slider;

        [UIFieldInit("MaxLevel")]
        public GameObject MaxLevel;

        [UIFieldInit("NeedText")]
        public GameObject NeedText;

        [UIFieldInit("NeedText")]
        public GameClass.UI.LocalizationText NeedText_LocalizationText;
        [UIFieldInit("NeedText")]
        public UnityEngine.UI.ContentSizeFitter NeedText_ContentSizeFitter;
        [UIFieldInit("MaxLevel")]
        public GameClass.UI.LocalizationText MaxLevel_LocalizationText;
        [UIFieldInit("MaxLevel")]
        public UnityEngine.UI.ContentSizeFitter MaxLevel_ContentSizeFitter;
        [UIFieldInit("ExpPercent")]
        public UnityEngine.UI.Text ExpPercent_Text;
        [UIFieldInit("ExpPercent")]
        public UnityEngine.UI.Outline ExpPercent_Outline;
        [UIFieldInit("ExpPercent")]
        public UnityEngine.UI.ContentSizeFitter ExpPercent_ContentSizeFitter;
        [UIFieldInit("CurVipLevelImageText")]
        public UnityEngine.UI.Text CurVipLevelImageText_Text;
        [UIFieldInit("CurVipLevelImageText")]
        public UnityEngine.UI.ContentSizeFitter CurVipLevelImageText_ContentSizeFitter;
        [UIFieldInit("CurVipLevelImageText")]
        public ETHotfix.PaymentControlItem CurVipLevelImageText_PaymentControlItem;
        [UIFieldInit("PayBtn")]
        public ButtonEx PayBtn_ButtonEx;
        [UIFieldInit("PayBtn")]
        public ETHotfix.PaymentControlItem PayBtn_PaymentControlItem;

        [UIFieldInit("CurVip")]
        public UnityEngine.GameObject CurVip;



        private List<VIPConfig> vipConfig;
        protected override void OnAwake()
        {
            vipConfig = GameDocument.Instance.PlayerManager.VipList;
            PayBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BuyVipExpView>();
            });
            LockPay();
        }
        protected override void OnShow()
        {
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;
            PlayerManager_OnVipLevelUpdate();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= PlayerManager_OnVipLevelUpdate;
        }

        protected virtual void PlayerManager_OnVipLevelUpdate()
        {
            var player = GameDocument.Instance.PlayerManager;
            CurVipLevel_Text.text = GameDocument.Instance.PlayerManager.VipLevel.ToString();
            CurVipLevelImageText_Text.text= GameDocument.Instance.PlayerManager.VipLevel.ToString();
            var next = ((player.VipLevel + 1) >= vipConfig.Count ? (vipConfig.Count - 1) : (player.VipLevel + 1));
            NeedText.SetActive(GameDocument.Instance.PlayerManager.VipLevel < next);
            MaxLevel.SetActive(GameDocument.Instance.PlayerManager.VipLevel == next);
            CurVip.SetActive(!(GameDocument.Instance.PlayerManager.VipLevel == next));
            //if (GameDocument.Instance.PlayerManager.VipLevel<next)
            {
                NextVIPLevel_Text.text = vipConfig[next].id.ToString();
                NeedVipExp_Text.text = ((player.NextNeedVipExp - player.CurVipExp)/GameDocument.Instance.RechargeManager.RechargeRatio).ToString();
                if ((player.VipLevel + 1) >= vipConfig.Count)
                {
                    VipExpSlider_Slider.value = 1;
                }
                else
                {
                    VipExpSlider_Slider.value = (player.CurVipExp - player.CurVipConfigExp) * 1.0f / (player.NextNeedVipExp - player.CurVipConfigExp);
                }
            }

            var needSumExp = player.NextNeedVipExp - player.CurVipConfigExp;
            if (needSumExp <= 0)
            {
                needSumExp = player.NextNeedVipExp;
            }
            ExpPercent_Text.text = $"{player.CurVipExp - player.CurVipConfigExp}/{needSumExp}";
        }

        public void LockPay()
        {
            if (GameDocument.Instance.GameConfig.islockpayment)
            {
                NeedText.gameObject.SetActive(false);
            }
        }
    }
}

