using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Trigger)]
public class SkillEffect_Trigger : SkillEffectBase
{
    private int _triggerConfigId;
    protected override void OnInit()
    {
        _triggerConfigId = (int)_args[2];
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddSkillTrigger(_triggerConfigId, attacker);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveSkillTrigger(_triggerConfigId);
    }
}
