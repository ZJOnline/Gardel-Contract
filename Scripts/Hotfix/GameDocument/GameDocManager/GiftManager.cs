using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;

namespace ETHotfix.GameManager
{
    public enum GiftType
    {
        /// <summary>
        /// 超值礼包
        /// </summary>
        PremiumGift = 1,
        /// <summary>
        /// 限购礼包
        /// </summary>
        LimitGift = 2,
        /// <summary>
        /// 首充
        /// </summary>
        firstCharge = 3,
    }
    public partial class GiftManager : GameDocManagerBase
    {
        Dictionary<int, GiftConfig> giftConfig;
        public Dictionary<int, GiftConfig> GiftConfig
        {
            get { return giftConfig; }
            set { giftConfig = value; }
        }
        public Dictionary<int, Gift> Gifts => gifts;
        public Dictionary<int, Gift> gifts;
        private Dictionary<int, List<Gift>> allTypeGifts;
        public Dictionary<int, List<Gift>> AllTypeGifts
        {
            get { return allTypeGifts; }
        }
        public System.Action<int, int> GiftUpdate;
        private Dictionary<int, Dictionary<int, int>> buyGiftCounts = new Dictionary<int, Dictionary<int, int>>();
        public Dictionary<int, Dictionary<int, int>> BuyGiftCounts
        {
            get { return buyGiftCounts; }
            set { buyGiftCounts = value; }
        }

        protected override void OnInit()
        {
            giftConfig = new Dictionary<int, GiftConfig>();
            foreach (GiftConfig gift in GameDoc.ExcelLoader.GetExcelData<GiftConfig>())
            {
                giftConfig.Add(gift.id, gift);
            }
            gifts = new Dictionary<int, Gift>();
            allTypeGifts = new Dictionary<int, List<Gift>>();
            foreach (Gift gift in GameDoc.ExcelLoader.GetExcelData<Gift>())
            {
                gifts.Add(gift.id, gift);
                if (!allTypeGifts.ContainsKey(gift.type))
                {
                    allTypeGifts.Add(gift.type, new List<Gift>());
                }
                allTypeGifts[gift.type].Add(gift);
            }
        }
        public async ETTask RequestGiftQuery(int type)
        {
            SC_GiftQuery result = await MessageSendHelper.CsGiftquery(new CS_GiftQuery() { Type = type });
            if (result.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var it in result.Record)
                {
                    if (!buyGiftCounts.ContainsKey(type))
                    {
                        buyGiftCounts.Add(type, new Dictionary<int, int>());
                    }
                    buyGiftCounts[type][it.GoodsCfgId] = it.AlreadBuyTimes;
                }
            }
        }
        public async ETTask RequestGiftPurchase(int type, int id)
        {
            SC_GiftPurchase result = await MessageSendHelper.CsGiftpurchase(new CS_GiftPurchase() { Type = type, GoodId = id });
            if (result.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                buyGiftCounts[type][id]++;
                GiftUpdate?.Invoke(type, id);
            }
        }
        /// <summary>
        /// 剩余购买次数
        /// </summary>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public int GetRestrictionCount(int type, int id)
        {
            if (buyGiftCounts.ContainsKey(type) && buyGiftCounts[type].ContainsKey(id))
            {
                if (gifts.ContainsKey(id))
                {
                    return Mathf.Max(0, gifts[id].limit - buyGiftCounts[type][id]);
                }
            }
            return 0;
        }
        public override void Reset()
        {
            buyGiftCounts.Clear();
        }

    }
}