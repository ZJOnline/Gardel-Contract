using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    public class NoviceActivityMission : IActivityMission
    {
        /// <summary> 任务ID </summary>
        public int MissionId { get; private set; }
        /// <summary> 任务名字 </summary>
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
        /// <summary> 任务状态 </summary>
        public MissionStatusEnum State { get; private set; }
        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        public bool IsTimelimitMission => false;

        public int ItemIndex => MissionId;

        public DateTime EndTime => DateTime.Now;

        public TimeSpan EndTimeRemain => TimeSpan.Zero;

        public bool IsStart => GameDocument.Instance.NoviceCreditManager.CurrentDay >= openDay;

        public bool NotShowPro => false;


        private int openDay;

        /// <summary> 当任务数据发生变化时触发 </summary>
        public event Action OnMissionDataUpdated;

        public NoviceActivityMission(NoviceTask task)
        {
            MissionId = task.id;
            MissionName = GameDocument.Instance.StrLib[task.missionname];
            MissionType = task.missiontype;
            MaxStep = task.targetcount;
            MissionDescrib = string.Format(GameDocument.Instance.StrLib[task.missiondesc], MaxStep);
            RewardList = new List<RewardView>();
            openDay = task.openday;
            foreach (List<int> reward in task.finishreward)
            {
                RewardList.Add(new RewardView(reward));
            }
        }
        public void InitData(int newStep, MissionStatusEnum newState)
        {
            Step = newStep;
            State = newState;
        }
        public void DoUpdate(int newStep, MissionStatusEnum newState)
        {
            Step = newStep;
            State = newState;
            OnMissionDataUpdated?.Invoke();
        }
    }

    public class NoviceCreditDataActivity : Activity, IShowActivity, IRequestableActivity, IActivityRedGetAward
    {
        public override EnumActivityState State => EnumActivityState.Activiting;
        public string PageNodeName => string.Empty;

        public override string Name => GameDocument.Instance.StrLib[1348];

        public List<IActivityMission> MissionList
        {
            get;
        }

        public int HasGetAwardCount
        {
            get
            {
                int count = 0;
                NoviceCreditManager manager = GameDocument.Instance.NoviceCreditManager;
                count += manager.CanGetCount;
                int currentCredit = GameDocument.Instance.NoviceCreditManager.CurrentCredit;
                foreach (Excel.NoviceCredit credit in manager.NoviceCreditCfg)
                {
                    if (credit.points <= currentCredit && !manager.HasGetViewCredit.Contains(credit.points))
                    {
                        count++;
                    }
                }
                return count;

            }
        }

        public NoviceCreditDataActivity(ClientActivity clientActivity) : base(clientActivity)
        {

        }
        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.NoviceCreditManager.RequestClaimNovice();
        }
    }
}