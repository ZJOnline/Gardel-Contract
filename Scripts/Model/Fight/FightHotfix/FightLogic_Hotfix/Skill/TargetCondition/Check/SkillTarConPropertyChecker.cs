using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTarConPropertyChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_Property conditionProperty = condition as SkillTargetCondition_Property;
        Fix64 tarProperty = target.GetAttribute(conditionProperty.attributeId);
        Fix64 compareProperty = attacker.GetAttribute(conditionProperty.attributeId);
        return FightFormula.CompareByOp(tarProperty, compareProperty, conditionProperty.compareOp, conditionProperty.dataType, (Fix64)conditionProperty.value);
    }
}
