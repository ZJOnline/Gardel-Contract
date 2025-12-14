using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;

public class BuffTriggerCondition_CurSkillId : BuffTriggerCondition_Base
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
        LogicSkill logicSkill = _buffBase.Owner.GetCurSkill();
        return logicSkill != null && logicSkill.SkillId == _skillId;
    }
}
