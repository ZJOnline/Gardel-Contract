using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightProperty : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        SkillTargetPriorityProperty priorityProperty = priority as SkillTargetPriorityProperty;
        return target.GetAttribute(priorityProperty.attributeId);
    }
}
