using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieMaterial : LiveObjectBornOrDieBase
{
    private int _matType;
    public override void OnReset(Fix64 beginTime, Fix64 duration, params object[] arg)
    {
        base.OnReset(beginTime, duration, arg);
        _matType = (int)arg[0];
    }

    protected override void OnBegin()
    {
        base.OnBegin();
        if(_matType > 0)
        {
            _ctrl.LogicLiveObject.CastEvent(LogicObjectEvent.SetDeadMatType, _matType, Duration);
        }
    }

    protected override void OnDisposeByChild()
    {
        OnFinish();
        base.OnDisposeByChild();
    }

    protected override void OnFinish()
    {
        base.OnFinish();
        _matType = 0;
    }
}
