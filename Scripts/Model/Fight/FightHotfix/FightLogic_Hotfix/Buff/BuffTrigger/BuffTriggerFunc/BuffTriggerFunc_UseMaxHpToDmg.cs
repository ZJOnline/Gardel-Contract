using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerFunc_UseMaxHpToDmg : BuffTriggerFunc_Base
{
    private int _attackerType;
    private int _targetListType;
    private Fix64 _consumMaxHpRate;
    private Fix64 _damageRate;
    private Fix64 _cureRate;
    private Fix64 _delayTime;

    protected override void OnInit()
    {
        _attackerType = (int)_args[1];
        _targetListType = (int)_args[2];
        _consumMaxHpRate = (Fix64)_args[3];
        _damageRate = (Fix64)_args[4];
        _cureRate = (Fix64)_args[5];
        _delayTime = (Fix64)_args[6];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        var attacker = _buffTrigger.GetLiveObjectByType(_attackerType);
        if (attacker == null)
            return;
        var targetList = _buffTrigger.GetLiveObjectListByType(_targetListType);
        if (targetList != null)
        {
            Fix64 consumMaxHp = attacker.MaxHp * _consumMaxHpRate;
            attacker.Damaged(consumMaxHp, FIGHT_HUD_TYPE.NormalDmg, attacker);
            Fix64 damage = consumMaxHp * _damageRate;
            int count = targetList.Count;
            for (var i = 0; i < count; i++)
            {
                targetList[i].Damaged(damage, FIGHT_HUD_TYPE.NormalDmg, attacker);
            }
            Fix64 totalDamage = damage * count;
            Fix64 cure = totalDamage * _cureRate;
            var timer = attacker.BattleLogic.TimeComponent.CreateTimer();
            timer.DelayAction(_delayTime, () =>
            {
                attacker.Cured(cure, FIGHT_HUD_TYPE.Cure, attacker);
            });
        }
    }
}
