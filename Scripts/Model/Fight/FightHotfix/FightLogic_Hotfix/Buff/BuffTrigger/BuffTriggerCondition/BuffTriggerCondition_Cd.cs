using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerCondition_Cd : BuffTriggerCondition_Base
{
    private Fix64 _cd;

    protected override void OnInit()
    {
        _cd = (Fix64)_args[1];
    }

    protected override void OnDispose()
    {

    }

    public override bool OnCheck()
    {
        return _buffBase.Owner.BattleLogic.BattleTime - _buffTrigger.LastDoFuncTime >= _cd;
    }
}
