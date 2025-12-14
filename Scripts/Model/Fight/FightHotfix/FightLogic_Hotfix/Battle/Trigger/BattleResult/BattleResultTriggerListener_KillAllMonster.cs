using ETModel;
using FightLogic_Hotfix.Scripts.Battle;

public class BattleResultTriggerListener_KillAllMonster : BattleResultTriggerListenerBase
{
    protected override void OnInit()
    {
        _battleLogic.EventComponent.Regist(ETModel.EventId.KillMonster, OnKillMonster);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.KillMonster, OnKillMonster);
    }

    private void OnKillMonster()
    {
        if (!_battleLogic.HasMonsterLeft)
        {
            Trigger();
        }
    }
}
