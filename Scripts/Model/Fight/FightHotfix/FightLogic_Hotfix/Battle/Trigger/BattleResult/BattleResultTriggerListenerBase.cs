using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;

public abstract class BattleResultTriggerListenerBase
{
    protected BattleLogic _battleLogic;
    private BattleResultEnum _result;

    protected abstract void OnInit();
    protected abstract void OnDispose();

    public void Init(BattleLogic battleLogic, BattleResultEnum result)
    {
        _battleLogic = battleLogic;
        _result = result;
        OnInit();
    }

    public virtual void Dispose()
    {
        OnDispose();
        _battleLogic = null;
    }

    protected void Trigger()
    {
        _battleLogic.OnFinish(_result, false);
    }
}
