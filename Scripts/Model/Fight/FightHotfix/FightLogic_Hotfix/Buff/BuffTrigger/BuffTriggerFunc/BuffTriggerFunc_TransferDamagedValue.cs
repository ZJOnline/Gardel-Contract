using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerFunc_TransferDamagedValue : BuffTriggerFunc_Base
{
    private int _transferTargetType;
    private Fix64 _transferRate;

    protected override void OnInit()
    {
        _transferTargetType = (int)_args[1];
        _transferRate = (Fix64)_args[2];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        Fix64 transferDamagedValue = _context.beDamagedValue * _transferRate;
        _context.beDamagedValue -= transferDamagedValue;

        var transferTarget = _buffTrigger.GetLiveObjectByType(_transferTargetType);
        if (transferTarget == null)
            return;
        transferTarget.Damaged(transferDamagedValue, FIGHT_HUD_TYPE.NormalDmg, _buffBase.Owner, false, true);
    }
}
