using ETModel;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class ResultParamListener_BossDamage : ResultParamListenerBase
{
    private Fix64 _totalBossDamage;
    protected override void OnInit()
    {
        _totalBossDamage = Fix64.Zero;
        _battleLogic.EventComponent.Regist(ETModel.EventId.FightDmgBossPreProcess, OnDmgBoss);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.FightDmgBossPreProcess, OnDmgBoss);
    }

    public override long GetValue()
    {
        return (long)_totalBossDamage;
    }

    private void OnDmgBoss(object data)
    {
        Fix64 dmg = -(Fix64)data;
        if (dmg > Fix64.Zero)
        {
            _totalBossDamage += dmg;
        }
    }
}
