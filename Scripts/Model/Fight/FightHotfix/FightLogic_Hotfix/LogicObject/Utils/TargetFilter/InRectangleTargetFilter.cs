using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject.Utils.TargetFilter
{
    public class InRectangleTargetFilter : BaseTargetFilter
    {
        protected override bool IsInRange(LogicLiveObject liveObject, object[] datas)
        {
            Fix64 xMin = (Fix64)datas[0];
            Fix64 xMax = (Fix64)datas[1];
            Fix64 zMin = (Fix64)datas[2];
            Fix64 zMax = (Fix64)datas[3];
            return liveObject.LogicPosX >= xMin
                && liveObject.LogicPosX <= xMax
                && liveObject.LogicPosZ >= zMin
                && liveObject.LogicPosZ <= zMax;
        }
    }
}
