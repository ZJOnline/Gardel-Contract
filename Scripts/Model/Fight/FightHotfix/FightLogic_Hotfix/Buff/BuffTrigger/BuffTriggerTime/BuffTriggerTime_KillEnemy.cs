using FightLogic_Hotfix.Scripts.LogicObject;
using static LogicEventCtrl;

public class BuffTriggerTime_KillEnemy : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventId.KillEnemy, OnKillEnemy);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.KillEnemy, OnKillEnemy);
    }

    private void OnKillEnemy(LogicLiveObject enemy)
    {
        Trigger();
    }
}
