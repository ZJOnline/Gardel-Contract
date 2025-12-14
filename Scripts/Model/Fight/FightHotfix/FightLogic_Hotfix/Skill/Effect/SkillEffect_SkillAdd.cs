using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.SkillAdd)]
public class SkillEffect_SkillAdd : SkillEffectBase
{
    private int _skillId;
    private int _skillLevel;
    protected override void OnInit()
    {
        _skillId = (int)_args[2];
        _skillLevel = (int)_args[3];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.AddSkill(_skillId, _skillLevel);
    }

    
    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveSkill(_skillId);
    }
}
