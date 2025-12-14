using FightLogic_Hotfix.Scripts.Battle;

public abstract class ResultParamListenerBase
{
    protected BattleLogic _battleLogic;
    public void Init(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
        OnInit();
    }

    public void Dispose()
    {
        OnDispose();
        _battleLogic = null;
    }

    protected abstract void OnInit();
    protected abstract void OnDispose();
    public abstract long GetValue();
}
