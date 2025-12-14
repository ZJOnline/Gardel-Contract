public class BattleStarConditoin_Win : BattleStarCondition_Base
{
    public override bool IsMatch()
    {
        return _battleLogic.WinCamp == (int)_battleLogic.SelfCamp;
    }
}
