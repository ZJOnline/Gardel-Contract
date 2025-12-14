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
    [UIViewModel("DailyFirstRechargeView", EnumUIType.Window)]
    public partial class DailyFirstRechargeView : UIViewModelBase
    {
        DailyFirstRechargeManager manager;
        List<RewardView> rewards = new List<RewardView>();
        List<UIPoint> Points = new List<UIPoint>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.DailyFirstRechargeManager;
            Btn_BigYellow_ButtonEx.onClick.Add(OnRechargeClick);
            Btn_Close.onClick.Add(Hide);
            BtnTower_ButtonEx.onClick.Add(OnShowTower);

            foreach (var it in manager.ExtraTimesDay)
            {
                Points.Add(new UIPoint(it));
            }
            PointAndProgressPanel.InitAwards<UIPoint, DailyFirstRechargePoint>(manager.SeverData.RechargeDays, Points, null);
        }

        private void OnShowTower()
        {
            Hide();
            GameDocument.Instance.UIManager.ShowUI<TreasureTowerView>();
        }

        private void OnRechargeClick()
        {
            switch (manager.SeverData.State)
            {
                case PayActivityStateEnum.BseFinish:

                    break;
                case PayActivityStateEnum.PasNotActive:
                    TargetManager.GoToView(TargetView.Recharge);
                    break;
                case PayActivityStateEnum.PasSignOn:
                    manager.CS_ClaimDailyFirstRechargeFree();
                    break;
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ActivityManager.LookActivity(GameDocument.Instance.ActivityManager.DailyFirstRechagrgeActivity);
            manager.UpdateAction += Manager_UpdateAction;
            UpdateView();
        }

        protected override void OnHide()
        {
            manager.UpdateAction -= Manager_UpdateAction;
        }
        private void Manager_UpdateAction()
        {
            UpdateView();
        }

        void UpdateView()
        {
            rewards.Clear();
            foreach (var item in manager.SeverData.DailyReward)
            {
                rewards.Add(new RewardView(item));
            }
            PoolItem_UIControlPool.UpdateList<RewardView, CommItem>(rewards,(s)=> {
                if (manager.SeverData.State == PayActivityStateEnum.BseFinish)
                {
                    s.CloesEffect();
                }
                else {
                    s.OpenEffect();
                }
            });
            switch (manager.SeverData.State)
            {
                case PayActivityStateEnum.BseFinish:
                    BtnText.text = GameDocument.Instance.StrLib[4025];
                    Btn_BigYellow_ButtonEx.interactable = false;
                    break;
                case PayActivityStateEnum.PasNotActive:
                    BtnText.text = GameDocument.Instance.StrLib[4023];
                    Btn_BigYellow_ButtonEx.interactable = true;
                    break;
                case PayActivityStateEnum.PasSignOn:
                    BtnText.text = GameDocument.Instance.StrLib[4024];
                    Btn_BigYellow_ButtonEx.interactable = true;
                    break;
            }
            PointAndProgressPanel.UpdateView<UIPoint, DailyFirstRechargePoint>(manager.SeverData.RechargeDays, Points);
            comRedPoint.gameObject.SetActive(manager.SeverData.ExploreTime > 0);
            exploreTime.text = manager.SeverData.ExploreTime.ToString();
        }
    }
}