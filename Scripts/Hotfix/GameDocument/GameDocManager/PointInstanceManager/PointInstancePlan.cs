using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static ETHotfix.GameManager.Activity;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 积分副本开放计划配置
    /// </summary>
    public class PointInstancePlan
    {
        private readonly PointCopyOpenTime m_config;

        public string PlanDescrib => GameDocument.Instance.StrLib[m_config.describ];
        public string PlanName => GameDocument.Instance.StrLib[m_config.name];
        public string ExtraDescrib => GameDocument.Instance.StrLib[m_config.extratext];
        /// <summary> 计划开始时间(服务器时区) </summary>
        public DateTime StartTime { get; private set; }
        /// <summary> 计划结束时间(服务器时区) </summary>
        public DateTime EndTime { get; private set; }
        /// <summary> 门票道具配置表ID </summary>
        public int CostTickedId => (m_config.dropticket == null || m_config.dropticket.Count < 3) ? 0 : m_config.dropticket[1];
        /// <summary> 关卡列表 </summary>
        public List<StageInfo> StageList { get; private set; }
        /// <summary> 奖励列表 </summary>
        public List<PointReward> RewardList { get; private set; }
        /// <summary> 宠物展示形象 </summary>
        public int PetVisualID { get; private set; }
        /// <summary> 指示该副本计划是否已经开始 </summary>
        public EnumActivityState PlanState
        {
            get
            {
                var nowDate = CommonTools.ServerTimeByTimeZone;
                if (nowDate < StartTime)
                    return EnumActivityState.CommingSoon;
                else if (nowDate > StartTime && nowDate < EndTime)
                    return EnumActivityState.Activiting;
                else
                    return EnumActivityState.Overed;
            }
        }

        public IList<RewardView> ShowRewardList { get; private set; }

        public PointInstancePlan(PointCopyOpenTime config)
        {
            m_config = config;
            PetVisualID = config.showpetid;
            ShowRewardList = new List<RewardView>();
            var rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"][config.showreward];
            if (rewardConf != null)
            {
                foreach (var rewardData in rewardConf.showreward)
                {
                    ShowRewardList.Add(new RewardView(rewardData));
                }
            }

            var yearZero = new DateTime(CommonTools.ServerTimeByTimeZone.Year, 1, 1);
            try
            {
                StartTime = yearZero
                    .AddMonths(config.starttime[0] - 1)
                    .AddDays(config.starttime[1] - 1)
                    .AddHours(config.starttime[2])
                    .AddMinutes(config.starttime[3]);

                EndTime = yearZero
                    .AddMonths(config.endtime[0] - 1)
                    .AddDays(config.endtime[1] - 1)
                    .AddHours(config.endtime[2])
                    .AddMinutes(config.endtime[3]);
            }
            catch
            {
                Debug.LogError($"积分副本配置表[PointCopyOpenTime]日期索引数量配置错误");
            }

            InitStageList();
            InitRewardList();
        }

        private void InitRewardList()
        {
            RewardList = new List<PointReward>();
            var configs = GameDocument.Instance.ExcelLoader.GetExcelData<PointCopyCfg>();
            for (int i = 0; i < m_config.pointlist.Count; i++)
            {
                var rewardId = m_config.pointlist[i];
                var rewardCfg = configs["id"][rewardId];
                if (rewardCfg != null)
                {
                    RewardList.Add(new PointReward
                    {
                        PointCondition = rewardCfg.pointtarget,
                        Rewards = rewardCfg.reward.GetRewardView(),
                        Index = rewardCfg.id,
                        IsClaimed = false,
                        ListIndex = i
                    });
                }
            }
        }

        private void InitStageList()
        {
            StageList = new List<StageInfo>();
            var configs = GameDocument.Instance.ExcelLoader.GetExcelData<PointCopyCfg>();
            foreach (var fightId in m_config.fightlist)
            {
                var instanceCfg = configs["id"][fightId];
                if (instanceCfg != null)
                {
                    var reward = GameDocument.Instance.FightConfigManager.GetWinRewards(instanceCfg.fightmakeid);
                    StageList.Add(new StageInfo
                    {
                        FightMakeId = instanceCfg.fightmakeid,
                        FitDifficult = instanceCfg.fitdifficult,
                        PointBonus = reward,
                        TicketCost = new RewardView(Proto.RewardTypeEnum.RteItem, CostTickedId, instanceCfg.consume),
                        CfgId = instanceCfg.id
                    });
                }
            }
        }

        /// <summary> 获取当前时间与计划时间的时间差(如果计划时间已过期,则以下一年的计划时间进行计算) </summary>
        /// <param name="TimeNow"></param>
        /// <returns></returns>
        public TimeSpan GetTimeSpanWithNow(DateTime TimeNow)
        {
            if (PlanState == EnumActivityState.Overed)
            {
                StartTime = StartTime.AddYears(1);
                EndTime = EndTime.AddYears(1);
            }

            return EndTime - TimeNow;
        }

        /// <summary> 获取开始倒计时 </summary>
        /// <returns></returns>
        public TimeSpan GetTimeRemain_Start()
        {
            return StartTime - CommonTools.ServerTime;
        }

        /// <summary> 获取结束倒计时 </summary>
        public TimeSpan GetTimeRemain_End()
        {
            return EndTime - CommonTools.ServerTime;
        }

        /// <summary>
        /// 积分副本关卡信息
        /// </summary>
        public class StageInfo
        {
            /// <summary> 关卡难度 </summary>
            public int FitDifficult;
            /// <summary> 关卡奖励积分 </summary>
            public List<RewardView> PointBonus;
            /// <summary> 关卡入场券消耗 </summary>
            public RewardView TicketCost;
            /// <summary> 副本ID </summary>
            public int FightMakeId;
            /// <summary> 关卡配置ID </summary>
            public int CfgId { get; internal set; }
            /// <summary> 指示关卡是否锁定 </summary>
            public bool IsLocked => GameDocument.Instance.PoinInstanceManager.IsStageLocked(CfgId);

            public bool IsSweep => GameDocument.Instance.PoinInstanceManager.IsCanSweep(CfgId);
        }
        /// <summary>
        /// 积分副本奖励列表
        /// </summary>
        public class PointReward
        {
            /// <summary> 奖励达成条件 </summary>
            public int PointCondition;
            /// <summary> 奖励列表 </summary>
            public List<RewardView> Rewards;
            /// <summary> 奖励索引 </summary>
            public int Index { get; set; }
            /// <summary> 是否已领取 </summary>
            public bool IsClaimed { get; set; }
            public bool CanClaim => !IsClaimed && PointCondition <= GameDocument.Instance.PoinInstanceManager.PointValue;
            public int ListIndex;
        }
    }
}
