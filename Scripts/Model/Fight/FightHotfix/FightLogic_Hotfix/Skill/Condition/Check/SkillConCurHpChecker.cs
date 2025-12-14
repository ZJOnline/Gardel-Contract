using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillConCurHpChecker : SkillConBaseChecker
{
    private SkillConditionCurHp _conditionCurHp;
    private Fix64 _value;
    public override bool IsMatch()
    {
        Fix64 curHp = Caster.CurHp;
        if(_conditionCurHp.dataType == DATA_TYPE.Value)
        {
            return FightFormula.CompareByOp(curHp, _value, _conditionCurHp.compareOp);
        }
        else
        {
            Fix64 maxHp = Caster.MaxHp;
            Fix64 rate = curHp / maxHp * PropertyUtil.PERSCENT_RATE;
            return FightFormula.CompareByOp(rate, _value, _conditionCurHp.compareOp);
        }
    }

    protected override void OnDispose()
    {
        _conditionCurHp = null;
    }

    protected override void OnInit(SkillConditionBase condition)
    {
        _conditionCurHp = condition as SkillConditionCurHp;
        _value = (Fix64)_conditionCurHp.value;
    }
}
