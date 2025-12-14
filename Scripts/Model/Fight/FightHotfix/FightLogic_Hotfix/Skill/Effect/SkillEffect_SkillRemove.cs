using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;

[SkillEffect(SkillEffectType.SkillRemove)]
public class SkillEffect_SkillRemove : SkillEffectBase
{
    private int _skillId;
    private int _skillLevel;
    protected override void OnInit()
    {
        _skillId = (int)_args[2];
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        LogicSkill logicSkill = target.GetSkill(_skillId);
        if (logicSkill != null)
        {
            _skillLevel = logicSkill.SkillLv;
            target.RemoveSkill(_skillId);
        }
        else
        {
            _skillLevel = 0;
        }
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        if (_skillLevel > 0)
        {
            target.AddSkill(_skillId, _skillLevel);
        }
    }
}
