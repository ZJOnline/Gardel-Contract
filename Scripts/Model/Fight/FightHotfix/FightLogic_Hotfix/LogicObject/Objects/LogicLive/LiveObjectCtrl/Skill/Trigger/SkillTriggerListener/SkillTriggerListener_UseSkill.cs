using FightLogic_Hotfix.Scripts.LogicObject;

public class SkillTriggerListener_UseSkill : SkillTriggerListenerBase
{
    protected override void OnInit()
    {
        Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.UseSkillPost, OnUseSkill);
    }

    protected override void OnDispose()
    {
        Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.UseSkillPost, OnUseSkill);
    }



    public override LogicLiveObject GetSkillEffectTarget()
    {
        return _trigger.Attacker;
    }

    private void OnUseSkill()
    {
        OnTrigger(1);
    }
}
