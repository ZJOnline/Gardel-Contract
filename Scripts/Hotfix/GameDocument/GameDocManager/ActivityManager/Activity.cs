using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    public interface IActivtyShowTip
    {
        Func<string> TipShow { get; set; }
    }

    public abstract class Activity
    {
        public virtual long ID { get; protected set; }
        public abstract string Name { get; }
        public ActivityTagEnum Tag { get; private set; }
        public virtual string ActivityDescrib { get; }
        /// <summary>
        /// 活动详情
        /// </summary>
        public virtual string ActivityDetails { get; protected set; }
        /// <summary>
        /// 特殊活动自己赋值
        /// </summary>
        public virtual string Icon { get; }
        /// <summary>
        /// 是否使用本地图片
        /// </summary>
        public virtual bool UsLocalImg => false;
        public virtual EnumActivityState State
        {
            get
            {
                var tempNow = CommonTools.ServerTimeByTimeZone;
                var tempat = ActivityTime;
                if (tempNow < tempat.start)
                    return EnumActivityState.CommingSoon;
                else if (tempNow > tempat.end)
                    return EnumActivityState.Overed;
                else
                    return EnumActivityState.Activiting;
            }
        }
        /// <summary>
        /// 活动时间区间(如果是轮询活动,返回下一个最近的活动时间区间)，服务器时区
        /// </summary>
        public virtual (DateTime start, DateTime end) ActivityTime
        {
            get
            {
                if (m_cycleData == null) return (CommonTools.BaseTime, DateTime.MaxValue);

                switch (ActivityCycleType)
                {
                    case CycleTypeEnum.CteCycleDay:
                        return (m_cycleData as Cycle_Day).GetTime();
                    case CycleTypeEnum.CteMonth:
                        return (m_cycleData as Cycle_Month).GetTime();
                    case CycleTypeEnum.CteTimeLimit:
                        return (m_cycleData as Cycle_TimeLimit).GetTime();
                    case CycleTypeEnum.CteWeek:
                        return (m_cycleData as Cycle_Week).GetTime();
                    default:
                        return default;
                }
            }
        }

        /// <summary> 活动周期类型 </summary>
        public CycleTypeEnum ActivityCycleType { get; private set; }
        private object m_cycleData;

        /// <summary> 常驻活动(未定义活动周期) </summary>
        public bool IsResidentActivity
        {
            get
            {
                if (m_cycleData == null) return true;
                if (m_cycleData is Cycle_TimeLimit tlData)
                {
                    if (tlData.BeginTimestamp == -1 || tlData.EndTimestamp == -1)
                        return true;
                }
                if (m_cycleData is Cycle_Day day)
                {
                    if (day.StartOfDay == -1 || day.EndOfDay == -1)
                        return true;
                }
                if (m_cycleData is Cycle_Month month)
                {
                    if (month.StartOfDay == -1 || month.EndOfDay == -1)
                        return true;
                }
                if (m_cycleData is Cycle_Week week)
                {
                    if (week.StartOfDay == -1 || week.EndOfDay == -1)
                        return true;
                }
                return false;
            }
        }

        private bool m_isLoopActivity;
        /// <summary> 是不是轮询活动 </summary>
        public virtual bool IsLoopActivity => m_isLoopActivity;


        private EnumRedDotType redDotType;

        public ActivityTypeEnum ActivityType { get; private set; }

        /// <summary>活动红点类型</summary>
        public virtual EnumRedDotType RedDotType => redDotType;

        ///// <summary> 指示该类型是否点击后红点消失 </summary>
        public bool IsLookDisableRedPoint => RedDotType > 0;
        /// <summary> 活动展示奖励 </summary>
        public List<RewardView> DisplayRewards { get; private set; }
        public virtual EnumClientActivityTabType ActivityPageType { private set; get; }

        public Activity(ClientActivity activityData)
        {
            Init(activityData);
        }

        public virtual void Init(ClientActivity activityData)
        {
            if (activityData == null) return;
            ActivityDetails = activityData.Detail;
            ActivityPageType = activityData.TabType;
            ID = (int)activityData.ActivityType * -1;
            redDotType = activityData.RedDotType;
            ActivityType = activityData.ActivityType;
            Tag = activityData.Tag;
            DisplayRewards = new List<RewardView>();
            if (activityData.DisplayRewards!=null && activityData.DisplayRewards.count>0)
            {
                foreach (var item in activityData.DisplayRewards)
                {
                    DisplayRewards.Add(new RewardView(item));
                }
            }
            if (activityData.CycleTime == null) { ActivityCycleType = CycleTypeEnum.CteTimeLimit; return; }
            else
                UpdateActivityCycleInfo(activityData.CycleTime);
        }

        public virtual void Reset() { }

        protected void UpdateActivityCycleInfo(ActivityTime timeInfo)
        {
            if (timeInfo == null) return;

            ActivityCycleType = timeInfo.TimeType;

            switch (timeInfo.TimeType)
            {
                case CycleTypeEnum.CteTimeLimit:
                    m_cycleData = Cycle_TimeLimit.Parser.ParseFrom(timeInfo.TimeContent);
                    break;
                case CycleTypeEnum.CteCycleDay:
                    m_cycleData = Cycle_Day.Parser.ParseFrom(timeInfo.TimeContent);
                    break;
                case CycleTypeEnum.CteMonth:
                    m_cycleData = Cycle_Month.Parser.ParseFrom(timeInfo.TimeContent);
                    break;
                case CycleTypeEnum.CteWeek:
                    m_cycleData = Cycle_Week.Parser.ParseFrom(timeInfo.TimeContent);
                    break;
            }
        }

        /// <summary>
        /// 根据活动状态获得时间间隔(活动多久开始 or 活动多久结束)
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetStateRelativeTimeSpan()
        {
            TimeSpan res = TimeSpan.Zero;
            var tempat = ActivityTime;

            switch (State)
            {
                case EnumActivityState.CommingSoon:
                    res = tempat.start - CommonTools.ServerTimeByTimeZone; break;
                case EnumActivityState.Activiting:
                    res = tempat.end - CommonTools.ServerTimeByTimeZone; break;
            }

            return res < TimeSpan.Zero ? TimeSpan.Zero : res;
        }

        /// <summary>
        /// 获取时间显示格式文本
        /// </summary>
        /// <returns></returns>
        public virtual (string cycleTip, string timeRange) GetActivityTimeDescribe()
        {
            var strlib = GameDocument.Instance.StrLib;
            DateTime today = CommonTools.ServerTimeByTimeZone.Date;
            DateTime begin = default;
            DateTime end = default;
            string cycleTip = string.Empty;
            string timeRange = string.Empty;

            switch (m_cycleData)
            {
                case Cycle_Day day:
                    cycleTip = strlib[2190];
                    begin = today.AddMinutes(day.StartOfDay);
                    end = today.AddMinutes(day.EndOfDay);
                    timeRange = string.Format(
                        strlib[2188],
                        $"{begin.Hour:00}:{begin.Minute:00}",
                        $"{end.Hour:00}:{end.Minute:00}",
                        end.Day > begin.Day ? strlib[2189] : string.Empty);
                    break;
                case Cycle_Month month:
                    cycleTip = strlib[2191];
                    begin = today.AddMinutes(month.StartOfDay);
                    end = today.AddMinutes(month.EndOfDay);
                    foreach (var day in month.DayOfMonth)
                        cycleTip += string.Format(strlib[2192], day) + " ";
                    timeRange = string.Format(
                        strlib[2188],
                        $"{begin.Hour:00}:{begin.Minute:00}",
                        $"{end.Hour:00}:{end.Minute:00}",
                        end.Day > begin.Day ? strlib[2189] : string.Empty);
                    break;
                case Cycle_Week week:
                    cycleTip = strlib[2193];
                    begin = today.AddMinutes(week.StartOfDay);
                    end = today.AddMinutes(week.EndOfDay);
                    foreach (var day in week.DayOfWeekList)
                        cycleTip += day.GetWeekDayString() + " ";
                    timeRange = string.Format(
                        strlib[2188],
                        $"{begin.Hour:00}:{begin.Minute:00}",
                        $"{end.Hour:00}:{end.Minute:00}",
                        end.Day > begin.Day ? strlib[2189] : string.Empty);
                    break;
                case Cycle_TimeLimit _:
                    var limitTime = ActivityTime;
                    timeRange = string.Format(strlib[2201],
                        limitTime.start.Year, limitTime.start.Month, limitTime.start.Day, limitTime.start.Hour, limitTime.start.Minute,
                        limitTime.end.Year, limitTime.end.Month, limitTime.end.Day, limitTime.end.Hour, limitTime.end.Minute
                        );
                    break;
            }

            return (cycleTip, timeRange);
        }


        /// <summary>
        /// 处理刷新道具or状态or任务等
        /// 使用请重载
        /// </summary>
        /// <param name="msg"></param>
        public virtual void OnRefreshActivity(RefreshActivity msg) { }
        public enum EnumActivityState
        {
            NULL,
            /// <summary> 活动即将到来 </summary>
            CommingSoon,
            /// <summary> 活动进行中 </summary>
            Activiting,
            /// <summary> 活动已结束 </summary>
            Overed
        }
    }
}
