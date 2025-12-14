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
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("RuneTreasureView", EnumUIType.Page)]
    public partial class RuneTreasureView : UIViewModelBase, IUIUpdator, IRevertableUI
    {
        public override CommonTools.BroadcastType broadcastType => CommonTools.BroadcastType.EMS_RuneTrueTreasure;
        RuneTreasureManager manager;
        public List<RewardView> notLimitedPoolRewards = new List<RewardView>();
        public List<RewardView> limitedPoolRewards = new List<RewardView>();
        const int showPoolMax = 5;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneTreasureManager;
            //KeyCurrencyBar.SetType(MoneyType.Item, null, manager.RuneTreasureCfg.drawprice[1]);
            RuneStageReward.Init(manager);
            AddBtnListen();
        }

        protected override void OnShow()
        {
            EventManager.Dispatch(HotfixEventId.RuneTreasureLookRedPoint);//查看红点
            UpdateView();
            manager.DrawRuneTreasureAction += Manager_DrawRuneTreasureAction;
            GameDocument.Instance.BagManager.OnBagUpdate += BagManager_OnBagUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
        }


        protected override void OnHide()
        {
            manager.DrawRuneTreasureAction -= Manager_DrawRuneTreasureAction;
            GameDocument.Instance.BagManager.OnBagUpdate -= BagManager_OnBagUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= PlayerManager_OnMoneyUpdate;
        }

        void AddBtnListen()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);
            Btn_LookInfo_ButtonEx.onClick.Add(OnLookRunePool);
            oneBtn_ButtonEx.onClick.Add(OnOneDraw);
            tenBtn_ButtonEx.onClick.Add(OnTenDraw);
            Btn_shop_ButtonEx.onClick.Add(OnShowShop);
            Btn_welfare_ButtonEx.onClick.Add(OnShowWelfare);
        }


        private void BagManager_OnBagUpdate()
        {
            RefreshCurrencyBar();
        }

        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == MoneyType.Diamond)
            {
                RefreshCurrencyBar();
            }
        }
        private void OnShowWelfare()
        {
            GameDocument.Instance.UIManager.ShowUI<RuneWelfareView>();
        }

        private void OnShowShop()
        {
            GameDocument.Instance.UIManager.ShowUI<RuneTreasureShopView>();
        }

        private void OnOneDraw()
        {
            manager.TryDrawRuneTreasure(1);
        }

        private void OnTenDraw()
        {
            manager.TryDrawRuneTreasure(10);
        }

        private void OnLookRunePool()
        {
            GameDocument.Instance.UIManager.ShowUI<RunePoolView>();
        }

        private void UpdateView()
        {
            limitedPoolRewards.Clear();
            notLimitedPoolRewards.Clear();
            int n = 0;
            for (int i = 0; i < manager.RuneTreasurePools.Count; i++)
            {
                RandomReward reward = manager.RuneTreasurePools[i].Reward;
                RewardView rewardView = new RewardView(reward.RewardType, reward.Id, reward.Count);
                if (manager.RuneTreasurePools[i].Limited)
                {
                    limitedPoolRewards.Add(rewardView);
                }
                else
                {
                    if (n < showPoolMax)
                    {
                        notLimitedPoolRewards.Add(rewardView);//非限定奖励只显示固定个数
                        n++;
                    }
                }
            }

            RuneTreasurePoolList_UIControlPool.UpdateList<RewardView, CommItem>(notLimitedPoolRewards);

            if (LimitCommItems.Count != limitedPoolRewards.Count)
            {
                Debug.LogError($"策划大大 配置限定奖励{limitedPoolRewards.Count}个!=界面显示个数{LimitCommItems.Count}");
            }
            for (int i = 0; i < LimitCommItems.Count; i++)
            {
                if (limitedPoolRewards.Count > i)
                {
                    LimitCommItems[i].SetData(limitedPoolRewards[i]);
                    raritys[i].SetSprite(limitedPoolRewards[i].Quality.GetRarityInfo().Cfg.bubblebg);
                }
            }
            RefreshCurrencyBar();
        }

        private void Manager_DrawRuneTreasureAction()
        {
            UpdateView();
        }

        public void RefreshCurrencyBar()
        {
            int itemId = manager.RuneTreasureCfg.drawprice[1];
            int dimaondPrice = manager.RuneTreasureCfg.keyprice[2];
            var res1 = ResUtil.GetNeedReplaceDaimondRes(1, itemId, dimaondPrice, false, false);
            var res2 = ResUtil.GetNeedReplaceDaimondRes(10, itemId, dimaondPrice, false, false);
            if (res1.ItemCount > 0)
            {
                oneConsum_ConsumeBar.SetItemInfo(itemId, res1.ItemCount);
            }
            else
            {
                oneConsum_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, res1.ReplaceResCount);
            }

            if (res2.ItemCount > 0)
            {
                tenConsumItem_ConsumeBar.Show();
                tenConsumItem_ConsumeBar.SetItemInfo(itemId, res2.ItemCount);
            }
            else
            {
                tenConsumItem_ConsumeBar.Hide();
            }
            if (res2.ReplaceResCount > 0)
            {
                tenConsumDiamond_ConsumeBar.Show();
                tenConsumDiamond_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, res2.ReplaceResCount);
            }
            else
            {
                tenConsumDiamond_ConsumeBar.Hide();
            }

        }

        public void OnUpdate()
        {
            if (manager.Activity != null)
            {
                countDownText.text = manager.Activity.GetTimeDescript();
            }
        }

        public void RevertUI()
        {
            UpdateView();
            RuneTreasureRecordPanel_RuneTreasureRecordPanel.UpdateRecord();
            RuneStageReward.UpdateView();
        }
    }
}