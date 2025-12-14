public class BuffTriggerCondition_SkillHitAfterSkillId : BuffTriggerCondition_Base
{
    private int _skillId;
    protected override void OnInit()
    {
        _skillId = (int)_args[1];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        return _context.computeContext.logicSkill.SkillId == _skillId;
    }
}
