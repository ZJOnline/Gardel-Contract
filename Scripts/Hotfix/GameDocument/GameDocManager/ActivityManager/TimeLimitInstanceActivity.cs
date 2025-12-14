using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 限时副本活动,包含外敌入侵和积分副本
    /// </summary>
    public class TimeLimitInstanceActivity : Activity, IShowActivityWithEffectLabel
    {
        public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattNormal;
        public override EnumActivityState State => EnumActivityState.Activiting;
        public override string Name => GameDocument.Instance.StrLib[2202];

        public string PageNodeName => "LimitInstancePage";

        public bool EnableEffect
        {
            get
            {
                var enemyActivity = GameDocument.Instance.ActivityManager.EnemyIntrusionActivity;
                if (enemyActivity.State == EnumActivityState.CommingSoon)
                    return enemyActivity.GetStateRelativeTimeSpan().TotalMinutes < 15;
                else if (enemyActivity.State == EnumActivityState.Activiting)
                    return true;

                return false;
            }
        }

        public TimeLimitInstanceActivity() : base(null)
        {
        }
    }
}
