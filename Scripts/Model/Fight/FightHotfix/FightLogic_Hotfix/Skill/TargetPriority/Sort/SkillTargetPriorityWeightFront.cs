using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightFront : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        if (target.Camp == FightLogic_Hotfix.Scripts.Data.CampEnum.Blue)
        {
            return -target.LogicPosX;
        }
        else
        {
            return target.LogicPosX;
        }
    }
}
