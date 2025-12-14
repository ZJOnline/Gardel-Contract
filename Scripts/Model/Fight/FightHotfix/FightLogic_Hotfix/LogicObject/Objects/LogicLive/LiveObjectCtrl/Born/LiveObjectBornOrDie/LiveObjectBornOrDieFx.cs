using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieFx : LiveObjectBornOrDieBase
{
    private int _fxId;
    public override void OnReset(Fix64 beginTime, Fix64 duration, params object[] arg)
    {
        base.OnReset(beginTime, duration, arg);
        _fxId = (int)arg[0];
    }

    protected override void OnBegin()
    {
        base.OnBegin();
        _ctrl.LogicLiveObject.CastEvent(LogicObjectEvent.BodyEffect, _fxId);
    }

    protected override void OnDisposeByChild()
    {
        base.OnDisposeByChild();
    }

    protected override void OnFinish()
    {
        base.OnFinish();
    }
}
