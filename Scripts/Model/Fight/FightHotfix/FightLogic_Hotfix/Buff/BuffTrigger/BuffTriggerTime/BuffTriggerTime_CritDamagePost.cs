using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerTime_CritDamagePost : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.CritDamagePost, OnCritDamagePost);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.CritDamagePost, OnCritDamagePost);
    }

    private void OnCritDamagePost()
    {
        Trigger();
    }
}
