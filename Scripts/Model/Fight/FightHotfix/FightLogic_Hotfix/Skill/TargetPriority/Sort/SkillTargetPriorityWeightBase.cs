using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public abstract class SkillTargetPriorityWeightBase
{
    public Fix64 GetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        Fix64 weight = OnGetWeight(attacker, target, priority);
        return priority.isReverse ? -weight : weight;
    }

    protected abstract Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority);
}
