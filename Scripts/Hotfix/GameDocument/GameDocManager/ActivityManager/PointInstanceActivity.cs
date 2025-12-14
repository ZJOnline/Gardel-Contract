using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 积分副本活动
    /// </summary>
    public class PointInstanceActivity : Activity, IRequestableActivity, IShowRewardActivity
    {
        public override string Name => GameDocument.Instance.StrLib[2205];
        public override (DateTime start, DateTime end) ActivityTime
        {
            get
            {
                var plan = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan();
                return (plan.StartTime, plan.EndTime);
            }
        }

        public override (string cycleTip, string timeRange) GetActivityTimeDescribe()
        {
            var limitTime = ActivityTime;
            var timeRange = string.Format(GameDocument.Instance.StrLib[2201],
                limitTime.start.Year, limitTime.start.Month, limitTime.start.Day, limitTime.start.Hour, limitTime.start.Minute,
                limitTime.end.Year, limitTime.end.Month, limitTime.end.Day, limitTime.end.Hour, limitTime.end.Minute
                );

            return (string.Empty, timeRange);
        }



        public IList<RewardView> ShowRewardList
        {
            get
            {
                var plan = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan();
                return plan.ShowRewardList;
            }
        }

        public PointInstanceActivity(ClientActivity activityData)
            : base(activityData)
        {
        }

        public void OpenActivity()
        {
            if (State != EnumActivityState.Activiting) return;

            GameDocument.Instance.UIManager.ShowUI<PointInstanceView>();
        }

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.PoinInstanceManager.UpdateData();
        }
    }
}
