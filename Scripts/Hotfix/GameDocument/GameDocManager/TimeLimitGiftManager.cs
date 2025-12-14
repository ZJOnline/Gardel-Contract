using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class TimeLimitGiftInfo
    {
        private TimeLimitGiftConfig giftConfig;
        public TimeLimitGiftConfig ConfigItem { get => giftConfig; }

        public int Type { get => giftConfig.type; }

        public DateTime endTime;
        public bool isShow;
        public TimeLimitGiftInfo(TimeLimitGiftConfig config, long time, bool show = true)
        {
            giftConfig = config;
            endTime = CommonTools.TimestampToDateTime(time);
            isShow = show;
        }
    }
    public class TimeLimitGiftManager : GameDocManagerBase
    {
        public delegate void OnTimeLimitGiftUpdateHandle();
        public event OnTimeLimitGiftUpdateHandle OnTimeLimitGiftUpdate;

        private MultiKeyDictionary<TimeLimitGiftConfig> allTimeLimitGiftConfig => GameDoc.ExcelLoader.GetExcelData<TimeLimitGiftConfig>();

        public List<TimeLimitGiftInfo> timeLimitGiftInfos;
        protected override void OnInit()
        {
            timeLimitGiftInfos = new List<TimeLimitGiftInfo>();
            EventManager.Regist(HotfixEventId.MainlineStageClearByUI, () => { SpecifyMainlineStageEffectOver(); });
            EventManager.Regist(HotfixEventId.SpecifyMainlineStageNoEffect, () => { SpecifyMainlineStageEffectOver(); });
            GameDoc.UIManager.OnViewModelShow += UIManager_OnViewModelShow;
        }

        private void UIManager_OnViewModelShow(UIViewModelBase obj)
        {
            if (GameDoc.GameConfig.islockpayment)
            {
                return;
            }

            if (obj is TimeLimitGiftView)
            {
                return;
            }
            if (obj is LevelUpView) //等级礼包
            {
                var info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 1);
                if (info != null)
                {
                    info.isShow = true;
                    GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
                }

            }
            if (obj is MainLineView) //主线事件处理
            {
                
            }

            if (obj is TheCourageTrialView) //契约者试炼
            {
                var info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 3);
                if (info != null)
                {
                    info.isShow = true;
                    GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
                }
            }
            if (obj is ThePatrolMapView) //虚幻秘境
            {
                var info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 4);
                if (info != null)
                {
                    info.isShow = true;
                    GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
                }
            }
            if (obj is MainView)
            {
                var info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 6);
                if (info != null)
                {
                    info.isShow = true;
                    GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
                }
            }

            if (obj is EndlessSpireView || obj is ResourceBattleView || obj is MinecraftView || obj is BossInfoView || obj is ArenaLeagueMatchView)
            {
                var info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 5);
                if (info != null)
                {
                    info.isShow = true;
                    GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
                }
            }
        }

        private void MainLinePass()
        {
            if (GameDoc.GameConfig.islockpayment)
            {
                return;
            }

            var info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 2);
            if (info != null)
            {
                info.isShow = true;
                GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
            }
            else
            {
                info = timeLimitGiftInfos.FirstOrDefault(s => s.isShow == false && s.ConfigItem.type == 5);
                if (info != null)
                {
                    info.isShow = true;
                    GameDoc.UIManager.ShowWindowWithSequence<TimeLimitGiftView>((objView) => { (objView as TimeLimitGiftView).SetData(info); });
                }
            }
        }


        public void ShowOverEvent()
        {
            OnTimeLimitGiftUpdate?.Invoke();
        }

        public void SpecifyMainlineStageEffectOver()
        {
            MainLinePass();
        }
        public TimeLimitGiftConfig FindTimeLimtitGiftConfigById(int id)
        {
            var config = allTimeLimitGiftConfig["id"][id];
            return config;
        }
        public override void Reset()
        {
            timeLimitGiftInfos.Clear();
        }

        public List<RewardView> GetRewardsByRewardId(int Configid)
        {
            var ShowRewardList = new List<RewardView>();
            var rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][Configid];
            if (rewardConfig != null)
            {
                var rewardDataList = rewardConfig.showreward;
                foreach (var rewardData in rewardDataList)
                {
                    ShowRewardList.Add(new RewardView(rewardData));
                }
            }
            return ShowRewardList;
        }

        public async void TriggerTimeLimitGift(TimeLimitGiftType giftType = TimeLimitGiftType.TlgAncientCall)///远古召唤礼包 TlgAncientCall
        {
            var response = await MessageSendHelper.CsTriggertimelimitgift(new CS_TriggerTimeLimitGift() { GiftType = giftType });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void BuyTimeLimitGift(int id, Action action)
        {
            var response = await MessageSendHelper.CsBuytimelimitgift(new CS_BuyTimeLimitGift() { GiftId = id });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                var gitf = timeLimitGiftInfos.FirstOrDefault(s => s.ConfigItem.id == id);
                if (gitf != null)
                {
                    timeLimitGiftInfos.Remove(gitf);
                }
                OnTimeLimitGiftUpdate?.Invoke();
                action?.Invoke();
            }
        }


        public async ETTask GetAllTimeLimitGift()
        {
            var response = await MessageSendHelper.CsGetalltimelimitgift(new CS_GetAllTimeLimitGift());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in response.Gifts)
                {
                    var config = FindTimeLimtitGiftConfigById(item.GiftId);
                    if (config != null)
                    {
                        timeLimitGiftInfos.Add(new TimeLimitGiftInfo(config, item.RemainTime));
                    }
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        [MessageHandler(MessageId.SC_NewTimeLimitGift)]
        private void scNewTimeLimitGift(SC_NewTimeLimitGift response)
        {
            var config = FindTimeLimtitGiftConfigById(response.Id);
            if (config != null)
            {
                timeLimitGiftInfos.Add(new TimeLimitGiftInfo(config, response.ExpireTime, false));
            }

        }
    }


}
