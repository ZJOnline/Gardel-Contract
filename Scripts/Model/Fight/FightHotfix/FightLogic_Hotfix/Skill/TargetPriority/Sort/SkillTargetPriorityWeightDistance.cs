using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightDistance : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        //return FixVector3.SqrDistance(attacker.LogicPos, target.LogicPos);
        return Fix64.Abs(attacker.LogicPosX - target.LogicPosX) + Fix64.Abs(attacker.LogicPosZ - target.LogicPosZ);
    }
}
