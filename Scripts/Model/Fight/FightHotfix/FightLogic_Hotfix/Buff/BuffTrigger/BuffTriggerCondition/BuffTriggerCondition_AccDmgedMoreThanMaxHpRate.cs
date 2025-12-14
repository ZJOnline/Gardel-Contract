using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

/// <summary>
/// Buff拥有者累计受到的伤害大于最大生命百分比
/// </summary>
public class BuffTriggerCondition_AccDmgedMoreThanMaxHpRate : BuffTriggerCondition_Base
{
    private Fix64 _compareValue;
    private Fix64 _totalValue;
    protected override void OnInit()
    {
        _totalValue = Fix64.Zero;
        _compareValue = _buffBase.Owner.InitMaxHp * (Fix64)_args[1];
        _buffBase.Owner.EventCtrl.Regist<LogicLiveObject, Fix64>(LogicEventCtrl.LogicEventId.BeDamagedPost, OnDamaged);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<LogicLiveObject, Fix64>(LogicEventCtrl.LogicEventId.BeDamagedPost, OnDamaged);
    }

    public override void Reset()
    {
        _totalValue = Fix64.Zero;
    }

    public override bool OnCheck()
    {
        return _totalValue > _compareValue;
    }

    private void OnDamaged(LogicLiveObject attacker, Fix64 damage)
    {
        _totalValue += damage;
    }
}
