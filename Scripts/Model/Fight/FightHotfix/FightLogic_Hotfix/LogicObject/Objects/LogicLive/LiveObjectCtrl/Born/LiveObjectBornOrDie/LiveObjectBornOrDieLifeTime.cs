using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieLifeTime : LiveObjectBornOrDieBase
{
    protected override void OnFinish()
    {
        base.OnFinish();
        _ctrl.LogicLiveObject.Killed();
    }

    protected override bool IsInfinite(Fix64 duration)
    {
        return duration <= Fix64.Zero;
    }
}
