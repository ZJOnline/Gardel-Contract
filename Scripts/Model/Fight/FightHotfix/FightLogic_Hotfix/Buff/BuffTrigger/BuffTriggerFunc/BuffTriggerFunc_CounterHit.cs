using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerFunc_CounterHit : BuffTriggerFunc_Base
{
    private int _skillId;
    private Fix64 _timeScale;
    protected override void OnInit()
    {
        _skillId = (int)_args[1];
        _timeScale = (Fix64)_args[2];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        _buffBase.Owner.SetCounterHit(_context.attacker, _skillId, _timeScale);
    }
}
