using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Halo)]
public class SkillEffect_Halo : SkillEffectBase
{
    private int _haloConfigId;
    protected override void OnInit()
    {
        _haloConfigId = (int)_args[2];
    }
    protected override void OnDispose()
    {

    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddHalo(_haloConfigId);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveHalo(_haloConfigId);
    }
}
