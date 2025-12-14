using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_SkillCurePre : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.SkillCurePre, OnSkillCurePre);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.SkillCurePre, OnSkillCurePre);
    }

    private Fix64 OnSkillCurePre(LogicLiveObject defender, Fix64 cure)
    {
        _context.attackTarget = defender;
        _context.cureValue = cure;
        Trigger();
        return _context.cureValue;
    }
}
