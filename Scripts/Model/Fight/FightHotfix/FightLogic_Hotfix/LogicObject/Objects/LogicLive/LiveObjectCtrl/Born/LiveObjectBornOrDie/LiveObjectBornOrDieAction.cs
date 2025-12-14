using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieAction : LiveObjectBornOrDieBase
{
    private string _animationName;
    public override void OnReset(Fix64 beginTime, Fix64 duration, params object[] arg)
    {
        _animationName = arg[0].ToString();
        base.OnReset(beginTime, duration, arg);
    }

    protected override void OnBegin()
    {
        if(!string.IsNullOrEmpty(_animationName))
        {
            _ctrl.LogicLiveObject.CastEvent(LogicObjectEvent.Animation, _animationName);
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
        _animationName = null;
    }
}
