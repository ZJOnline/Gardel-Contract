public class BuffTriggerCondition_CurSkillKindNot : BuffTriggerCondition_Base
{
    private int _targetType;
    private int _skillKind;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _skillKind = (int)_args[2];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        var target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return true;
        var excutingSkill = target.GetCurSkill();
        if (excutingSkill == null)
            return true;
        return (int)excutingSkill.SkillKind != _skillKind;
    }
}
