using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.AddAroundBullet)]
public class SkillEffect_AddAroundBullet : SkillEffectBase
{
    private int _cfgId;
    private int _num;
    protected override void OnInit()
    {
        _cfgId = (int)_args[2];
        _num = (int)_args[3];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddAroundBullet(_cfgId, _num);
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
