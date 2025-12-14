using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerCondition_Odds : BuffTriggerCondition_Base
{
    private Fix64 _odds;
    protected override void OnInit()
    {
        _odds = (Fix64)_args[1];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        return _buffBase.Owner.BattleLogic.Random.IsInRate(_odds);
    }

}
