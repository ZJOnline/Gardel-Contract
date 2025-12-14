using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix.GameManager
{

    public class ZeroBuyInfo
    {
        public int CfgId;
        public int ClaimIndex;
        public DateTime nextClaimTime;
        public ActivityClaimStatusEnum claimStatusEnum;
        public TimeSpan timeSpan => nextClaimTime - CommonTools.ServerTime;
        public ZeroCostPurchaseCfg zeroCostPurchaseCfg;
        public bool isGet => zeroCostPurchaseCfg != null ? ClaimIndex < zeroCostPurchaseCfg.delayreward.Count : false;
        public ZeroBuyInfo(ZeroCostPurchaseItem item)
        {
            CfgId = item.PurchaseCfg;
            ClaimIndex = item.ClaimIndex;
            nextClaimTime = CommonTools.TimestampToDateTime(item.NextClaimTime);
            claimStatusEnum = item.ClaimStatus;
            var config = GameDocument.Instance.ZeroBuyManager.FindTimeLimtitGiftConfigById(CfgId);
            if (config != null)
            {
                zeroCostPurchaseCfg = config;
            }
        }
    }

    public class ZeroBuyManager : GameDocManagerBase
    {
        public delegate void OnZeroBuyUpdateHandle();
        public event OnZeroBuyUpdateHandle OnZeroBuyInfoUpdata;
        private MultiKeyDictionary<ZeroCostPurchaseCfg> zeroCostPurchaseCfg => GameDoc.ExcelLoader.GetExcelData<ZeroCostPurchaseCfg>();

        private bool isRed;
        public Dictionary<int, ZeroBuyInfo> ZeroBuyInfoDic { get => zeroBuyInfoDic; }
        public bool IsRed { get => isRed; }

        private Dictionary<int, ZeroBuyInfo> zeroBuyInfoDic = new Dictionary<int, ZeroBuyInfo>();
        protected override void OnInit()
        {

        }

        public override void Reset()
        {
            isRed = false;
            zeroBuyInfoDic.Clear();
        }

        public ZeroCostPurchaseCfg FindTimeLimtitGiftConfigById(int id)
        {
            var config = zeroCostPurchaseCfg["id"][id];
            return config;
        }

        public async ETTask BuyZeroInfo(int cfgId)
        {
            var response = await MessageSendHelper.CsBuyzerocostpurchase(new CS_BuyZeroCostPurchase() { CfgId = cfgId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async ETTask ClaimZeroBuyInfo()
        {
            var response = await MessageSendHelper.CsZerocostpurchaseinfo(new CS_ZeroCostPurchaseInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in response.Purchase)
                {
                    zeroBuyInfoDic[item.PurchaseCfg] = new ZeroBuyInfo(item);

                    if (isRed == false)
                    {
                        isRed = zeroBuyInfoDic[item.PurchaseCfg].timeSpan.TotalSeconds <= 0 && zeroBuyInfoDic[item.PurchaseCfg].isGet;
                    }
                }

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async ETTask ClaimZeroBuyCostReward(int cfgId)
        {
            var response = await MessageSendHelper.CsClaimzerocostpurchasereward(new CS_ClaimZeroCostPurchaseReward() { CfgId = cfgId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        [MessageHandler(MessageId.SC_ZeroCostPurchaseUpdate)]
        private void scZeroCostPurchaseUpdate(SC_ZeroCostPurchaseUpdate response)
        {
            if (response != null)
            {
                zeroBuyInfoDic[response.Item.PurchaseCfg] = new ZeroBuyInfo(response.Item);


                isRed = zeroBuyInfoDic[response.Item.PurchaseCfg].timeSpan.TotalSeconds <= 0 && zeroBuyInfoDic[response.Item.PurchaseCfg].isGet;

                OnZeroBuyInfoUpdata?.Invoke();
            }
        }
    }

}

