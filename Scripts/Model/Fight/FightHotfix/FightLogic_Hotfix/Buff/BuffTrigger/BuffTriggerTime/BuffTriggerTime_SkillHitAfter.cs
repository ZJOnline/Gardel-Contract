using FightLogic_Hotfix.Scripts.Compute;

public class BuffTriggerTime_SkillHitAfter : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<ComputeContext>(LogicEventCtrl.LogicEventId.SkillHitSettlePost, OnSkillHitAfter);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<ComputeContext>(LogicEventCtrl.LogicEventId.SkillHitSettlePost, OnSkillHitAfter);
    }

    private void OnSkillHitAfter(ComputeContext computeContext)
    {
        _context.computeContext = computeContext;
        Trigger();
    }
}
