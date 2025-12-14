public class BuffTriggerCondition_UsingNonGeneralSkill : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _needUsingNonGeneralSkill;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _needUsingNonGeneralSkill = (int)_args[2] == 1;
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        var target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        var curSkill = target.GetCurSkill();
        var isUsingNonGeneralSkill = curSkill != null && curSkill.SkillKind != FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.GeneralAttack;
        return _needUsingNonGeneralSkill && isUsingNonGeneralSkill;
    }
}
