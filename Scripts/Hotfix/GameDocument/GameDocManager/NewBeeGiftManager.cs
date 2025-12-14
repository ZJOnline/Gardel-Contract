using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{

    public class NewBeeGiftInfo
    {
        public int GiftId;
        public bool SoldOut;
        public NewBeeGiftCfg newBeeGiftCfg;
        public NewBeeGiftInfo(NeeBeeGift neeBeeGift, NewBeeGiftCfg cfg)
        {
            GiftId = neeBeeGift.GiftId;
            SoldOut = neeBeeGift.SoldOut;
            newBeeGiftCfg = cfg;
        }
    }
    public class NewBeeGiftManager : GameDocManagerBase
    {
        private List<NewBeeGiftInfo> newBeeGiftInfos;

        public delegate void OnNewBeeGiftUpdateHandle();
        public event OnNewBeeGiftUpdateHandle OnNewBeeGiftUpdate;
        public MultiKeyDictionary<NewBeeGiftCfg> newBeeGiftConfigs;

        public List<NewBeeGiftInfo> NewBeeGiftInfos { get => newBeeGiftInfos; }

        protected override void OnInit()
        {
            newBeeGiftInfos = new List<NewBeeGiftInfo>();
            newBeeGiftConfigs = GameDoc.ExcelLoader.GetExcelData<NewBeeGiftCfg>();
        }


        public async ETTask ClaimNewBeeGift()
        {
            newBeeGiftInfos.Clear();
            var response = await MessageSendHelper.CsClaimnewbeegift(new CS_ClaimNewBeeGift());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in response.GiftInfo)
                {
                    var config = GetConfigByGiftId(item.GiftId);
                    if (config != null)
                    {
                        newBeeGiftInfos.Add(new NewBeeGiftInfo(item, config));
                    }
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void BuyNewBeeGift(int giftId)
        {
            var response = await MessageSendHelper.CsBuynewbeegift(new CS_BuyNewBeeGift() { GiftId = giftId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_NewBeeGiftUpdate)]
        void SC_NewBeeGiftUpdate(SC_NewBeeGiftUpdate response)
        {
            var info = newBeeGiftInfos.FirstOrDefault(s => s.GiftId == response.GiftId);
            if (info != null)
            {
                info.SoldOut = response.SoldOut;
            }
            OnNewBeeGiftUpdate?.Invoke();
        }

        public NewBeeGiftCfg GetConfigByGiftId(int giftId)
        {
            var config = newBeeGiftConfigs["Id"][giftId];
            return config;
        }
        public override void Reset()
        {
            newBeeGiftInfos.Clear();
        }
    }
}