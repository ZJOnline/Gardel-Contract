using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerFunc_ChangeDamagedValue : BuffTriggerFunc_Base
{
    private Fix64 _changeRate;
    protected override void OnInit()
    {
        _changeRate = (Fix64)_args[1];
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        _context.beDamagedValue *= (Fix64.Hundred + _changeRate * _buffBase.RealStackCount) / Fix64.Hundred;
    }
}
