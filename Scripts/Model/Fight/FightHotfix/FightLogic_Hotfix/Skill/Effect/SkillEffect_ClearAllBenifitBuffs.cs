using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.ClearAllBenifitBuffs)]
public class SkillEffect_ClearAllBenifitBuffs : SkillEffectBase
{
    protected override void OnInit()
    {
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.ClearAllBenifitBuffs();
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
