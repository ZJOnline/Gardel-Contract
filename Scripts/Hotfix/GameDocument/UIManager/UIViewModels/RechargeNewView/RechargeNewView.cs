using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.UIControllerBase;
using GameClass.UI;

namespace ETHotfix
{

    public enum RechargeSelectType
    {
        Recharge,
        Privilege,
        Monthly,
        GiftPack,
        PrivilegeCard,
        VipShop,
    }
    /// <summary>
    /// ÆÁ±Î³äÖµ½Ó¿Ú
    /// </summary>
    public interface ILockPay {
        void LockPay();
    }
    [UIViewModel("RechargeNewView", EnumUIType.Page)]
    public partial class RechargeNewView : UIViewModelBase,ILockPay,IRevertableUI
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Charge;

        private RechargeController rechargeController;
        private PrivilegeController privilegeController;
        private MonthlyCardController monthlyCardController;
        private GiftPackController giftPackController;
        private PrivilegeCardController privilegeCardController;
        private VipShopController shopController;
        protected override void OnAwake()
        {
            back_ButtonEx.onClick.Add(() => { Hide(); });
            RechargeToogle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    onValueChanged(RechargeToogle_Toggle);
            });
            VipToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    onValueChanged(VipToggle_Toggle);
            });
            MonthToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    onValueChanged(MonthToggle_Toggle);
            });
            GiftToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    onValueChanged(GiftToggle_Toggle);
            });
            PrivilegeToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    onValueChanged(PrivilegeToggle_Toggle);
            });
            VipShopToggle_Toggle.onValueChanged.Add((isOn)=> 
            {
                if (isOn)
                {
                    onValueChanged(VipShopToggle_Toggle);
                }
            });
            LockPay();
        }

        private void onValueChanged(Toggle toggle)
        {
            if (rechargeController == null && toggle == RechargeToogle_Toggle)
            {
                rechargeController = CreateChildController<RechargeController>(AssetList.RechargeController, Content.transform);
                rechargeController.gameObject.SetActive(true);
            }
            else if (rechargeController != null)
            {
                rechargeController.gameObject.SetActive(toggle == RechargeToogle_Toggle);
            }

            if (privilegeController == null && toggle == VipToggle_Toggle)
            {
                privilegeController = CreateChildController<PrivilegeController>(AssetList.PrivilegeController, Content.transform);
                privilegeController.gameObject.SetActive(true);
            }
            else if (privilegeController != null)
            {
                privilegeController.gameObject.SetActive(toggle == VipToggle_Toggle);
            }

            if (monthlyCardController == null && toggle == MonthToggle_Toggle)
            {
                monthlyCardController = CreateChildController<MonthlyCardController>(AssetList.MonthlyCardController, Content.transform);
                monthlyCardController.gameObject.SetActive(true);
            }
            else if (monthlyCardController != null)
            {
                monthlyCardController.gameObject.SetActive(toggle == MonthToggle_Toggle);
            }

            if (GameDocument.Instance.ActivityManager.NewBeeGiftActivity != null && GameDocument.Instance.ActivityManager.NewBeeGiftActivity.State == Activity.EnumActivityState.Activiting)
            {
                if (giftPackController == null && toggle == GiftToggle_Toggle)
                {
                    giftPackController = CreateChildController<GiftPackController>(AssetList.GiftPackController, Content.transform);
                    giftPackController.gameObject.SetActive(true);
                }
                else if (giftPackController != null)
                {
                    giftPackController.gameObject.SetActive(toggle == GiftToggle_Toggle);
                }
            }

            if (privilegeCardController == null && toggle == PrivilegeToggle_Toggle)
            {
                privilegeCardController = CreateChildController<PrivilegeCardController>(AssetList.PrivilegeCardController, Content.transform);
                privilegeCardController.gameObject.SetActive(true);
            }
            else if (privilegeCardController != null)
            {
                privilegeCardController.gameObject.SetActive(toggle == PrivilegeToggle_Toggle);
            }

            if (shopController == null &&VipShopToggle_Toggle == toggle)
            {
                shopController = CreateChildController<VipShopController>(AssetList.VipShopController, Content.transform);
                shopController.gameObject.SetActive(true);
            }
            else if (shopController != null)
            {
                shopController.gameObject.SetActive(toggle == VipShopToggle_Toggle);
            }
        }

        protected override void OnShow()
        {
            goldCurrencyBar.SetType(GameManager.MoneyType.Diamond);
            diamondCurrencyBar.SetType(GameManager.MoneyType.Coupon);
            SetData(RechargeSelectType.Recharge);
            GiftToggle_Toggle.gameObject.SetActive(
                GameDocument.Instance.ActivityManager.NewBeeGiftActivity != null &&
                GameDocument.Instance.ActivityManager.NewBeeGiftActivity.State == Activity.EnumActivityState.Activiting);
        }




        public void SetData(RechargeSelectType rechargeSelectType)
        {
            switch (rechargeSelectType)
            {
                case RechargeSelectType.Recharge:
                    RechargeToogle_Toggle.isOn = true;
                    onValueChanged(RechargeToogle_Toggle);
                    break;
                case RechargeSelectType.Privilege:
                    VipToggle_Toggle.isOn = true;
                    onValueChanged(VipToggle_Toggle);
                    break;
                case RechargeSelectType.Monthly:
                    MonthToggle_Toggle.isOn = true;
                    onValueChanged(MonthToggle_Toggle);
                    break;
                case RechargeSelectType.GiftPack:
                    GiftToggle_Toggle.isOn = true;
                    onValueChanged(GiftToggle_Toggle);
                    break;
                case RechargeSelectType.VipShop:
                    VipShopToggle_Toggle.isOn = true;
                    onValueChanged(VipShopToggle_Toggle);
                    break;
                case RechargeSelectType.PrivilegeCard:
                    if (PrivilegeToggle_Toggle.isOn)
                    {
                        onValueChanged(PrivilegeToggle_Toggle);
                    }
                    else
                    {
                        PrivilegeToggle_Toggle.isOn = true;
                    }
                    break;
            }
        }

        public void LockPay()
        {
            if (GameDocument.Instance.GameConfig.islockpayment)
            {
                RechargeToogle_Toggle.gameObject.SetActive(false);
                MonthToggle_Toggle.gameObject.SetActive(false);
                GiftToggle_Toggle.gameObject.SetActive(false);
                queryBtn_ButtonEx.gameObject.SetActive(false);
                Text.text = GameDocument.Instance.StrLib[600];
            }
        }

        public void RevertUI()
        {
            goldCurrencyBar.SetType(GameManager.MoneyType.Diamond);
            diamondCurrencyBar.SetType(GameManager.MoneyType.Coupon);


        }
    }
}
