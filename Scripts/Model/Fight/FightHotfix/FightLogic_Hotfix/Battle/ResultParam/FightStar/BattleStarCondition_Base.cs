using Excel;
using FightLogic_Hotfix.Scripts.Battle;

public abstract class BattleStarCondition_Base
{
    public int ConfigId => _config.id;
    protected BattleLogic _battleLogic;
    protected FightMakeStarType _config;

    public abstract bool IsMatch();

    public virtual void Init(BattleLogic battleLogic, FightMakeStarType config)
    {
        _battleLogic = battleLogic;
        _config = config;
    }

    public virtual void Dispose()
    {
        _battleLogic = null;
        _config = null;
    }
}
