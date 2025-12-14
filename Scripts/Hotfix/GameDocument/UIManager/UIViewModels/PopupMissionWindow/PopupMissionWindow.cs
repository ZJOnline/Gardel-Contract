using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("PopupMissionWindow", EnumUIType.Window)]
    public partial class PopupMissionWindow : UIViewModelBase
    {
        PopupMissionManager manager;
        int currentIndex;
        long popId;
        Excel.PopupMission cfg;
        BusinessPopupItem currentData;
        public BusinessPopupItem CurrentData { get => currentData;private set => currentData = value; }
        public PopupMission Cfg { get => cfg;private set => cfg = value; }

        const string format = "{0}/{1}";

        protected override void OnAwake()
        {
            Btn_BigYellow_ButtonEx.onClick.Add(OnRecharge);
            Btn_Close.onClick.Add(Hide);
            rightBtn_ButtonEx.onClick.Add(OnRight);
            leftBtn_ButtonEx.onClick.Add(OnLeft);
            manager = GameDocument.Instance.PopupMissionManager;
        }

        protected override void OnClickMask()
        {

        }
        private void OnLeft()
        {
            if (currentIndex <= 0)
            {
                currentIndex = 0;
                return;
            }
            currentIndex--;
            SetView();

        }

        private void OnRight()
        {
            if (currentIndex > manager.BusinessPopupItems.Count - 1)
            {
                currentIndex = manager.BusinessPopupItems.Count - 1;
                return;
            }
            currentIndex++;
            SetView();
        }
        private void OnRecharge()
        {
            if (CurrentData != null)
            {
                manager.DoRecharge(CurrentData);
            }
        }

        protected override void OnShow()
        {
            manager.RechargeUpdate += Manager_RechargeUpdate; ;
            manager.RemoveBusinessPopup += Manager_RemoveRecharge;
            manager.AddBusinessPopupAction += Manager_AddBusinessPopupAction;
            manager.BusinessUpdateAction += Manager_BusinessUpdateAction;
        }

        protected override void OnHide()
        {
            manager.RechargeUpdate -= Manager_RechargeUpdate;
            manager.RemoveBusinessPopup -= Manager_RemoveRecharge;
            manager.AddBusinessPopupAction -= Manager_AddBusinessPopupAction;
            manager.BusinessUpdateAction -= Manager_BusinessUpdateAction;
        }

        private void Manager_RechargeUpdate(BusinessPopupItem obj)
        {
            if (obj.PopupId == CurrentData.PopupId)
            {
                if (obj.AlreadyBuyTime >= cfg.limitbuy)
                {
                    Hide();
                }
                else
                {
                    SetView();
                }
            }
        }


        private void Manager_BusinessUpdateAction(BusinessPopupItem obj)
        {
            if (obj.PopupId == CurrentData.PopupId)
            {
                if (obj.AlreadyBuyTime >= cfg.limitbuy)
                {
                    Hide();
                }
                else
                {
                    SetView();
                }
            }
        }
        private void Manager_AddBusinessPopupAction(BusinessPopupItem obj)
        {
            if (CurrentData != null)
            {
                currentIndex = manager.BusinessPopupItems.FindIndexEx((s) => s.PopupId == CurrentData.PopupId);
                SetView();
            }
            else
            {
                Debug.LogError("currentData is null");
            }
        }

        private void UpdateArrow()
        {
            leftBtn_ButtonEx.gameObject.SetActive(currentIndex > 0);
            rightBtn_ButtonEx.gameObject.SetActive(currentIndex < manager.BusinessPopupItems.Count - 1);
        }

        /// <summary>
        /// 列表移除
        /// </summary>
        /// <param name="obj"></param>
        private void Manager_RemoveRecharge(BusinessPopupItem obj)
        {
            if (manager.BusinessPopupItems.Count == 0)//没有列表时隐藏
                Hide();
            currentIndex = Mathf.Clamp(currentIndex, 0, manager.BusinessPopupItems.Count - 1);
            if (CurrentData == obj)
            {
                SetView();
            }
            else
            {
                UpdateArrow();
            }
        }


        private void SetView()
        {
            if (manager.BusinessPopupItems.Count < 1)
                return;
            CurrentData = manager.BusinessPopupItems[currentIndex];
            cfg = GameDocument.Instance.PopupMissionManager.GetPopupMission(CurrentData.CfgId);
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Firebase:
                    var Productid = GameDocument.Instance.RechargeManager.FindProductIdConfigById(cfg.productid);
                    price.text = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(Productid);
                    break;
                default:
                    price.text = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(cfg.productid).ToString() + GameDocument.Instance.StrLib[8917];
                    break;
            }
            buyCount.text = string.Format(GameDocument.Instance.StrLib[4002], string.Format(format, CurrentData.AlreadyBuyTime, cfg.limitbuy));
            desc.text = GameDocument.Instance.StrLib[cfg.desc];
            PoolItem_UIControlPool.UpdateList<List<int>, CommItem>(cfg.reward);
            countDownPlayer_CountDownPlayerCtrl.SetEndTime(CurrentData.ExpireTime, (s) => string.Format(GameDocument.Instance.StrLib[8878], TimeSpan.FromMilliseconds(s).ToAutoDayOrHMS()));            
            UpdateArrow();
            Btn_BigYellow_ButtonEx.interactable = CurrentData.AlreadyBuyTime < cfg.limitbuy;
            fanliText.text = cfg.rabate.ToString();
        }

        public void InitData(BusinessPopupItem data = null)
        {
            if (data == null)
            {
                currentIndex = 0;
            }
            else
            {
                currentIndex = manager.BusinessPopupItems.FindIndexEx((s) => s.PopupId == data.PopupId);
                if (currentIndex < 0)
                {
                    Hide();
                    return;
                }
            }
            SetView();
        }
    }
}