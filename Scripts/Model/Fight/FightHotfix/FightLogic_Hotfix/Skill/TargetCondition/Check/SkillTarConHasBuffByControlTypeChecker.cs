using FightLogic_Hotfix.Scripts.LogicObject;

public class SkillTarConHasBuffByControlTypeChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_HasBuffByControlType cond = condition as SkillTargetCondition_HasBuffByControlType;
        return target.HasBuffByControlType(cond.controlType);
    }
}
