using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieSkill : LiveObjectBornOrDieBase
{
    private int _skillId;
    public override void OnReset(Fix64 beginTime, Fix64 duration, params object[] arg)
    {
        base.OnReset(beginTime, duration, arg);
        _skillId = (int)arg[0];
    }

    protected override void OnBegin()
    {
        base.OnBegin();
        if(_skillId > 0)
        {
            _ctrl.LogicLiveObject.UseSkill(_skillId);
        }
    }

    protected override void OnDisposeByChild()
    {
        OnFinish();
        base.OnDisposeByChild();
    }

    protected override void OnFinish()
    {
        _skillId = 0;
        base.OnFinish();
    }
}
