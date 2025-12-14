using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("FarmBiddingView", EnumUIType.Window)]
    public partial class FarmBiddingView : UIViewModelBase
    {
        private FarmManager manager => GameDocument.Instance.FarmManager;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            manager.action_Auction += UpdateUI;
            manager.action_MyAuction += OnMyAuctionChange;

            UpdateUI();
        }

        private void UpdateUI()
        {
            TitleText_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[8916], manager.Auction.Loop);
            Text_CurrentNum.text = GameDocument.Instance.StrLib[8917] + ": " + manager.Auction.Idxs.Count;
            Text_TimeSection.text = manager.AuctionTimeInterval();
            countDownPlayer_CountDownPlayerCtrl.SetEndTime(manager.Auction.NextTime, (s) => System.TimeSpan.FromMilliseconds(s).ToAutoHourMinuteSecondString());
            OnMyAuctionChange();
        }

        private void OnMyAuctionChange()
        {
            Text_SelfNum.text = GameDocument.Instance.StrLib[8918] + ": " + manager.MyAuction.Idx.Count;
            var list = manager.Auction.Idxs.ToList();
            //排序 自己出价的排前面
            list = list.OrderBy(s => -manager.MineSelfPrice(s)).ToList();
            //list.Sort((a, b) =>
            //{
            //    var price_a = manager.MineSelfPrice(a);
            //    var price_b = manager.MineSelfPrice(b);
            //    return price_b.CompareTo(price_a);
            //});
            SkillScrollView_LoopListView.UpdateList<int, FarmBiddingItem>(this, list);
        }

        protected override void OnHide()
        {
            manager.action_Auction -= UpdateUI;
            manager.action_MyAuction -= OnMyAuctionChange;
            SkillScrollView_LoopListView.SetListItemCount(0);
        }
    }
}
