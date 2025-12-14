using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 积分副本模块
    /// </summary>
    public class PoinInstanceManager : GameDocManagerBase
    {
        private List<PointInstancePlan> _pointInstancePlanList;
        private List<PointInstancePlan> m_pointInstancePlanList
        {
            get
            {
                if (_pointInstancePlanList == null)
                {
                    _pointInstancePlanList = new List<PointInstancePlan>();
                    foreach (PointCopyOpenTime config in GameDoc.ExcelLoader.GetExcelData<PointCopyOpenTime>())
                    {
                        _pointInstancePlanList.Add(new PointInstancePlan(config));
                    }
                }
                return _pointInstancePlanList;
            }
            set { _pointInstancePlanList = value; }
        }

        /// <summary> 当前玩家积分 </summary>
        public int PointValue { get; private set; }
        /// <summary> 积分副本入场券数量 </summary>
        public long EnterTicketCount => GameDoc.ActivityManager.GetActivityCurrencyCount(1);

        public bool isShowEnter { get; private set; }

        public event Action OnPointValueChanged;
        public event Action OnPointRewardStateChanged;
        public event Action<int> OnStageUnlocked;


        private HashSet<int> UnlockedStageList = new HashSet<int>();
        private List<int> unlockedStageTask = new List<int>();
        private List<int> CanSweepId = new List<int>();
        protected override void OnInit()
        {

        }

        public async ETTask<SC_ClaimPointCopyReward> ClaimReward(PointInstancePlan.PointReward dataContext)
        {
            var response = await MessageSendHelper.CsClaimpointcopyreward(new CS_ClaimPointCopyReward { Index = dataContext.Index });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                dataContext.IsClaimed = true;
            }

            OnPointRewardStateChanged?.Invoke();

            return response;
        }


        public async void CsSweeppointcopy(int index)
        {
            var response = await MessageSendHelper.CsSweeppointcopy(new CS_SweepPointCopy() { Index = index });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                //PointValue = response.NewPoint;
                //OnPointRewardStateChanged?.Invoke();
                //OnPointValueChanged?.Invoke();

            }
        }


        public bool IsStageLocked(int stageCfgId)
        {
            return !UnlockedStageList.Contains(stageCfgId);
        }

        public bool IsCanSweep(int stageCfgId)
        {
            return !CanSweepId.Contains(stageCfgId);
        }
        public async void ShowEnter( )
        {
            var response = await MessageSendHelper.CsPointcopyalreadypopview(new CS_PointCopyAlreadyPopView(), SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                isShowEnter = false;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async ETTask UpdateData()
        {
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.ClaimPointCopyInfo);
            var response = await MessageSendHelper.CsClaimpointcopyinfo(new CS_ClaimPointCopyInfo());
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.ClaimPointCopyInfo);
            unlockedStageTask.Clear();
            UnlockedStageList.Clear();
            CanSweepId.Clear();
            foreach (var lockId in response.UnlockBattleId)
                UnlockedStageList.Add(lockId);

            //初始化
            foreach (var pointRewardTask in GetCurrentPlan().RewardList)
            {
                if (response.ClaimedIndex.Contains(pointRewardTask.Index))
                    pointRewardTask.IsClaimed = true;
                else
                    pointRewardTask.IsClaimed = false;
            }

            foreach (var item in response.CanSweepId)
            {
                CanSweepId.Add(item);
            }

            PointValue = response.Point;
            isShowEnter = response.NewPointCopy;
            OnPointRewardStateChanged?.Invoke();
        }

        public List<int> PeekUpUnlockTask()
        {
            var temp = unlockedStageTask.ToList();
            unlockedStageTask.Clear();
            return temp;
        }

        public override void Reset()
        {
            PointValue = 0;
            m_pointInstancePlanList = null;
        }

        [MessageHandler(MessageId.SC_ClaimPointCopyInfo)]
        void OnPointChanged(SC_ClaimPointCopyInfo msg)
        {
            PointValue = msg.Point;
            OnPointValueChanged?.Invoke();
            foreach (var unlockedId in msg.UnlockBattleId)
            {
                if (!UnlockedStageList.Contains(unlockedId))
                {
                    UnlockedStageList.Add(unlockedId);
                    unlockedStageTask.Add(unlockedId);
                    OnStageUnlocked?.Invoke(unlockedId);
                }
                foreach (var item in msg.CanSweepId)
                {
                    if (!CanSweepId.Contains(item))
                    {
                        CanSweepId.Add(item);
                    }
                }
            }

            OnPointRewardStateChanged?.Invoke();
        }



        [MessageHandler(MessageId.SC_RefreshPointCopyScore)]
        void scRefreshPointCopyScore(SC_RefreshPointCopyScore msg)
        {
            PointValue = msg.NewPoint;
            OnPointValueChanged?.Invoke();
            OnPointRewardStateChanged?.Invoke();
        }
        /// <summary>
        /// 获取所有计划中最近的一个计划(包括正在进行的计划)
        /// </summary>
        /// <returns></returns>
        public PointInstancePlan GetCurrentPlan()
        {
            var nowTime = CommonTools.ServerTimeByTimeZone;
            //根据距离当前时间的差值进行正序排序
            m_pointInstancePlanList = m_pointInstancePlanList.OrderBy(plan => plan.GetTimeSpanWithNow(nowTime)).ToList();
            return m_pointInstancePlanList[0];
        }
    }
}
