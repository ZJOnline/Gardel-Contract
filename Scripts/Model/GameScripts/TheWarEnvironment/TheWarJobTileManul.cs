using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    public class TheWarJobTileManul
    {
        private int m_jobTileLevel;
        private TheWarEnvironment m_env;

        /// <summary> 玩家职位 </summary>
        public int JobTileLevel
        {
            get => m_jobTileLevel;
            set
            {
                if (m_jobTileLevel == value) return;
                m_jobTileLevel = value;

                CurrentConf = m_env.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>()["id"][JobTileLevel];
                _updateJobMissionList();

                EventManager.Dispatch(EventId.SelfPlayerJobtileLevelChanged);
                EventManager.Dispatch(EventId.SelfPlayerOccCellChanged);

                m_env.PlayerItemPool.UpdateRedNoticeState_CanLevelUp();
            }
        }

        /// <summary> 当前职位最大格子占有数 </summary>
        public int OwnCellLimit => CurrentConf == null ? default : CurrentConf.maxoccupygirdcount;
        /// <summary> 当前职位最大宠物携带数 </summary>
        public int CurrentJobtilePetCount => CurrentConf == null ? default : CurrentConf.maxpetcount;
        /// <summary> 玩家当前军阶可达最大科技等级 </summary>
        public int TechLevelLimit => CurrentConf == null ? default : CurrentConf.maxtechlevel;
        /// <summary> 最终职位玩家最大宠物携带数 </summary>
        public int FinalPetCountLimit { get; private set; }
        /// <summary> 最终职位玩家队伍槽位数 </summary>
        public int FinalTeamSlotCountLimit { get; private set; }
        /// <summary> 最终玩家科技等级 </summary>
        public int FinalTechLevelLimit { get; private set; }
        /// <summary> 升职任务实例 </summary>
        public List<JobTileMissionData> UpJobtileMission { get; private set; } = new List<JobTileMissionData>();
        /// <summary> 指示玩家是否满足升职条件 </summary>
        public bool CanUpLevel
        {
            get
            {
                foreach (var mission in UpJobtileMission)
                {
                    if (!mission.IsFinish)
                        return false;
                }
                return true;
            }
        }

        /// <summary> 当前职位配置表 </summary>
        public Excel.TheWarJobTileConfig CurrentConf { get; private set; }
        /// <summary> 下一职位配置表(如果当前职位是最高职位,则返回当前职位配置表) </summary>
        public Excel.TheWarJobTileConfig NextConf
        {
            get
            {
                var nextLvl = Mathf.Clamp(JobTileLevel + 1, JobTileLevel, m_env.JobTileMaxLevel);
                TheWarJobTileConfig nextConf = FindJobTileConfigByLevel(nextLvl);
                return nextConf;
            }
        }

        public TheWarJobTileConfig FindJobTileConfigByLevel(int Lvl)
        {
            Lvl = Mathf.Clamp(Lvl, 1, m_env.JobTileMaxLevel);
            return m_env.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>()["id"][Lvl];
        }

        public TheWarJobTileManul(TheWarEnvironment env)
        {
            m_env = env;
            foreach (Excel.TheWarJobTileConfig conf in env.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>())
            {
                FinalPetCountLimit = Mathf.Max(conf.maxpetcount, FinalPetCountLimit);
                FinalTechLevelLimit = Mathf.Max(conf.maxtechlevel, FinalTechLevelLimit);
                FinalTeamSlotCountLimit = Mathf.Max(conf.teammaxpetcount, FinalTeamSlotCountLimit);
            }
        }

        /// <summary> 获取队伍槽解锁所需职位等级 </summary>
        /// <param name="slotIndex"></param>
        /// <returns></returns>
        public int GetTeamSlotUnlockJobLevel(int slotIndex)
        {
            foreach (TheWarJobTileConfig conf in m_env.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>())
            {
                if (slotIndex + 1 <= conf.maxpetcount)
                {
                    return conf.id;
                }
            }

            return 0;
        }

        public void UpdateRedNotice()
        {
            TheWarEnvironment.UpdateRedNotice_JobTile_CanUpLevel();
        }

        public void SetMissionStep(int missionId, int newStep, bool isFinish)
        {
            foreach (var mission in UpJobtileMission)
            {
                if (mission.Id == missionId)
                {
                    mission.CurrentStep = newStep;
                    mission.IsFinish = isFinish;
                }
            }

            UpdateRedNotice();
        }

        private void _updateJobMissionList()
        {
            UpJobtileMission.Clear();
            if (NextConf == CurrentConf) return;

            foreach (var missionId in NextConf.achievecondition)
            {
                var conf = m_env.ExcelLoader.GetExcelData<Excel.TheWarTargetConfig>()["id"][missionId];
                if (conf != null)
                {
                    var jobtileMission = new JobTileMissionData(missionId, conf);
                    UpJobtileMission.Add(jobtileMission);
                }
            }

            UpdateRedNotice();
        }
    }

    public class JobTileMissionData
    {
        /// <summary> 任务描述 </summary>
        public int MissionDes => m_conf.missiondesc;
        /// <summary> 目标值 </summary>
        public int MaxStep => m_conf.targetcount;
        /// <summary> 任务ID </summary>
        public int Id => m_conf.id;
        /// <summary> addition值 </summary>
        public int Addition => m_conf.addtion;
        public bool IsFinish { get; set; }
        /// <summary> 当前值 </summary>
        public int CurrentStep;

        private TheWarTargetConfig m_conf;

        public JobTileMissionData(int missionId, TheWarTargetConfig conf)
        {
            m_conf = conf;
        }
    }
}
