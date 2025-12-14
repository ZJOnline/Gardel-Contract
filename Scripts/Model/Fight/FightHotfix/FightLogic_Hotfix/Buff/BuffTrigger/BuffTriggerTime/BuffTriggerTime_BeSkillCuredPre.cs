using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_BeSkillCuredPre : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillCuredPre, OnBeCuredPre);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillCuredPre, OnBeCuredPre);
    }

    private Fix64 OnBeCuredPre(LogicLiveObject attacker, Fix64 cure)
    {
        _context.attacker = attacker;
        _context.beCuredValue = cure;
        Trigger();
        return _context.beCuredValue;
    }
}
