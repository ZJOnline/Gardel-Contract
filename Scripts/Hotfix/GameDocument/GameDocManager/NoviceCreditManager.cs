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
    public class NoviceCreditPoint : IPoint
    {
        private int point;
        public int Point => point;
        public RewardView RewardView;
        public NoviceCreditPoint(Excel.NoviceCredit noviceCredit)
        {
            point = noviceCredit.points;
            RewardView = new RewardView(noviceCredit.award);
        }
    }
    /// <summary>
    /// 新手积分活动
    /// </summary>
    public partial class NoviceCreditManager : GameDocManagerBase
    {
        MultiKeyDictionary<NoviceTask> noviceTask;
        public MultiKeyDictionary<NoviceTask> NoviceTask
        {
            get { return noviceTask; }
        }
        MultiKeyDictionary<Excel.NoviceCredit> noviceCreditCfg;
        public MultiKeyDictionary<Excel.NoviceCredit> NoviceCreditCfg
        {
            get { return noviceCreditCfg; }
        }
        public TimeSpan EndTime
        {
            get
            {
                if (NoviceCredit == null)
                    return TimeSpan.FromDays(0);
                return TimeSpan.FromDays(NoviceTask.First().closeday) - TimeSpan.FromMilliseconds(CommonTools.CurrentTimestamp - NoviceCredit.StartTime);
            }
        }
        /// <summary>
        /// 更新进度
        /// </summary>
        public event System.Action UpdateProgress;

        private Dictionary<int, List<IActivityMission>> activityMissions;
        public Dictionary<int, List<IActivityMission>> ActivityMissions
        {
            get { return activityMissions; }
        }
        /// <summary>
        /// 当前天数
        /// </summary>
        public int CurrentDay => CommonTools.GetDaysByStartTimestamp(NoviceCredit.StartTime);

        public event System.Action RestToNewDayAction;
        /// <summary>
        /// 当前积分
        /// </summary>
        public int CurrentCredit
        {
            get => NoviceCredit == null ? 0 : NoviceCredit.CurPoint;
        }
        /// <summary>
        /// 已经领取的积分
        /// </summary>
        public List<int> HasGetViewCredit
        {
            get => NoviceCredit == null ? new List<int>() : NoviceCredit.ClaimReward.ToList();
        }

        public List<NoviceCreditPoint> NoviceCreditPoints = new List<NoviceCreditPoint>();
        Proto.NoviceCredit NoviceCredit;
        /// <summary>
        /// 是否有可领取的奖励
        /// </summary>
        public Action<int> HasCanGet;
        protected override void OnInit()
        {
            base.OnInit();
            noviceCreditCfg = GameDoc.ExcelLoader.GetExcelData<Excel.NoviceCredit>();
            foreach (Excel.NoviceCredit it in noviceCreditCfg)
            {
                NoviceCreditPoints.Add(new NoviceCreditPoint(it));
            }
            noviceTask = GameDoc.ExcelLoader.GetExcelData<NoviceTask>();
        }
        private void InitActivity()
        {
            activityMissions = new Dictionary<int, List<IActivityMission>>();
            foreach (NoviceTask task in noviceTask)
            {
                if (!activityMissions.ContainsKey(task.openday))
                {
                    activityMissions.Add(task.openday, new List<IActivityMission>());
                }
                activityMissions[task.openday].Add(new NoviceActivityMission(task));
            }
        }
        public void RestToNewDayData()
        {//新的一天刷新刷新
            RestToNewDayAction?.Invoke();
        }
        public async ETTask RequestClaimNovice()
        {
            SC_ClaimNovice request = await MessageSendHelper.CsClaimnovice(new CS_ClaimNovice());
            if (request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                InitActivity();
                NoviceCredit = request.Novice;
                foreach (var pro in NoviceCredit.MissionPro)
                {
                    foreach (var it in activityMissions)
                    {
                        foreach (NoviceActivityMission item in it.Value)
                        {
                            if (pro.CfgId == item.MissionId)
                            {
                                item.InitData(pro.Progress, pro.Status);
                                break;
                            }
                        }
                    }
                }
                RefreshCanGetCount();
            }
        }
        public int CanGetCount = 0;
        /// <summary>
        /// 刷新可获得奖励的数量
        /// </summary>
        void RefreshCanGetCount()
        {
            CanGetCount = 0;
            int currentDay = CurrentDay;
            foreach (var pro in NoviceCredit.MissionPro)
            {
                foreach (var it in activityMissions)
                {
                    if (it.Key <= currentDay)
                    {
                        foreach (NoviceActivityMission item in it.Value)
                        {
                            if (pro.CfgId == item.MissionId)
                            {
                                if (pro.Status == MissionStatusEnum.MseFinished)
                                    CanGetCount++;
                            }
                        }
                    }
                }
            }
            HasCanGet?.Invoke(CanGetCount);
        }
        /// <summary>
        ///  type :1,普通任务。2,积分任务
        /// </summary>
        /// <param name="type"></param>
        /// <param name="id"></param>
        public async void RequestClaimNoviceReward(int type, int id)
        {
            SC_ClaimNoviceReward request = await MessageSendHelper.CsClaimnovicereward(new CS_ClaimNoviceReward() { Type = type, Id = id });
            if (request.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(request.RetCode.RetCode_, request.RetCode.Params);
            }
        }
        [MessageHandler(MessageId.SC_RefreshNovicePro)]
        public void RefreshNovicePro(SC_RefreshNovicePro novicePro)
        {
            if (GameDoc.ActivityManager.NoviceCreditDataActivity == null)
                return;
            if (NoviceCredit == null)
            {
                return;
            }
            NoviceCredit.CurPoint = novicePro.CurPoint;
            NoviceCredit.ClaimReward = (novicePro.ClaimedReward);
            foreach (var pro in novicePro.NewPro)
            {
                bool isFind = false;
                foreach (var it in NoviceCredit.MissionPro)
                {
                    if (it.CfgId == pro.CfgId)
                    {
                        it.Progress = pro.Progress;
                        it.Status = pro.Status;
                        isFind = true;
                    }
                }
                if (!isFind)
                {
                    NoviceCredit.MissionPro.Add(pro);
                }
            }
            foreach (var pro in novicePro.NewPro)
            {
                bool isFind = false;
                foreach (var it in ActivityMissions)
                {
                    foreach (var item in it.Value)
                    {
                        NoviceActivityMission data = item as NoviceActivityMission;
                        if (data.MissionId == pro.CfgId)
                        {
                            data.DoUpdate(pro.Progress, pro.Status);
                            isFind = true;
                            break;
                        }
                    }
                    if (isFind)
                    {
                        break;
                    }
                }
                if (!isFind)
                {
                    Debug.Log("not find id==>>" + pro.CfgId);
                }
            }
            UpdateProgress?.Invoke();
            RefreshCanGetCount();
        }
        public override void Reset()
        {
            NoviceCredit = null;
            activityMissions?.Clear();
            CanGetCount = 0;
        }
    }
}