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
    [UIViewModel("BuyTicketView", EnumUIType.Window)]
    public partial class BuyTicketView : UIViewModelBase
    {
        public Action BuyAction;
        List<int> price;
        int times;
        protected override void OnAwake()
        {
            OkBtn_ButtonEx.onClick.Add(OnClick);
            Btn_Close.onClick.Add(Hide);
            CancelBtn_ButtonEx.onClick.Add(Hide);
        }

        private void OnClick()
        {
            if (times > 0)
            {
                if (ResUtil.TryUseResNotShowTip(price))
                    BuyAction?.Invoke();
            }

        }

        protected override void OnShow()
        {
            //GameDocument.Instance.ArenaManager.BuyArenaTicktAction += OnBuyArenaTick;
            EventManager.Regist(HotfixEventId.BuyTicketTimesChange, OnBuyArenaTick);
        }
        protected override void OnHide()
        {
            //GameDocument.Instance.ArenaManager.BuyArenaTicktAction -= OnBuyArenaTick;
            EventManager.UnRegist(HotfixEventId.BuyTicketTimesChange, OnBuyArenaTick);
        }
        private void OnBuyArenaTick(object oTimes)
        {
            if (oTimes is int times)
            {
                SetTimes(times);
            }
        }

        private void SetInfo(RewardView reward, List<int> price, int times, System.Action buyAction, string title, string tip = null)
        {
            this.price = price;
            BuyAction = buyAction;
            Title_LocalizationText.text = string.IsNullOrEmpty(title) ? GameDocument.Instance.StrLib[1294] : title;
            CommItem.SetRewardView(reward);
            consumeBar_ConsumeBar.SetCfgInfo(price);
            SetTimes(times);
            this.tip.gameObject.SetActive(!string.IsNullOrEmpty(tip));
            if (!string.IsNullOrEmpty(tip))
                this.tip.text = tip;
        }
        public void SetTimes(int times)
        {
            this.times = times;
            exchangeCount.text = string.Format(GameDocument.Instance.StrLib[1295], times);
            OkBtn_ButtonEx.interactable = times > 0;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="itemId">物品id</param>
        /// <param name="price">价格</param>
        /// <param name="times">次数</param>
        public static void Invoke(RewardView reward, List<int> price, int times, System.Action buyAction, string title = null, string tip = null)
        {
            GameDocument.Instance.UIManager.ShowUI<BuyTicketView>().SetInfo(reward, price, times, buyAction, title, tip);
        }
    }
}