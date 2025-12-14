using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    /// <summary> 迷雾森林活动事件管理器 </summary>
    public class MistEventManager
    {
        private int m_mistStageLevel => GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetMistEnterLevel();

        public List<Reward> MissionRewardCache { get; internal set; }
        public Queue<MistEventMission> FinishedMissionCache { get; private set; } = new Queue<MistEventMission>();

        Dictionary<int, EventInfo> m_activities = new Dictionary<int, EventInfo>();

        public void Init()
        {
            foreach (MistTimeLimitMission conf in GameDocument.Instance.ExcelLoader.GetExcelData<MistTimeLimitMission>())
            {
                EventInfo eventInstance = new EventInfo(conf);
                foreach (var level in conf.openlevel)
                {
                    m_activities.Add(level, eventInstance);
                }
            }
        }

        public void Reset()
        {
            MissionRewardCache?.Clear();
            FinishedMissionCache?.Clear();
        }

        /// <summary> 获取当前层数对应的事件 </summary>
        /// <returns></returns>
        public EventInfo GetEvent()
        {
            m_activities.TryGetValue(m_mistStageLevel, out EventInfo value);
            return value;
        }

        /// <summary> 更新活动数据 </summary>
        public void UpdateEvent(IList<int> finishedMission, TargetMission targetMission)
        {
            HashSet<int> finishedMissionSet = new HashSet<int>(finishedMission);
            var activity = GetEvent();
            if (activity != null)
            {
                foreach (var mission in activity.EventMission)
                {
                    bool notFinish = !mission.IsFinished;

                    if (targetMission.CfgId == mission.MisisonId)
                    {
                        mission.Step = targetMission.Progress;
                        mission.IsFinished = targetMission.Status == MissionStatusEnum.MseFinishedAndClaim;
                    }
                    else
                    {
                        mission.Step = 0;
                        mission.IsFinished = finishedMissionSet.Contains(mission.MisisonId);
                    }

                    if (notFinish && mission.IsFinished) //当一个任务完成时
                    {
                        FinishedMissionCache.Enqueue(mission);
                    }
                }

                EventManager.Dispatch(HotfixEventId.OnMistActivityChanged);
            }
        }

        public class EventInfo
        {
            public int ActivityId => m_conf.id;
            public int ActivityName => m_conf.activityname;
            public int ActivityDes => m_conf.activitydes;
            /// <summary> 事件开始时间 </summary>
            public DateTime StartTime
            {
                get
                {
                    int todayMin = (int)(CommonTools.ServerTime - CommonTools.ServerTime.Date).TotalMinutes;
                    if (todayMin < m_conf.endmin)
                    {
                        return CommonTools.ServerTime.Date.AddMinutes(m_conf.startmin);
                    }
                    else
                    {
                        return CommonTools.ServerTime.Date.AddDays(1).AddMinutes(m_conf.startmin);
                    }
                }
            }
            /// <summary> 事件结束时间 </summary>
            public DateTime EndTime
            {
                get
                {
                    int todayMin = (int)(CommonTools.ServerTime - CommonTools.ServerTime.Date).TotalMinutes;
                    if (todayMin < m_conf.endmin)
                    {
                        return CommonTools.ServerTime.Date.AddMinutes(m_conf.endmin);
                    }
                    else
                    {
                        return CommonTools.ServerTime.Date.AddDays(1).AddMinutes(m_conf.endmin);
                    }
                }
            }
            /// <summary> 事件状态 </summary>
            public EventState State => CommonTools.ServerTime >= StartTime && CommonTools.ServerTime <= EndTime ? EventState.Activting : EventState.Waiting;
            /// <summary> 任务列表 </summary>
            public List<MistEventMission> EventMission { get; private set; } = new List<MistEventMission>();
            /// <summary> 展示奖励 </summary>
            public List<RewardView> ShowRewardList { get; private set; } = new List<RewardView>();

            public MistEventMission ActivityMission
            {
                get
                {
                    foreach (var mission in EventMission)
                    {
                        if (!mission.IsFinished) return mission;
                    }
                    return null;
                }
            }

            private MistTimeLimitMission m_conf;
            public EventInfo(MistTimeLimitMission conf)
            {
                m_conf = conf;
                foreach (var missionId in conf.missionlist)
                {
                    var missionConf = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][missionId];
                    if (missionConf == null) continue;

                    EventMission.Add(new MistEventMission(missionConf));
                }
                var rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"][conf.displayrewards];
                if (rewardConf != null)
                {
                    foreach (var rawData in rewardConf.showreward)
                    {
                        ShowRewardList.Add(new RewardView(rawData));
                    }
                }
            }
        }

        public class MistEventMission
        {
            public int MisisonId => m_conf.id;
            private int m_step;
            public int Step
            {
                get
                {
                    if (IsFinished) return MaxStep;
                    else
                        return m_step;
                }
                set { m_step = value; }
            }
            public int MaxStep => m_conf.targetcount;
            public int Describ => m_conf.missiondesc;
            public bool IsFinished { get; set; }
            public List<RewardView> RewardList { get; private set; } = new List<RewardView>();

            private Mission m_conf;
            public MistEventMission(Mission missionConf)
            {
                m_conf = missionConf;
                foreach (var rewardData in m_conf.finishreward)
                {
                    RewardList.Add(new RewardView(rewardData));
                }
            }
        }

        public enum EventState
        {
            Activting,
            Waiting
        }
    }
}
