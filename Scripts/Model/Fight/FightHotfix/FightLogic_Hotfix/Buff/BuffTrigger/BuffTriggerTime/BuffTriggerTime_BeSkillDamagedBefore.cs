using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_BeSkillDamagedBefore : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, OnBeDamagedBefore);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, OnBeDamagedBefore);
    }

    private Fix64 OnBeDamagedBefore(LogicLiveObject attacker, Fix64 damage)
    {
        _context.attacker = attacker;
        _context.beDamagedValue = damage;
        Trigger();
        return _context.beDamagedValue;
    }
}
