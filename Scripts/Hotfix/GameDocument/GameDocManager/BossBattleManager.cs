using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public class BossBattleManager : GameDocManagerBase
    {
        public MultiKeyDictionary<ActivityBossConfig> BossConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<ActivityBossConfig>();
        public MultiKeyDictionary<ActivityBossReward> RewardConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<ActivityBossReward>();

        public delegate void OnBossBattleTimesUpdateHandle();
        public event OnBossBattleTimesUpdateHandle OnBossBattleTimesUpdate;
        public Action TimesAction;
        public int FightMakeID
        {
            get => activityBossConfig != null ? activityBossConfig.fightmakeid : 0;
        }

        public int TotalTimes
        {
            get => activityBossConfig != null ? activityBossConfig.times : 0;
        }
        public int UnLevel
        {
            get => activityBossConfig != null ? activityBossConfig.unlocklevel : 0;
        }

        public int Times;
        public ActivityBossConfig activityBossConfig;
        protected override void OnInit()
        {

        }
        public List<RewardView> GetRewardViews()
        {
            List<RewardView> all = new List<RewardView>();
            foreach (ActivityBossReward item in RewardConfigs)
            {
                all.Add(new RewardView(item.reward));
            }

            return all;
        }

        /// <summary>
        /// 获取Boss
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActivityBossConfig GetActivityBossConfigById(int id)
        {
            var config = BossConfigs["id"][id];
            return config;

        }
        //
        public async ETTask BossBattleData()
        {
            var response = await MessageSendHelper.CsActivitybossinit(new CS_ActivityBossInit());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                activityBossConfig = GetActivityBossConfigById(1);
                if (activityBossConfig != null)
                {
                    Times = activityBossConfig.times - response.Times;
                    TimesAction?.Invoke();
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void BuyTimes()
        {
            var response = await MessageSendHelper.CsBuyactivitybosstimes(new CS_BuyActivityBossTimes());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                //TipsView.ShowTipsView("购买成功！");

            }
        }

        [MessageHandler(MessageId.SC_ActivityBossUpdate)]
        void scActivityBossUpdate(SC_ActivityBossUpdate response)
        {
            Times = activityBossConfig.times - response.Times;
            TimesAction?.Invoke();

        }

        public void ResetTimes()
        {
            if (activityBossConfig == null)
                return;
            Times = activityBossConfig.times;
            TimesAction?.Invoke();
        }

        public override void Reset()
        {
            Times = 0;
        }
    }
}
