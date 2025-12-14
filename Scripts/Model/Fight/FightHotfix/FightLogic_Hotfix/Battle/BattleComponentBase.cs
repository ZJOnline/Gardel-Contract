using FightLogic_Hotfix.Scripts.Battle;

public class BattleComponentBase
{
    protected BattleLogic _battleLogic;
    protected bool _isDispose;
    public void Init(BattleLogic battleLogic)
    {
        _isDispose = false;
        _battleLogic = battleLogic;
        OnInit();
    }

    public void Dispose()
    {
        if(!_isDispose)
        {
            _isDispose = true;
            OnDispose();
            _battleLogic = null;
        }
    }

    protected virtual void OnInit() { }
    protected virtual void OnDispose() { }
    
}
