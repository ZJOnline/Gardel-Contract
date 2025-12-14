using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_SufferFatal : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.SufferFatal, OnSufferFatal);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.SufferFatal, OnSufferFatal);
    }

    private Fix64 OnSufferFatal(LogicLiveObject attacker, Fix64 damage)
    {
        _context.beDamagedValue = damage;
        Trigger();
        return _context.beDamagedValue;
    }
}
