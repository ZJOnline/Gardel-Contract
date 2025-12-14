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
    public class RuneTreasureActivity : GeneralActivity, IRequestableActivity
    {
        public List<RuneTreasurePool> RuneTreasurePools { get; private set; }
        public List<StageRewards> StageRewards { get; private set; }
        public override EnumClientActivityTabType ActivityPageType =>  EnumClientActivityTabType.EcattIndependent;
        public RuneTreasureActivity(ClientActivity activityData) : base(activityData)
        {
        }
        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            RuneTreasurePools = activityData.RuneTreasurePool.OrderByDescending(s => (s.Limited ? 10 : 0)).ToList();
            StageRewards = activityData.StageRewards.ToList();
        }
        public List<RuneTreasureMission> RuneTreasureMissions { private set; get; } = new List<RuneTreasureMission>();
        public override string Name => string.Empty;
        public void InitMissions(List<TargetMission> targetMissions, List<int> missionIds)
        {
            RuneTreasureMissions.Clear();
            foreach (var id in missionIds)
            {
                RuneTreasureMission mission = new RuneTreasureMission(id, this);
                RuneTreasureMissions.Add(mission);
                var targetMission = targetMissions.FirstOrDefault(s => s.CfgId == id);
                if (targetMission != null)
                {
                    mission.InitMissionStep(targetMission);
                }
            }
            EventManager.Dispatch(HotfixEventId.RuneTreasureMissionRedPoint);//每日任务进度变化
        }
        public void UpdateMissions(List<TargetMission> targetMissions)
        {
            foreach (var it in targetMissions)
            {
                var mission = RuneTreasureMissions.FirstOrDefault(s => s.MissionId == it.CfgId);
                if (mission != null)
                    mission.UpdateMissionStep(it);
            }
        }

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.RuneTreasureManager.ReqInit(this);
        }
        public override void Reset()
        {
            RuneTreasureMissions.Clear();
        }
    }
    public class RuneTreasureMission : IActivityItem, IActivityMission
    {
        public Activity HostActivity { get; private set; }
        /// <summary> 任务ID </summary>
        public int MissionId { get; private set; }
        /// <summary> 任务ID </summary>
        public string MissionName { get; private set; }
        /// <summary> 任务类型 </summary>
        public int MissionType { get; private set; }
        /// <summary> 任务描述 </summary>
        public string MissionDescrib { get; private set; }
        /// <summary> 任务进度步数 </summary>
        public int Step { get; private set; }
        /// <summary> 任务进度总步数 </summary>
        public int MaxStep { get; private set; }
        /// <summary> 任务奖励列表 </summary>
        public List<RewardView> RewardList { get; private set; }

        private MissionStatusEnum m_state;
        /// <summary> 任务状态 </summary>
        public MissionStatusEnum State
        {
            get
            {
                return m_state;
            }
            set { m_state = value; }
        }
        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        public bool IsTimelimitMission => m_endTimestamp != -1;

        public int ItemIndex => MissionId;

        public bool IsStart => true;

        public bool NotShowPro { get; set; }

        public DateTime EndTime => default;

        public TimeSpan EndTimeRemain => default;

        private long m_endTimestamp;

        public event Action OnMissionDataUpdated;


        public RuneTreasureMission(int Index, Activity hostActivity)
        {
            HostActivity = hostActivity;
            MissionId = Index;

            var mission = GameDocument.Instance.MissionManager.GetMissionByID(MissionId);
            if (mission != null)
            {
                MaxStep = mission.targetcount;
            }
            else
            {
                Debug.LogError($"Excpetion not find id:{Index} in Mission");
            }
            MissionDescrib = string.Format(GameDocument.Instance.StrLib[mission.missiondesc], mission.targetcount);
            MissionType = (int)mission.missiontype;
            RewardList = new List<RewardView>();
            foreach (var reward in mission.finishreward)
            {
                RewardList.Add(new RewardView(reward));
            }
            m_endTimestamp = -1;
            NotShowPro = false;
        }
        public void DoUpdate(int newStep, MissionStatusEnum newState)
        {
            Step = newStep;
            State = newState;
        }
        public void DoUpdateTime(int newStep, MissionStatusEnum newState)
        {
            bool isChange = newState != State;
            Step = newStep;
            State = newState;
        }
        /// <summary>
        /// 领取任务奖励
        /// </summary>
        /// <returns></returns>
        public virtual async ETTask<RetCode> ClaimRewardAsync()
        {
            var response = await MessageSendHelper.CsClaimactivityreward(
                 new CS_ClaimActivityReward { ActivityId = HostActivity.ID, Index = MissionId });
            State = MissionStatusEnum.MseFinishedAndClaim;
            OnMissionDataUpdated?.Invoke();
            EventManager.Dispatch(HotfixEventId.RuneTreasureMissionRedPoint);//每日任务进度变化
            return response.RetCode;
        }
        public void InitMissionStep(TargetMission targetMission)
        {
            Step = targetMission.Progress;
            State = targetMission.Status;
        }
        public void UpdateMissionStep(TargetMission targetMission)
        {
            bool needChange = false;
            if (Step != targetMission.Progress || State != targetMission.Status)
            {
                needChange = true;
            }
            Step = targetMission.Progress;
            State = targetMission.Status;
            if (needChange)
            {
                OnMissionDataUpdated?.Invoke();
            }
        }
    }
}