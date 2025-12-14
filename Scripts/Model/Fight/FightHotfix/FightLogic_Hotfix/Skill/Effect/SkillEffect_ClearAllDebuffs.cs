using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.ClearAllDebuffs)]
public class SkillEffect_ClearAllDebuffs : SkillEffectBase
{
    protected override void OnInit()
    {

    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.ClearAllDebuffs();
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {

    }

    protected override void OnDispose()
    {

    }
}
