using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTargetPriorityWeightSpecialState : SkillTargetPriorityWeightBase
{
    protected override Fix64 OnGetWeight(LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        SkillTargetPrioritySpecialState priorityState = priority as SkillTargetPrioritySpecialState;
        bool hasSpecialState = target.HasSpecialState(priorityState.state);
        return hasSpecialState ? Fix64.Zero : Fix64.One;
    }
}
