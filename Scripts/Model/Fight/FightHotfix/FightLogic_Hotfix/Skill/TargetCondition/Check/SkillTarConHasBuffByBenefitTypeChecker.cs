using FightLogic_Hotfix.Scripts.LogicObject;

public class SkillTarConHasBuffByBenefitTypeChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_HasBuffByBenefitType cond = condition as SkillTargetCondition_HasBuffByBenefitType;
        return target.HasBuffByBenefitType(cond.benefitType);
    }
}
