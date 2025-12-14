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
    [UIViewModel("TreasureTowerView", EnumUIType.Window)]
    public partial class TreasureTowerView : UIViewModelBase
    {
        DailyFirstRechargeManager manager;
        List<TreasureTowerItem> treasureTowerItems = new List<TreasureTowerItem>();
        private bool isEffectEnd = true;
        const string idleName = "ui_baozangta_002_00";
        const string effectName = "ui_baozangta_002_01";
        List<int> tempEarnedReward = new List<int>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.DailyFirstRechargeManager;
            Btn_Close.onClick.Add(OnClose);
            Btn_huntTreasure_ButtonEx.onClick.Add(OnHunt);
            PyramidLayout_UIControlPool.UpdateList<RewardView, TreasureTowerItem>(manager.TowerRewards, (s) => treasureTowerItems.Add(s));

        }

        private void OnHunt()
        {
            if (isEffectEnd)
                manager.CS_RandomDailyFirstRechargeReward();
        }
        protected override void OnClickMask()
        {
            OnClose();
        }
        private void OnClose()
        {
            Hide();
            GameDocument.Instance.UIManager.ShowUI<DailyFirstRechargeView>();
        }

        protected override void OnShow()
        {
            tempEarnedReward = manager.SeverData.EarnedReward.ToList();
            manager.ExploreAction += Manager_ExploreAction;
            UpdateView();
        }

        private void Manager_ExploreAction(int index)
        {
            PlayAniamtion(index);
        }
        void PlayAniamtion(int endIndex)
        {
            List<TreasureTowerItem> items = new List<TreasureTowerItem>();
            int index = 0;
            bool isFind = false;
            for (int i = 0; i < treasureTowerItems.Count; i++)
            {
                if (!tempEarnedReward.Contains(i))
                {
                    items.Add(treasureTowerItems[i]);
                    if (!isFind)
                    {
                        if (endIndex == i)
                        {
                            isFind = true;
                        }
                        else
                        {
                            index++;
                        }
                    }
                }
                treasureTowerItems[i].SetMaskEnable(true);//动画开始 开起遮罩
            }
            tempEarnedReward = manager.SeverData.EarnedReward.ToList();
            isEffectEnd = false;
            fireEffect.Play(effectName);
            LaoHuJiEffectUtils.RandomPlayEffect(index, items, async (it) =>
            {
                await it.ShowGetAwardEffect();
                if (items.Count == 1)
                {
                    it.ChoesItem(false);
                }
                it.IsAlreadyOwned = true;
                isEffectEnd = true;
                fireEffect.Play(idleName);
                CommGetView.Invoke(new List<RewardView>() { manager.TowerRewards[endIndex] }).HideAction = () =>
                {
                    UpdateView();
                };

            }, (it) =>
            {
                AudioManager.PlaySound(137);
            }, 2, 5, 10);
        }

        protected override void OnHide()
        {
            manager.ExploreAction -= Manager_ExploreAction;
            LaoHuJiEffectUtils.StopEffect(false);
            isEffectEnd = true;
        }
        void UpdateView()
        {
            RemainingTimes.text = manager.SeverData.ExploreTime.ToString();
            for (int i = 0; i < treasureTowerItems.Count; i++)
            {
                treasureTowerItems[i].IsAlreadyOwned = manager.SeverData.EarnedReward.Contains(i);
                treasureTowerItems[i].HideEffect();//关闭遮罩
            }
            Btn_huntTreasure_ButtonEx.interactable = manager.SeverData.ExploreTime > 0;
        }
    }
}