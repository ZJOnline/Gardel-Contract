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
using Google.Protobuf.Collections;

namespace ETHotfix
{
    /// <summary>
    /// 累积在线系列活动
    /// </summary>
    public interface ICumulativeOnlineActivity
    {
        /// <summary>
        /// 单位秒
        /// </summary>
        TimeSpan CurrentTime { get; }      
        Action TimeUpdateActicon { get; set; }
        void RefreshTime();
        void OnSCUpdate(long currenTime, int onlineTime);
        ActivityTypeEnum ActivityType { get; }
    }

    public class CumulativeOnlineActivity : GeneralActivity, ICumulativeOnlineActivity, IActivityLoader
    {
        public TimeSpan CurrentTime
        {
            get
            {
                return TimeSpan.FromSeconds((int)(CommonTools.CurrentTimestamp - reqTime) / 1000 + reqCumulativeTime);
            }
        }
        public override string ActivityDescrib
        {
            get => string.Format(base.ActivityDescrib, CurrentTime.ToStr(ShowTimeType.NotShowSeceond));
        }
        public Action TimeUpdateActicon { get; set; }
        public ActivityTypeEnum ActivityType { get => activityType; }
        public ActivityTypeEnum activityType;
        /// <summary>
        /// 请求时间戳
        /// </summary>
        private long reqTime;
        /// <summary>
        /// 累积时长
        /// </summary>
        private int reqCumulativeTime;


        public CumulativeOnlineActivity(ClientActivity activityData) : base(activityData)
        {
        }
        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            activityType = activityData.ActivityType;
            ParseParams(activityData.OtherParams);
            RefreshTime();
        }
        public void ParseParams(RepeatedField<string> OtherParams)
        {
            if (OtherParams.count == 2)
            {
                //baseTip = OtherParams[0];
                reqTime = long.Parse(OtherParams[0]);
                reqCumulativeTime = int.Parse(OtherParams[1]);
            }
            else
            {
                Debug.LogError("累计在线活动服务器参数错误");
            }
        }


        /// <summary>
        /// 服务器同步时间
        /// </summary>
        public void OnSCUpdate(long currenTime, int onlineTime)
        {
            reqTime = currenTime;
            reqCumulativeTime = onlineTime;
            RefreshTime();
        }
        public void RefreshTime()
        {
            int nowTime = (int)CurrentTime.TotalSeconds;
            bool isCanGetAward = false;
            foreach (var it in MissionList)
            {
                var mission = it as ActivityMission;
                MissionStatusEnum statusEnum = it.State;
                MissionStatusEnum lastStatusEnum = it.State;
                if (statusEnum == MissionStatusEnum.MseUnFinished)
                {
                    statusEnum = nowTime >= it.MaxStep ? MissionStatusEnum.MseFinished : MissionStatusEnum.MseUnFinished;
                    if (it.IsTimelimitMission && it.EndTimeRemain.Ticks <= 0)
                    {
                        mission.State = MissionStatusEnum.MseExpired;
                    }
                    if (statusEnum == MissionStatusEnum.MseFinished)
                    {
                        mission.DoUpdate(nowTime, statusEnum);
                        if (lastStatusEnum == MissionStatusEnum.MseUnFinished) {
                            isCanGetAward = true;
                        }
                    }
                }
            }
            if (isCanGetAward) {
                EventManager.Dispatch(HotfixEventId.OnlineActivityFinshAward,this);
            }
            TimeUpdateActicon?.Invoke();
        }
        /// <summary>
        /// 重置累积活动
        /// </summary>
        public override void ResetActivityRefreshTime(long endTime)
        {
            reqTime = (long)(CommonTools.CurrentTimestamp);
            reqCumulativeTime = 0;
            TimeUpdateActicon?.Invoke();
            base.ResetActivityRefreshTime(endTime);
        }
        public override void Reset()
        {
            reqCumulativeTime = 0;
            reqTime = (long)(CommonTools.CurrentTimestamp);
        }
    }
}