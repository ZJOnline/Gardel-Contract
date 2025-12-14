using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject.Utils.TargetFilter
{
    public class InCircleTargetFilter : BaseTargetFilter
    {
        protected override bool IsInRange(LogicLiveObject liveObject, object[] datas)
        {
            FixVector3 center = (FixVector3)datas[0];
            Fix64 radias = (Fix64)datas[1];
            if (radias <= Fix64.Zero)
            {
                return true;
            }
            else
            {
                return FixVector3.SqrDistance(center, liveObject.LogicPos) <= radias * radias;
            }
        }
    }
}
