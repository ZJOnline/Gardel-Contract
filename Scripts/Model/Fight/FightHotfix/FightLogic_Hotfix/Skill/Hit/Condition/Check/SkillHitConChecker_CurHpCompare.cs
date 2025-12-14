using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillHitConChecker_CurHpCompare : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        SkillHitNodeCondition_CurHpCompare conditionCurHp = condition as SkillHitNodeCondition_CurHpCompare;
        Fix64 tarCurHp = target.CurHp;
        Fix64 compareHp = Fix64.Zero;
        switch (conditionCurHp.hpCompareEnum)
        {
            case HP_COMPARE_ENUM.AttackerCurHp:
                compareHp = attacker.CurHp;
                break;
            case HP_COMPARE_ENUM.AttackerMaxHp:
                compareHp = attacker.MaxHp;
                break;
            case HP_COMPARE_ENUM.SelfMaxHp:
                compareHp = target.MaxHp;
                break;
        }
        return FightFormula.CompareByOp(tarCurHp, compareHp, conditionCurHp.compareOp, conditionCurHp.dataType, (Fix64)conditionCurHp.value);
    }
}
