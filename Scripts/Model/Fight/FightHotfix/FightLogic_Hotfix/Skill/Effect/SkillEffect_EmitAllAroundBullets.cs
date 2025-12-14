using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.EmitAllAroundBullets)]
public class SkillEffect_EmitAllAroundBullets : SkillEffectBase
{
    protected override void OnInit()
    {
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        attacker.EmitAllAroundBullets(target);
    }
    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
