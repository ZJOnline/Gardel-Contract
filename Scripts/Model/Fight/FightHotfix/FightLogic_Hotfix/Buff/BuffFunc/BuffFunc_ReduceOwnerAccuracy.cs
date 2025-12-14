using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffFunc_ReduceOwnerAccuracy : BuffFuncBase
{
    private Fix64 _reduceValue;
    private LogicLiveObject _attacker;
    protected override void OnInit()
    {
        _reduceValue = (Fix64)_args[1];
        _attacker = _buff.Attacker;
        _attacker.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.CheckAccuracyPre_Defender, OnCheckAccuracyPre);
    }

    protected override void OnDispose()
    {
        _attacker.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.CheckAccuracyPre_Defender, OnCheckAccuracyPre);
        _attacker = null;
    }

    protected override void OnTrigger()
    {
    }

    private Fix64 OnCheckAccuracyPre(LogicLiveObject hitAttacker, Fix64 hitRate)
    {
        if (hitAttacker.Gid == Owner.Gid)
        {
            hitRate -= _reduceValue;
        }
        return hitRate;
    }
}
