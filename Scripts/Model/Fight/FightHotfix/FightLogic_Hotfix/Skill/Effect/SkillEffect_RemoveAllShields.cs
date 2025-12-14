using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.RemoveAllShields)]
public class SkillEffect_RemoveAllShields : SkillEffectBase
{
    protected override void OnInit()
    {
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.RemoveAllShields();
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
