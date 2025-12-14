using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
/// <summary>
/// 单次受到的伤害与最大血量比较
/// </summary>
public class BuffTriggerCondition_BeDamagedCompareMaxHpRate : BuffTriggerCondition_Base
{
    private int _targetType;
    private COMPARE_OP _compareOp;
    private Fix64 _comparePersent;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _compareOp = (COMPARE_OP)_args[2];
        _comparePersent = (Fix64)_args[3];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        Fix64 damagedValue = _context.beDamagedValue;
        Fix64 compareValue = target.MaxHp * _comparePersent / PropertyUtil.PERSCENT_RATE;
        return FightFormula.CompareByOp(damagedValue, compareValue, _compareOp);
    }

}
