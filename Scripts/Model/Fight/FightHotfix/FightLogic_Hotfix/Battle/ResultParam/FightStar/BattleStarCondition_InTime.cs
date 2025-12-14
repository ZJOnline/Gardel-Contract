public class BattleStarCondition_InTime : BattleStarCondition_Base
{
    public override bool IsMatch()
    {
        return _battleLogic.BattleTime < _config.param;
    }
}
