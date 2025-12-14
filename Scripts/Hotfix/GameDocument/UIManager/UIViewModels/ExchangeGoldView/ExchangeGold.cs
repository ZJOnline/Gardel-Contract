using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using System;

namespace ETHotfix
{
    /// <summary>
    /// 宠物商城
    /// </summary>
    [UIViewModel("ExchangeGold", EnumUIType.Window)]
    public partial class ExchangeGold : UIViewModelBase
    {
        ExchangeGoldManager manager;
        public const float TenNumber = 10;
        private void TryExchangeGold(bool isMul)
        {
            if (manager.PlayerManager.ExchangeGold.GoldExTimes == 0)
            {
                manager.ReqGoldExchange(isMul);
            }
            else
            {
                if (manager.GetExConsume(isMul) > manager.PlayerManager.Diamond)//充值
                {
                    ResUtil.DiamondLack();
                }
                else
                {
                    if (manager.PlayerManager.VipAddition.goldexupperlimit <= manager.PlayerManager.ExchangeGold.GoldExTimes)
                    {
                        if (manager.PlayerManager.MaxVipConfig.goldexupperlimit > manager.PlayerManager.ExchangeGold.GoldExTimes)
                        {
                            //升级vip
                            MessageBox.Invoke(manager.strLib[934], manager.strLib[938], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                            {
                                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    TargetManager.GoToView(TargetView.Vip);
                                    Hide();
                                }
                            });
                        }
                        else
                        {
                            MessageBox.Invoke(manager.strLib[934], manager.strLib[937], MessageBox.MessageBoxStyleFlag.BTN_OK);
                        }
                    }
                    else
                    {
                        manager.ReqGoldExchange(isMul);
                    }
                }
            }
        }

        protected override void OnAwake()
        {
            base.OnAwake();
            manager = GameDocument.Instance.ExchangeGoldManager;
            Btn_Free_ButtonEx.onClick.Add(() =>
            {
                TryExchangeGold(false);
            });
            Btn_One_ButtonEx.onClick.Add(() =>
            {
                TryExchangeGold(false);
            });
            Btn_Multiple_ButtonEx.onClick.Add(() =>
            {
                TryExchangeGold(true);
            });
            Btn_Close.onClick.Add(Hide);
            CommItem.SetData(new RewardView(RewardTypeEnum.RteGold, 0, 0));
            float number = manager.GetExConfig(0).multiplenumber / PropertyUtil.PROPERTY_RATE;
            string showNumber = string.Empty;
            if (number > (int)number)
            {
                showNumber = ((int)(number * TenNumber) / TenNumber).ToString();
            }
            else
            {
                showNumber = number.ToString();
            }
            MultipleText.text = string.Format(GameDocument.Instance.StrLib[1602], showNumber);
        }

        protected override void OnShow()
        {
            base.OnShow();
            RefreshView();
            manager.UpdateExchange += OnUpdateExchange;
        }
        protected override void OnHide()
        {
            base.OnHide();
            manager.UpdateExchange -= OnUpdateExchange;
        }
        private void OnUpdateExchange()
        {
            RefreshView();
        }
        public void RefreshView()
        {
            if (manager.PlayerManager.ExchangeGold.GoldExTimes == 0)
            {
                Btn_One_ButtonEx.gameObject.SetActive(false);
                Btn_Free_ButtonEx.gameObject.SetActive(true);
                Btn_Multiple_ButtonEx.gameObject.SetActive(true);
            }
            else
            {
                Btn_One_ButtonEx.gameObject.SetActive(true);
                Btn_Free_ButtonEx.gameObject.SetActive(false);
                Btn_Multiple_ButtonEx.gameObject.SetActive(true);
            }
            exchangeCount.text = string.Format(manager.strLib[936], ((manager.PlayerManager.VipAddition.goldexupperlimit - manager.PlayerManager.ExchangeGold.GoldExTimes).ColorByCon(manager.PlayerManager.VipAddition.goldexupperlimit - manager.PlayerManager.ExchangeGold.GoldExTimes > 0) + "/" + manager.PlayerManager.VipAddition.goldexupperlimit).SetFontSize(20));
            goldAddtion.gameObject.SetActive(manager.PlayerManager.VipLevel > 0 && manager.GetExConfig(manager.PlayerManager.ExchangeGold.GoldExTimes).vipaddtion);
            addtionNumber_LocalizationText.text = "+" + manager.PlayerManager.VipAddition.glodexaddtion + "%";
            long goldExNumber = manager.GetGoldExNumber(false);
            Debug.Log("number ==>>" + goldExNumber);
            CommItem.SetNumber(goldExNumber);
            One_consumeBar_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, manager.GetExConsume(false), true, true);
            Multiple_consumeBar_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, manager.GetExConsume(true), true, true);
        }
    }
}