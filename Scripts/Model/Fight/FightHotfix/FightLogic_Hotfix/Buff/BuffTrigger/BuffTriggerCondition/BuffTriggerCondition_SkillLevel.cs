using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class BuffTriggerCondition_SkillLevel : BuffTriggerCondition_Base
{
    private int _targetType;
    private COMPARE_OP _compareOp;
    private int _skillId;
    private int _skillLevel;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _compareOp = (COMPARE_OP)_args[2];
        _skillId = (int)_args[3];
        _skillLevel = (int)_args[4];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        var logicSkill = target.GetSkill(_skillId);
        int skillCurLvl = logicSkill == null ? 0 : logicSkill.SkillLv;
        return FightFormula.CompareByOp(skillCurLvl, _skillLevel, _compareOp);
    }
}