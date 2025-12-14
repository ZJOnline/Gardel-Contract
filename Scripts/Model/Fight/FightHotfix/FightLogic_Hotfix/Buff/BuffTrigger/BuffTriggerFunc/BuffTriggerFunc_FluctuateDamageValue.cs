using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerFunc_FluctuateDamageValue : BuffTriggerFunc_Base
{
    private Fix64 _minScale;
    private Fix64 _maxScale;
    protected override void OnInit()
    {
        _minScale = (Fix64)_args[1];
        _maxScale = (Fix64)_args[2];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        _context.damageValue *= _buffBase.Owner.BattleLogic.Random.Range(_minScale, _maxScale);
    }
}
