using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTarConCurHpChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_CurHp conditionCurHp = condition as SkillTargetCondition_CurHp;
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
