using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightDistanceSkillPos : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        return Fix64.Abs(attacker.CurSkillCastPos.x - target.LogicPosX) + Fix64.Abs(attacker.CurSkillCastPos.z - target.LogicPosZ);
    }
}
