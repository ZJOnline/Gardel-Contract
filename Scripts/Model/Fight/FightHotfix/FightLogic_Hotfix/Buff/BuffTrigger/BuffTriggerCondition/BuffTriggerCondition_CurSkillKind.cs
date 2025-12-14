using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;

public class BuffTriggerCondition_CurSkillKind : BuffTriggerCondition_Base
{
    private int _targetType;
    private SkillKindEnum _skillKind;

    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _skillKind = (SkillKindEnum)(int)_args[2];
    }
    protected override void OnDispose()
    {
    }
    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        LogicSkill logicSkill = _buffBase.Owner.GetCurSkill();
        return logicSkill != null && logicSkill.SkillKind == _skillKind;
    }
}
