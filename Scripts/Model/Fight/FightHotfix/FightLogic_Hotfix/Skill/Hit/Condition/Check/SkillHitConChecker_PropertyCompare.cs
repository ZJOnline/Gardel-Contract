using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillHitConChecker_PropertyCompare : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        SkillHitNodeCondition_PropertyCompare conditionProperty = condition as SkillHitNodeCondition_PropertyCompare;
        Fix64 tarProperty = target.GetAttribute(conditionProperty.attributeId);
        Fix64 compareProperty = attacker.GetAttribute(conditionProperty.attributeId);
        return FightFormula.CompareByOp(tarProperty, compareProperty, conditionProperty.compareOp, conditionProperty.dataType, (Fix64)conditionProperty.value);
    }
}
