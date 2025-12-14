using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightCurHp : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        return target.CurHp;
    }
}
