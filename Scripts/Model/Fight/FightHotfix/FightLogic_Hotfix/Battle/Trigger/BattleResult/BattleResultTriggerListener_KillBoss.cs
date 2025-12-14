using ETModel;
using FightLogic_Hotfix.Scripts.Battle;

public class BattleResultTriggerListener_KillBoss : BattleResultTriggerListenerBase
{
    protected override void OnInit()
    {
        _battleLogic.EventComponent.Regist(ETModel.EventId.KillBoss, OnKillBoss);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.KillBoss, OnKillBoss);
    }

    private void OnKillBoss()
    {
        Trigger();
    }
}
