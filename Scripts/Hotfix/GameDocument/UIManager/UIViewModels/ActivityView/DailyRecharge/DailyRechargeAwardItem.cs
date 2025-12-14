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
using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// 每日充值
    /// </summary>
    public partial class DailyRechargeAwardItem : UIControllerBase, IUIPool<DailyRechargeData>
    {
        [UIFieldInit("normalItem")]
        public UnityEngine.GameObject normalItem;
        [UIFieldInit("LuxuryAwardItem")]
        public UnityEngine.GameObject LuxuryAwardItem;
        [UIFieldInit("button")]
        public ButtonEx button_ButtonEx;
        [UIFieldInit("button")]
        public SimpleRaycast button_SimpleRaycast;
        [UIFieldInit("normalEffect")]
        public UnityEngine.Animation normalEffect;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("currentDayTip")]
        public GameClass.UI.LocalizationText currentDayTip_LocalizationText;
        [UIFieldInit("currentDayTip")]
        public UnityEngine.UI.Outline currentDayTip_Outline;
        [UIFieldInit("raycast")]
        public SimpleRaycast raycast;



        const string normalAnimation = "ui_ttcz_baoxiang_01";
        const string canGetAwardAnimation = "ui_ttcz_baoxiang_02";
        const string openAnimation = "ui_ttcz_baoxiang_03";
        //是否是大奖
        bool isLuxuryAward = false;
        bool canGetAward;
        bool hasGetAward;
        DailyRechargeData data;
        DailyRechargeManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.DailyRechargeManager;
            button_ButtonEx.onClick.Add(OnClick);
        }


        bool isShowEffect = false;
        float effectTime = 0.8f;
        private async void OnClick()
        {
            if (canGetAward)
            {
                GetAward();
            }
            else
            {
                TreasureChestFloatTipView.PopTreasureChest(Input.mousePosition, TextAnchor.MiddleCenter, Vector2.zero, TreasureChestShowItemDatas, 0,null);
            }
        }
        bool isSending = false;
        public async void GetAward()
        {
            if (isSending)
                return;
            isSending = true;
            normalEffect.Play(openAnimation);
            await effectTime;
            await manager.CS_ClaimDayDayRechargeReward(1, data.index);
            isSending = false;
        }
        protected override void OnShow()
        {
            isSending = false;
            UpdateView();
            manager.RewardStateUpdate += Manager_RewardStateUpdate;
        }

        protected override void OnHide()
        {
            manager.RewardStateUpdate -= Manager_RewardStateUpdate;
        }

        private void Manager_RewardStateUpdate()
        {
            if (!isShowEffect)//需要显示特效时，不忙更新ui
                UpdateView();
        }

        List<GameManager.TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();
        public void PoolSetData(DailyRechargeData data)
        {
            this.data = data;
            //是否是大奖
            isLuxuryAward = manager.DayDayRecharge.RechargeReward.count - 1 == data.index;
            LuxuryAwardItem.SetActive(isLuxuryAward);
            normalItem.SetActive(!isLuxuryAward);
            if (isLuxuryAward)
            {
                CommItem_CommItem.SetRewardView(data.RewardViews[0]);
            }
            else
            {

            }
            TreasureChestShowItemDatas.Clear();
            foreach (var it in data.RewardViews)
            {
                TreasureChestShowItemDatas.Add(new TreasureChestShowItemData(it, TreasureChestTag.None, it.Num, it.Num));
            }
            UpdateView();
        }
        void UpdateView()
        {
            if (data == null)
                return;
            hasGetAward = false;
            canGetAward = false;
            currentDayTip_LocalizationText.gameObject.SetActive(false);
            if (manager.DayDayRecharge.ClaimedRechargeIndex.Contains(data.index))
            {//已领取
                hasGetAward = true;
                if (isLuxuryAward)
                {
                    CommItem_CommItem.CloesEffect();
                }
                else
                {
                    normalEffect.StopAnimationInLast(openAnimation);
                }
            }
            else if (manager.DayDayRecharge.CanClaimRechargeIndex.Contains(data.index))
            {//能够领取
                canGetAward = true;
                if (isLuxuryAward)
                {
                    CommItem_CommItem.OpenEffectByActivity();
                }
                else
                {
                    normalEffect.Play(canGetAwardAnimation);
                }
            }
            else
            {
                if (data.index == manager.DayDayRecharge.ShowRewardIndex)
                {
                    currentDayTip_LocalizationText.gameObject.SetActive(true);
                }
                if (isLuxuryAward)
                {
                    CommItem_CommItem.CloesEffect();
                }
                else
                {
                    normalEffect.Play(normalAnimation);
                }
            }
            raycast.gameObject.SetActive(!isLuxuryAward || canGetAward);

        }
    }
}