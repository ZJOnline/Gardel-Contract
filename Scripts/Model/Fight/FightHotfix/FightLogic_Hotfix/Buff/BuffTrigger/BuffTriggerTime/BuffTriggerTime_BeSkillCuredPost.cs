using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_BeSkillCuredPost : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillCuredPost, OnBeCuredPost);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillCuredPost, OnBeCuredPost);
    }

    private Fix64 OnBeCuredPost(LogicLiveObject attacker, Fix64 cure)
    {
        _context.attacker = attacker;
        _context.beCuredValue = cure;
        Trigger();
        return _context.beCuredValue;
    }
}
