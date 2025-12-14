using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.SkillUse)]
public class SkillEffect_SkillUse : SkillEffectBase
{
    private int _skillId;
    private int _skillTargetType;
    protected override void OnInit()
    {
        _skillId = (int)_args[2];
        _skillTargetType = _args.Count > 3 ? (int)_args[3] : SkillEffectTargetType.None;
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        LogicLiveObject skillTarget = GetTarget(_skillTargetType, attacker, defender);
        target.UseSkill(_skillId, skillTarget, true);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
