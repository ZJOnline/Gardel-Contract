using ETModel;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffFunc_AddBuffByBossDmg : BuffFuncBase
{
    private int _buffId;
    private int _unitDmg;

    private long _curBuffStack;
    protected override void OnInit()
    {
        _buffId = (int)_args[1];
        _unitDmg = (int)_args[2];
        _buff.Owner.BattleLogic.EventComponent.Regist(ETModel.EventId.ActivityBossDmgUpdate, UpdateBossDamage);
    }

    protected override void OnDispose()
    {
        _buff.Owner.BattleLogic.EventComponent.UnRegist(ETModel.EventId.ActivityBossDmgUpdate, UpdateBossDamage);
        _curBuffStack = 0;
    }

    protected override void OnTrigger()
    {
    }

    private void UpdateBossDamage(object data)
    {
        Fix64 damage = (Fix64)data;
        long stack = (long)damage / _unitDmg;
        long addStack = stack - _curBuffStack;
        _curBuffStack = stack;
        if (addStack > 0)
        {
            BuffProcessor.AttachBuff(Owner, _buffId, Owner, (int)addStack);
        }
    }
}
