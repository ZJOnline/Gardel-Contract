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
    public partial class DailyFirstRechargeManager : GameDocManagerBase
    {
        public DailyFirstRecharge Config;
        /// <summary>
        /// 宝箱塔奖励
        /// </summary>
        public List<RewardView> TowerRewards = new List<RewardView>();
        /// <summary>
        /// 额外探宝次数奖励的天数
        /// </summary>
        public List<int> ExtraTimesDay;

        public SC_ClaimDailyFirstRechargeInfo SeverData;


        public event System.Action UpdateAction;
        public event System.Action<int> ExploreAction;
        public event System.Action GetFirstAwardAction;
        public event System.Action InitAction;
        protected override void OnInit()
        {
            Config = GameDoc.ExcelLoader.GetExcelData<DailyFirstRecharge>()["id"][1];
            var rewardConfDic = GameDoc.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"];
            ExtraTimesDay = Config.extratimesday;
            foreach (var item in Config.towerreward)
            {
                foreach (var it in item)
                {
                    var cfg = rewardConfDic[it];
                    if (cfg == null)
                    {
                        Debug.LogError($"策划大大 rewardcfg not find id:{it}");
                        continue;
                    }
                    if (cfg.showreward.Count == 0)
                    {
                        Debug.LogError($"策划大大 showreward 没有数据  id:{it}");
                        continue;
                    }
                    TowerRewards.Add(new RewardView(cfg.showreward[0]));
                }
            }

        }
        public override void Reset()
        {
            SeverData = null;
        }
        /// <summary>
        /// 领取奖励
        /// </summary>
        public async void CS_ClaimDailyFirstRechargeFree()
        {
            var response = await MessageSendHelper.CsClaimdailyfirstrechargefree(new CS_ClaimDailyFirstRechargeFree());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                GetFirstAwardAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 初始化消息
        /// </summary>
        /// <returns></returns>
        public async ETTask CS_ClaimDailyFirstRechargeInfo()
        {
            SC_ClaimDailyFirstRechargeInfo response = await MessageSendHelper.CsClaimdailyfirstrechargeinfo(new CS_ClaimDailyFirstRechargeInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                SeverData = response;
                InitAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 探索宝箱塔
        /// </summary>
        public async void CS_RandomDailyFirstRechargeReward()
        {
            var response = await MessageSendHelper.CsRandomdailyfirstrechargereward(new CS_RandomDailyFirstRechargeReward());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ExploreAction?.Invoke(response.RewardIndex);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 更新消息
        /// </summary>
        /// <param name="notify"></param>
        [MessageHandler(MessageId.SC_UpdateDailyFirstRecharge)]
        public void OnSC_UpdateDailyFirstRecharge(SC_UpdateDailyFirstRecharge notify)
        {
            if (SeverData == null)
                return;
            SeverData.DailyReward = notify.DailyReward;
            SeverData.EarnedReward = notify.EarnedReward;
            SeverData.ExploreTime = notify.ExploreTime;
            SeverData.RechargeDays = notify.RechargeDays;
            SeverData.State = notify.State;
            UpdateAction?.Invoke();
        }
    }
}