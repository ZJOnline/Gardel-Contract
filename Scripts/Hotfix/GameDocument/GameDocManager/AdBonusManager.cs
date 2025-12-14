using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public partial class AdBonusManager : GameDocManagerBase
    {
        /// <summary> 转盘奖励次数 </summary>
        public int WheelBonusChanceCount { get; private set; }
        /// <summary> 转盘奖励次数(看广告增加次数) </summary>
        public int WheelBonusChanceCount_Ad { get; private set; }
        /// <summary> 广告激励领奖次数 </summary>
        public int AdBonusChanceCount { get; private set; }

        /// <summary> 获取广告激励奖励列表 </summary>
        /// <returns></returns>
        public List<RewardView> GetAdBonusReward()
        {
            List<RewardView> res = new List<RewardView>();
            var rewardConfId = GameDoc.ExcelLoader.GetExcelData<Excel.AdsConfig>()["id"][1].freeadsgiftreward;
            var rewardConf = GameDoc.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][rewardConfId];
            if (rewardConf != null)
            {
                foreach (var rewardData in rewardConf.showreward)
                {
                    res.Add(new RewardView(rewardData));
                }
            }

            return res;
        }

        /// <summary> 指示是否还有转盘抽奖次数 </summary>
        public bool HasWheelBonusChance => false;// WheelBonusChanceCount > 0 || WheelBonusChanceCount_Ad > 0;
        /// <summary> 转盘抽奖奖励列表 </summary>
        public List<RewardView> WheelBonusRewardList { get; private set; }

        /// <summary> 当广告激励系统状态发生变化时触发 </summary>
        public event Action OnStateChanged;

        public AdUnityAdsListener adsListener;
        private static readonly string iosGameID = "3691126";
        private static readonly string androidGameID = "3691127";
        private static readonly string myPlacementId = "rewardedVideo";
        private string gameID
        {
            get
            {
                if (Defines.iOSPlatform)
                    return iosGameID;
                else if (Defines.AndroidPlatform)
                    return androidGameID;

                return default;
            }
        }

        private bool isWatching;
        private bool watchResult;
        async ETTask<bool> WatchAd()
        {
            if (isWatching) return false;

            isWatching = true;
            watchResult = false;

            adsListener.ShowAd(myPlacementId);

            await Awaiters.Until(() => !isWatching);

            return watchResult;
        }

        /// <summary> 开始转盘抽奖(返回中奖奖品索引,返回-1表示失败) </summary>
        public async ETTask<int> BeginWheelBonus()
        {
            if (WheelBonusChanceCount == 0 && WheelBonusChanceCount_Ad == 0)
                return -1;

            if (WheelBonusChanceCount > 0)
            {
                var response = await MessageSendHelper.CsClaimwheelbonus(new CS_ClaimWheelBonus());
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                    return -1;
                }
                else
                {
                    WheelBonusChanceCount--;
                    OnStateChanged?.Invoke();
                    return response.RewardIndex;
                }
            }
            else if (WheelBonusChanceCount_Ad > 0)
            {
                bool result = await WatchAd();
                if (result)
                {
                    var response = await MessageSendHelper.CsGetwheelbonustimes(new CS_GetWheelBonusTimes(), 1, true);
                    if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                    {
                        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                        return -1;
                    }
                    else
                    {
                        WheelBonusChanceCount_Ad--;
                        WheelBonusChanceCount++;

                        OnStateChanged?.Invoke();
                    }
                }
            }
            return -1;
        }

        /// <summary> 开始领取广告激励奖励 </summary>
        public async ETTask BeginGetAdBonus()
        {
            if (AdBonusChanceCount == 0)
                return;

            var result = await WatchAd();
            if (result)
            {
                var response = await MessageSendHelper.CsClaimfreeadsbonus(new CS_ClaimFreeAdsBonus(), 1, true);
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                    return;
                }
                else
                {
                    AdBonusChanceCount--;
                    OnStateChanged?.Invoke();
                }
            }
        }

        protected override void OnInit()
        {
            adsListener = new AdUnityAdsListener(gameID, myPlacementId);
            adsListener.OnUnityAdsDidFinishEvent += AdsListener_OnUnityAdsDidFinishEvent;
            adsListener.OnUnityAdsDidErrorEvent += AdsListener_OnUnityAdsDidErrorEvent;

            var config = GameDoc.ExcelLoader.GetExcelData<Excel.AdsConfig>()["id"][1];
            var rewardConfig = GameDoc.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][config.wheelbonuslist];
            WheelBonusRewardList = new List<RewardView>();
            foreach (var rewardData in rewardConfig.showreward)
            {
                WheelBonusRewardList.Add(new RewardView(rewardData));
            }
        }

        public async ETTask GetAdBonusInfo()
        {
            await MessageSendHelper.CsTotaladsinfo(new CS_TotalAdsInfo());
        }

        [MessageHandler(MessageId.SC_TotalAdsInfo)]
        void OnReceiveAdsInfo(SC_TotalAdsInfo msg)
        {
            AdBonusChanceCount = msg.FreeGiftTimes;
            WheelBonusChanceCount = msg.FreeWheelBonusTimes;
            WheelBonusChanceCount_Ad = msg.WatchWheelBonusAdsTimes;

            OnStateChanged?.Invoke();
        }

        private void AdsListener_OnUnityAdsDidErrorEvent()
        {
            isWatching = false;
        }

        private void AdsListener_OnUnityAdsDidFinishEvent(UnityEngine.Advertisements.ShowResult state)
        {
            isWatching = false;
            switch (state)
            {
                case UnityEngine.Advertisements.ShowResult.Finished:
                    watchResult = true; break;
                default:
                    watchResult = false; break;
            }
        }

        public override void Reset()
        {
            WheelBonusChanceCount = 0;
            WheelBonusChanceCount_Ad = 0;
            AdBonusChanceCount = 0;
            isWatching = false;
            watchResult = false;
        }
    }
}
