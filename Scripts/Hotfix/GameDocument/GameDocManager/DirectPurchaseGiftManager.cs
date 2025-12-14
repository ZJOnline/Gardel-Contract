using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix.GameManager
{
    public class DirectPurchaseGiftInfo
    {
        private long idx;
        private List<RewardView> reward;
        private int overflowValue;
        private string originalPrice;
        private string nowPrice;
        private int limitBuy;
        private int productId;
        //private string iOSProductId;
        //private string googleProductId;
        private int rechargeAmount;
        private int giveVipExp;
        private DateTime endTime;
        private string name;
        public long Idx { get => idx; }
        public List<RewardView> Reward { get => reward; }
        public int OverflowValue { get => overflowValue; }
        public string OriginalPrice { get => originalPrice; }
        public string NowPrice { get => nowPrice; }
        public int LimitBuy { get => limitBuy; set => limitBuy = value; }
        public int ProductId { get => productId; }
        public int RechargeAmount { get => rechargeAmount; }
        public int GiveVipExp { get => giveVipExp; }
        //public DateTime EndTime { get => endTime; }
        public string Name { get => name; }
        public bool DailyReset { get => dailyReset; }

        private bool dailyReset;

        public DirectPurchaseGiftInfo(DirectPurchaseGift purchaseGift)
        {
            idx = purchaseGift.GiftId;
            reward = new List<RewardView>();
            foreach (var item in purchaseGift.Reward)
            {
                reward.Add(new RewardView(item));
            }
            overflowValue = purchaseGift.OverflowValue;
            originalPrice = purchaseGift.OriginalPrice;
            nowPrice = purchaseGift.NowPrice;
            limitBuy = purchaseGift.LimitBuy;
            //iOSProductId = purchaseGift.IOSProductId;
            //googleProductId = purchaseGift.GoogleProductId;
            productId = purchaseGift.RechargeProductId;
            rechargeAmount = purchaseGift.RechargeAmount;
            giveVipExp = purchaseGift.GiveVipExp;
            //endTime = CommonTools.SecTimestampToDateTime(purchaseGift.EndTime);
            name = purchaseGift.GiftName;
            dailyReset = purchaseGift.DailyReset;
        }
    }
    public class DirectPurchaseGiftManager : GameDocManagerBase
    {
        public List<DirectPurchaseGiftInfo> PurchaseGiftInfos { get => purchaseGiftInfos; }

        private List<DirectPurchaseGiftInfo> purchaseGiftInfos = new List<DirectPurchaseGiftInfo>();
        public event Action OnGiftInfoDataUpdated;
        public event Action OnDirectPurchaseGiftInited;
        protected override void OnInit()
        {

        }
        public async ETTask RequestServerData()
        {
            //purchaseGiftInfos.Clear();
            CS_ClaimDirectPurchaseGiftInfo request = new CS_ClaimDirectPurchaseGiftInfo();
            var response = await MessageSendHelper.CsClaimdirectpurchasegiftinfo(request);
            foreach (var item in response.DirectPurchaseGift)
            {
                ///客户端购买后本地会先减一次 
                ///然后会触发断线重连这个时候服务器
                ///有可能还未处理次数逻辑这个时候以次数低的为准 
                var info = purchaseGiftInfos.FirstOrDefault(s => s.Idx == item.GiftId);
                if (info != null)
                {
                    item.LimitBuy = info.LimitBuy < item.LimitBuy ? info.LimitBuy : item.LimitBuy;
                }
                else
                {
                    purchaseGiftInfos.Add(new DirectPurchaseGiftInfo(item));
                }
              
            }
            OnGiftInfoDataUpdated?.Invoke();
            OnDirectPurchaseGiftInited?.Invoke();
        }

        [MessageHandler(MessageId.SC_UpdatePurchaseGiftInfo)]
        private void scUpdatePurchaseGiftInfo(SC_UpdatePurchaseGiftInfo msg)
        {
            var info = purchaseGiftInfos.FirstOrDefault(s => s.Idx == msg.GiftId);
            if (info != null)
            {
                info.LimitBuy = msg.LimitBuy;
            }
            OnGiftInfoDataUpdated?.Invoke();
        }
        public override void Reset()
        {
            purchaseGiftInfos.Clear();
        }
    }
}
