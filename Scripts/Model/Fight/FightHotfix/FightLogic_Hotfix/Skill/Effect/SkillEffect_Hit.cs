using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Hit)]
public class SkillEffect_Hit : SkillEffectBase
{
    private HitDisturbType _disturbType;
    protected override void OnInit()
    {
        _disturbType = _args.Count > 2 ? (HitDisturbType)(int)_args[2] : HitDisturbType.ForceDisturb;
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.BeHitted(_disturbType);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
