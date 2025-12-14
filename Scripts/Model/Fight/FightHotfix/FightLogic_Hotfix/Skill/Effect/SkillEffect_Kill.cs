using FightLogic_Hotfix.Scripts.LogicObject;

/// <summary>
/// 直接杀死
/// </summary>
[SkillEffect(SkillEffectType.Kill)]
public class SkillEffect_Kill : SkillEffectBase
{
    protected override void OnInit()
    {
    }


    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.Killed();
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
