using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerTime_Killed : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnKilled);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnKilled);
    }

    private void OnKilled(LogicLiveObject buffOwner)
    {
        Trigger();
    }
}
