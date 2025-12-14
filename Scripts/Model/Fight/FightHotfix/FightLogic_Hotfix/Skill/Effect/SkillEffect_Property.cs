using Excel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.Property)]
public class SkillEffect_Property : SkillEffectBase
{
    private AttributeEnum _attrId;
    private Fix64 _value;
    private AttrParamEnum _attrParamEnum;
    private ChangeMaxHpEnum _changeMaxHpEnum;
    protected override void OnInit()
    {
        _attrId = (AttributeEnum)(int)_args[2];
        _value = (Fix64)_args[3];
        _attrParamEnum = (AttrParamEnum)(int)_args[4];
        _changeMaxHpEnum = (ChangeMaxHpEnum)(_args.Count > 5 ? (int)(_args[5]) : 0);
    }
    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        Fix64 totalValue = ChangeAttribute(target, count, true);
        if (target.IsBorn)
        {
            target.CastEvent(LogicObjectEvent.FightHudAttribute, _attrId, totalValue);
        }
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        ChangeAttribute(target, count, false);
    }

    protected override void OnDispose()
    {
    }

    private Fix64 ChangeAttribute(LogicLiveObject target, int count, bool isDo)
    {
        int sign = isDo ? 1 : -1;
        var totalValue = _value * count * sign;
        target.ChangeAttribute(_attrId, totalValue, _attrParamEnum, _changeMaxHpEnum);
        return totalValue;
    }
}
