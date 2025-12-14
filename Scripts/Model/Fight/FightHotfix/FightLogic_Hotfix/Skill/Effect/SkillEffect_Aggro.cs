using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Aggro)]
public class SkillEffect_Aggro : SkillEffectBase
{
    protected override void OnInit()
    {
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddAggroTarget(attacker);
    }
    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveAggroTarget(attacker);
    }
}
