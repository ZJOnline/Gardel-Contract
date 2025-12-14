using ETModel;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BattleRuleActivityBoss : BattleRuleBase
{
    private Fix64 _totalBossDamage = Fix64.Zero;

    protected override void OnInit()
    {
        _battleLogic.EventComponent.Regist(ETModel.EventId.FightDmgBossPreProcess, OnDmgBoss);
    }

    protected override void OnDispose()
    {
        _battleLogic.EventComponent.UnRegist(ETModel.EventId.FightDmgBossPreProcess, OnDmgBoss);
    }

    private void OnDmgBoss(object data)
    {
        Fix64 dmg = -(Fix64)data;
        if (dmg > Fix64.Zero)
        {
            _totalBossDamage += dmg;
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.ActivityBossDmgUpdate, _totalBossDamage);
        }
    }

    public Fix64 TotalDamage => _totalBossDamage;
}
