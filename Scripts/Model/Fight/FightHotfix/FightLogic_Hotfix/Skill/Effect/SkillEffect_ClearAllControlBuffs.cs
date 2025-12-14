using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.ClearAllControlBuffs)]
public class SkillEffect_ClearAllControlBuffs : SkillEffectBase
{
    protected override void OnInit()
    {
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.ClearAllControlBuffs();
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }

}
