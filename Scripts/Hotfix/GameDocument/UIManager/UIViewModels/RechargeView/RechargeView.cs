using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using Excel;
using GPPlatform;
using static GPPlatform.AntiAddictController;
using ETHotfix.GameManager;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("RechargeView", EnumUIType.Window)]
    public partial class RechargeView : UIViewModelBase
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Charge;
        protected override void OnAwake()
        {
            back_ButtonEx.onClick.Add(() => { Hide(); });
            goldCurrencyBar.SetType(GameManager.MoneyType.Gold);
            diamondCurrencyBar.SetType(GameManager.MoneyType.Coupon);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.RechargeManager.OnRechargeUpdate += RechargeManager_OnRechargeUpdate;
            //GameDocument.Instance.PlayerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;

            RechargeManager_OnRechargeUpdate();
            //  PlayerManager_OnVipLevelUpdate();

        }

        private void RechargeManager_OnRechargeUpdate()
        {
            var configs = GameDocument.Instance.RechargeManager.RechargeClientInfos.Where(s => s.rechargeType == 0 || s.rechargeType == 1 && CommonTools.ServerTime >= s.beginTime && CommonTools.ServerTime <= s.endTime).ToList();
            configs = configs.OrderByDescending(s => s.rechargeType * 10000 + 1000.0 / s.NumberOfDiamonds).ToList();
            ScrollView_LoopListView.UpdateList<RechargeClientInfo, RechargeViewItem>(this, configs, (item) =>
            {
                item.Clickaction = ClickPayRechargeViewItem;
            });
        }

        //private void PlayerManager_OnVipLevelUpdate()
        //{
        //    var player = GameDocument.Instance.PlayerManager;
        //    CurVipLevel_Text.text = GameDocument.Instance.PlayerManager.VipLevel.ToString();
        //    var next = ((player.VipLevel + 1) >= vipConfig.Count ? (vipConfig.Count - 1) : (player.VipLevel + 1));
        //    NextVIPLevel_Text.text = vipConfig[next].id.ToString();
        //    NeedVipExp_Text.text = (player.NextNeedVipExp - player.CurVipExp).ToString();
        //    if ((player.VipLevel + 1) >= vipConfig.Count)
        //    {
        //        VipExpSlider_Slider.value = 1;
        //    }
        //    else
        //    {
        //        VipExpSlider_Slider.value = (player.CurVipExp - player.CurVipConfigExp) * 1.0f / (player.NextNeedVipExp - player.CurVipConfigExp);
        //    }
        //}

        public void ClickPayRechargeViewItem(RechargeClientInfo recharge)
        {

            GameDocument.Instance.RechargeManager.Purchase(recharge);

        }



        protected override void OnHide()
        {
            // GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= PlayerManager_OnVipLevelUpdate;
            GameDocument.Instance.RechargeManager.OnRechargeUpdate -= RechargeManager_OnRechargeUpdate;
        }

        public void SetMaskShow(bool flag)
        {
            Mask.gameObject.SetActive(flag);
        }

        protected override void OnWillShow() { }

        protected override async ETTask OnWillHide() { }
    }



}
