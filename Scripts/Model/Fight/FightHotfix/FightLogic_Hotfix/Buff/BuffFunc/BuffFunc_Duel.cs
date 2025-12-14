using FightLogic_Hotfix.Scripts.LogicObject;
using static LogicEventCtrl;
/// <summary>
/// 决斗
/// </summary>
public class BuffFunc_Duel : BuffFuncBase
{
    protected override void OnInit()
    {
        Owner.DuelTarget = BuffAttacker;
        Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventId.Killed, DuelTargetKilled);
        if (BuffAttacker.DuelTarget == null)
        {
            BuffProcessor.AttachBuff(BuffAttacker, _buff.BuffConfigId, Owner);
        }
    }

    protected override void OnDispose()
    {
        Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.Killed, DuelTargetKilled);
        Owner.DuelTarget = null;
    }

    protected override void OnTrigger()
    {

    }

    private void DuelTargetKilled(LogicLiveObject liveObject)
    {
        _buff.Finish = true;
    }
}
