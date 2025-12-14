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
    public partial class DailyRechargeActivityPage : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("DailyRewardBtn")]
        public UnityEngine.UI.Image DailyRewardBtn_Image;
        [UIFieldInit("DailyRewardBtn")]
        public ButtonEx DailyRewardBtn_ButtonEx;
        [UIFieldInit("Tip")]
        public GameClass.UI.LocalizationText Tip;
        [UIFieldInit("showAwards")]
        public ETHotfix.UIControlPool showAwards_UIControlPool;
        [UIFieldInit("showAwards")]
        public UnityEngine.UI.HorizontalLayoutGroup showAwards_HorizontalLayoutGroup;
        [UIFieldInit("showAwards")]
        public UnityEngine.UI.ContentSizeFitter showAwards_ContentSizeFitter;
        [UIFieldInit("showAwards")]
        public UnityEngine.UI.LayoutElement showAwards_LayoutElement;
        [UIFieldInit("GetAwardBtn")]
        public UnityEngine.UI.Image GetAwardBtn_Image;
        [UIFieldInit("GetAwardBtn")]
        public ButtonEx GetAwardBtn_ButtonEx;
        [UIFieldInit("AdvertisingTip")]
        public GameClass.UI.LocalizationText AdvertisingTip;
        [UIFieldInit("countDownText")]
        public UnityEngine.UI.Text countDownText;
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider_Slider;
        [UIFieldInit("progressSlider")]
        public SimpleRaycast progressSlider_SimpleRaycast;
        [UIFieldInit("Points")]
        public UnityEngine.UI.GridLayoutGroup Points_GridLayoutGroup;
        [UIFieldInit("Points")]
        public ETHotfix.UIControlPool Points_UIControlPool;
        [UIFieldInit("GetAwardBtnText")]
        public GameClass.UI.LocalizationText GetAwardBtnText;
        [UIFieldInit("canGetAwardRed")]
        public UnityEngine.GameObject canGetAwardRed;




        DailyRechargeManager manager;
        Activity activityInfo => GameDocument.Instance.ActivityManager.DailyRechargeActivity;
        DayDayRecharge DayDayRecharge => GameDocument.Instance.DailyRechargeManager.DayDayRecharge;
        int ShowRewardIndex
        {
            get
            {
                int max = DayDayRecharge.RechargeReward.count - 2;
                int min = 0;
                return Mathf.Clamp(DayDayRecharge.ShowRewardIndex, min, max);
            }
        }
        public float sliderWidth;
        float progressOffset = -0.02f;
        int itemWidth;

        protected override void OnAwake()
        {
            RectTransform rectTransform = progressSlider_Slider.transform as RectTransform;
            if (rectTransform != null)
            {
                sliderWidth = rectTransform.rect.width;
            }
            itemWidth = (int)Points_GridLayoutGroup.cellSize.x;
            manager = GameDocument.Instance.DailyRechargeManager;
            DailyRewardBtn_ButtonEx.onClick.Add(OnDailyRewardClick);
            GetAwardBtn_ButtonEx.onClick.Add(OnGetAwardClick);
            if (DayDayRecharge != null)
            {
                InitAwards();
            }
            else
            {
                Debug.LogError("DailyRechargeActivity is null");
            }
        }
        void InitAwards()
        {
            int awardsCount = DayDayRecharge.RechargeReward.count - 1;
            int space = (int)(sliderWidth / awardsCount) - itemWidth;
            Points_GridLayoutGroup.spacing = new Vector2(space, 0);
            Points_UIControlPool.UpdateList<DailyRechargeData, DailyRechargeAwardItem>(manager.RechargeDatas);
        }
        public bool IsLastDay(int index)
        {
            return index >= (DayDayRecharge.RechargeReward.count - 2);
        }
        public float GetProgress(int index)
        {
            if (IsLastDay(index))
            {
                index = DayDayRecharge.RechargeReward.count - 1;
            }
            float length = (itemWidth + Points_GridLayoutGroup.spacing.x) * index;
            return (length / sliderWidth) + progressOffset;
        }
        private void OnGetAwardClick()
        {
            if (DayDayRecharge.CanClaimRechargeIndex.Contains(ShowRewardIndex))//是否可以领取
            {
                Points_UIControlPool.GetItemByIndex<DailyRechargeAwardItem>(ShowRewardIndex).GetAward();
            }
            else//不可以领取前往充值
            {
                TargetManager.GoToView(TargetView.Recharge);
            }
        }

        private void OnDailyRewardClick()
        {
            manager.CS_ClaimDayDayRechargeReward(0, ShowRewardIndex);
        }

        protected override void OnShow()
        {
            manager.RechargeUpdateAction += Manager_RechargeUpdateAction;
            manager.RewardStateUpdate += Manager_RewardStateUpdate;
            UpdateView();
        }
        protected override void OnHide()
        {
            manager.RechargeUpdateAction -= Manager_RechargeUpdateAction;
            manager.RewardStateUpdate -= Manager_RewardStateUpdate;
        }
        private void Manager_RewardStateUpdate()
        {
            UpdateView();
        }

        private void Manager_RechargeUpdateAction()
        {
            if (!DayDayRecharge.ClaimedRechargeIndex.Contains(ShowRewardIndex))
            {
                //今日已充值{0}元，再充值{1}即可领取价值{2}的魔晶
                AdvertisingTip.text = string.Format(DayDayRecharge.AdMessage, DayDayRecharge.TodayRecharge, Mathf.Max(0, DayDayRecharge.DailyRechargeNeed - DayDayRecharge.TodayRecharge), DayDayRecharge.RewardWorth[ShowRewardIndex]);
            }
        }
        void UpdateView()
        {
            //DailyRewardBtn_ButtonEx.gameObject.SetActive(!DayDayRecharge.ClaimTodayFree);
            Tip.text = activityInfo.ActivityDescrib;
            if (DayDayRecharge.ClaimedRechargeIndex.Contains(ShowRewardIndex))
            {
                var count = DayDayRecharge.RechargeReward.count;
                bool isGetAllAward = true;
                for (int i = 0; i < count; i++)
                {
                    if (!DayDayRecharge.ClaimedRechargeIndex.Contains(i))
                    {
                        isGetAllAward = false;
                        break;
                    }
                }
                if (isGetAllAward)
                {
                    AdvertisingTip.text = GameDocument.Instance.StrLib[1778];
                }
                else
                {
                    AdvertisingTip.text = GameDocument.Instance.StrLib[1777];
                }
                GetAwardBtn_ButtonEx.interactable = false;
                GetAwardBtnText.text = GameDocument.Instance.StrLib[72];
                canGetAwardRed.gameObject.SetActive(false);
            }
            else
            {
                GetAwardBtn_ButtonEx.interactable = true;
                //今日已充值{0}元，再充值{1}即可领取价值{2}的魔晶
                AdvertisingTip.text = string.Format(DayDayRecharge.AdMessage, DayDayRecharge.TodayRecharge, Mathf.Max(0, DayDayRecharge.DailyRechargeNeed - DayDayRecharge.TodayRecharge), DayDayRecharge.RewardWorth[ShowRewardIndex]);
                if (DayDayRecharge.CanClaimRechargeIndex.Contains(ShowRewardIndex))//是否可以领取
                {
                    GetAwardBtnText.text = GameDocument.Instance.StrLib[205];
                    canGetAwardRed.gameObject.SetActive(true);
                }
                else
                {
                    GetAwardBtnText.text = GameDocument.Instance.StrLib[8];
                    canGetAwardRed.gameObject.SetActive(false);
                }
            }
            showAwards_UIControlPool.UpdateList<RewardView, CommItem>(manager.RewardViews[ShowRewardIndex], (s) =>
            {
                if (DayDayRecharge.ClaimedRechargeIndex.Contains(ShowRewardIndex))
                {
                    s.CloesEffect();
                }
                else
                {
                    s.OpenEffectByActivity();
                }
            });
            progressSlider_Slider.value = GetProgress(ShowRewardIndex);
        }
        int TestIndex = 0;
        public void OnUpdate()
        {
            if (activityInfo != null)
                countDownText.text = activityInfo.GetStateRelativeTimeSpan().GetACTEndCountDown();
            //if (Input.GetKeyDown(KeyCode.A))
            //{
            //    progressSlider_Slider.value = GetProgress(TestIndex);
            //    TestIndex++;
            //    TestIndex = TestIndex % DayDayRecharge.RechargeReward.count;
            //}
        }
    }
}