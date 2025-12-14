using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Nothing)]
public class SkillEffect_Nothing : SkillEffectBase
{
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
    }

    protected override void OnInit()
    {
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
