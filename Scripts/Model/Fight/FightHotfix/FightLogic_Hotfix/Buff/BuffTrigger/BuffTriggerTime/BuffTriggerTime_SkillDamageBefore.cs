using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_SkillDamageBefore : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.SkillDamagePre, OnDamageBefore);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.SkillDamagePre, OnDamageBefore);
    }

    private Fix64 OnDamageBefore(LogicLiveObject defender, Fix64 damage)
    {
        _context.attackTarget = defender;
        _context.damageValue = damage;
        Trigger();
        return _context.damageValue;
    }
}
