using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class BuffTriggerCondition_Level : BuffTriggerCondition_Base
{
    private int _targetType;
    private COMPARE_OP _compareOp;
    private int _level;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _compareOp = (COMPARE_OP)_args[2];
        _level = (int)_args[3];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        int curLevel = target.Level;
        return FightFormula.CompareByOp(curLevel, _level, _compareOp);
    }
}