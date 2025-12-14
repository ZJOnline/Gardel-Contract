using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.StealProperty)]
public class SkillEffect_StealProperty : SkillEffectBase
{
    private AttributeEnum _attrId;//偷取属性
    private Fix64 _stealPersent;//偷取百分比

    private Fix64 _realStealValue;
    protected override void OnInit()
    {
        _attrId = (AttributeEnum)(int)_args[2];
        _stealPersent = (Fix64)_args[3];
    }

    protected override void OnDispose()
    {
        _realStealValue = Fix64.Zero;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        Fix64 attackerAttr = attacker.GetAttribute(_attrId);//攻击者总属性
        Fix64 targetAttrValue = target.GetAttributeValue(_attrId);//目标基础属性
        if (targetAttrValue <= Fix64.Zero)
            return;
        var stealValue = _stealPersent / PropertyUtil.PERSCENT_RATE * targetAttrValue;
        var minStealValue = Fix64.Min(attackerAttr, stealValue);
        _realStealValue = minStealValue * count;
        attacker.ChangeAttribute(_attrId, _realStealValue, AttrParamEnum.Value2);
        target.ChangeAttribute(_attrId, -_realStealValue, AttrParamEnum.Value2);
        attacker.CastEvent(LogicObjectEvent.FightHudAttribute, _attrId, _realStealValue);
        target.CastEvent(LogicObjectEvent.FightHudAttribute, _attrId, -_realStealValue);
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        if (_realStealValue != Fix64.Zero)
        {
            if (!attacker.IsDead && !attacker.IsDispose)
            {
                attacker.ChangeAttribute(_attrId, -_realStealValue, AttrParamEnum.Value2);
                attacker.CastEvent(LogicObjectEvent.FightHudAttribute, _attrId, -_realStealValue);
            }
            if (!target.IsDead && !target.IsDispose)
            {
                target.ChangeAttribute(_attrId, _realStealValue, AttrParamEnum.Value2);
                target.CastEvent(LogicObjectEvent.FightHudAttribute, _attrId, _realStealValue);
            }
            _realStealValue = Fix64.Zero;
        }
    }
}
