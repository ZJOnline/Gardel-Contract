using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class BuffTriggerCondition_BuffRealStack : BuffTriggerCondition_Base
{
    private COMPARE_OP _op;
    private int _compareStack;
    protected override void OnInit()
    {
        _op = (COMPARE_OP)_args[1];
        _compareStack = (int)_args[2];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        return FightFormula.CompareByOp(_buffBase.RealStackCount, _compareStack, _op);
    }
}
