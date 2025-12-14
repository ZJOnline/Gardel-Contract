public class BuffTriggerTime_UseSkill : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.UseSkillPost, OnUseSkill);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.UseSkillPost, OnUseSkill);
    }

    private void OnUseSkill()
    {
        Trigger();
    }
}
