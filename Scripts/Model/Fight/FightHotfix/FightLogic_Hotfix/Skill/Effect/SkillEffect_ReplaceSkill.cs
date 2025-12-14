using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.ReplaceSkill)]
public class SkillEffect_ReplaceSkill : SkillEffectBase
{
    private int _skillId;
    private int _newSkillId;
    private Fix64 _replaceRate;
    protected override void OnInit()
    {
        _skillId = (int)_args[2];
        _newSkillId = (int)_args[3];
        _replaceRate = (Fix64)(int)_args[4];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddReplaceSkill(_skillId, _newSkillId, _replaceRate);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveReplaceSkill(_skillId);
    }
}
