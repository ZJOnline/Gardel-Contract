using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using static LogicEventCtrl;

public class BuffFunc_ShareHp : BuffFuncBase
{
    private enum ShareHpInitEnum
    {
        None,               //不变
        SamePersent,        //相同血量百分比
        SameValue,          //相同血量值
        MinValue,           //都变为最低血量
        MaxValue,           //都变为最高血量
        MinPersent,         //都变为最低血量百分比
        MaxPersent,         //都变为最高血量百分比
    }

    private enum ShareHpChangeEnum
    {
        None,       //不共享
        Same,       //相同
        Average,    //平分
        ByHealth,   //按总血量比例分配
    }

    private ShareHpInitEnum _initEnum;
    private ShareHpChangeEnum _minusEnum;
    private ShareHpChangeEnum _plusEnum;

    private LogicLiveObject _attacker;

    protected override void OnInit()
    {
        _initEnum = (ShareHpInitEnum)_args[1];
        _minusEnum = (ShareHpChangeEnum)_args[2];
        _plusEnum = (ShareHpChangeEnum)_args[3];
        _attacker = _buff.Attacker;

        _attacker.EventCtrl.Regist<LogicLiveObject>(LogicEventId.Killed, OnKilled);
        _buff.Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventId.Killed, OnKilled);
        _attacker.EventCtrl.RegistReturnEvent(ReturnEventId.BeDamagedPre_AfterProcess, AttackerDamaged);
        _buff.Owner.EventCtrl.RegistReturnEvent(ReturnEventId.BeDamagedPre_AfterProcess, OwnerDamaged);
        _attacker.EventCtrl.RegistReturnEvent(ReturnEventId.BeCuredPre_AfterProcess, AttackerCured);
        _buff.Owner.EventCtrl.RegistReturnEvent(ReturnEventId.BeCuredPre_AfterProcess, OwnerCured);
        ShareHpInit();
    }

    protected override void OnDispose()
    {
        _attacker.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.Killed, OnKilled);
        _buff.Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.Killed, OnKilled);
        _attacker.EventCtrl.UnRegistReturnEvent(ReturnEventId.BeDamagedPre_AfterProcess, AttackerDamaged);
        _buff.Owner.EventCtrl.UnRegistReturnEvent(ReturnEventId.BeDamagedPre_AfterProcess, OwnerDamaged);
        _attacker.EventCtrl.UnRegistReturnEvent(ReturnEventId.BeCuredPre_AfterProcess, AttackerCured);
        _buff.Owner.EventCtrl.UnRegistReturnEvent(ReturnEventId.BeCuredPre_AfterProcess, OwnerCured);
        _attacker = null;
    }

    protected override void OnTrigger()
    {
    }

    private void OnKilled(LogicLiveObject attacker)
    {
        if (_buff != null)
        {
            _buff.Finish = true;
        }
    }

    private Fix64 AttackerDamaged(LogicLiveObject dmgAtker, Fix64 dmgValue)
    {
        return ShareHpChange(dmgAtker, _attacker, dmgValue, true);
    }

    private Fix64 OwnerDamaged(LogicLiveObject dmgAtker, Fix64 dmgValue)
    {
        return ShareHpChange(dmgAtker, _buff.Owner, dmgValue, true);
    }

    private Fix64 AttackerCured(LogicLiveObject cureAtker, Fix64 cureValue)
    {
        return ShareHpChange(cureAtker, _attacker, cureValue, false);
    }

    private Fix64 OwnerCured(LogicLiveObject cureAtker, Fix64 cureValue)
    {
        return ShareHpChange(cureAtker, _buff.Owner, cureValue, false);
    }

    private void ShareHpInit()
    {
        Fix64 attackerCurHp = _attacker.CurHp;
        Fix64 attackerMaxHp = _attacker.AvaiableMaxHp;
        Fix64 ownerCurHp = _buff.Owner.CurHp;
        Fix64 ownerMaxHp = _buff.Owner.AvaiableMaxHp;
        Fix64 totalCurHp = attackerCurHp + ownerCurHp;
        Fix64 totalMaxHp = attackerMaxHp + ownerMaxHp;
        Fix64 newAttackerCurHp = attackerCurHp;
        Fix64 newOwnerCurHp = ownerCurHp;
        switch (_initEnum)
        {
            case ShareHpInitEnum.SamePersent:
                newAttackerCurHp = attackerMaxHp / totalMaxHp * totalCurHp;
                newOwnerCurHp = ownerMaxHp / totalMaxHp * totalCurHp;
                break;
            case ShareHpInitEnum.SameValue:
                var averageValue = (attackerCurHp + ownerCurHp) / 2;
                Fix64 flowOverValue;
                if (attackerMaxHp < averageValue)
                {
                    flowOverValue = averageValue - attackerMaxHp;
                    newAttackerCurHp = attackerMaxHp;
                    newOwnerCurHp = averageValue + flowOverValue;
                }
                else if (ownerMaxHp < averageValue)
                {
                    flowOverValue = averageValue - ownerMaxHp;
                    newAttackerCurHp = averageValue + flowOverValue;
                    newOwnerCurHp = ownerMaxHp;
                }
                else
                {
                    newAttackerCurHp = averageValue;
                    newOwnerCurHp = averageValue;
                }
                break;
            case ShareHpInitEnum.MinValue:
                var minCurHp = Fix64.Min(attackerCurHp, ownerCurHp);
                newAttackerCurHp = newOwnerCurHp = minCurHp;
                break;
            case ShareHpInitEnum.MaxValue:
                var maxCurHp = Fix64.Max(attackerCurHp, ownerCurHp);
                newAttackerCurHp = Fix64.Min(maxCurHp, attackerMaxHp);
                newOwnerCurHp = Fix64.Min(maxCurHp, ownerMaxHp);
                break;
            case ShareHpInitEnum.MinPersent:
                var attackerPersent1 = attackerCurHp / attackerMaxHp;
                var ownerPersent1 = ownerCurHp / attackerMaxHp;
                var minPersent = Fix64.Min(attackerPersent1, ownerPersent1);
                newAttackerCurHp = minPersent * attackerMaxHp;
                newOwnerCurHp = minPersent * ownerMaxHp;
                break;
            case ShareHpInitEnum.MaxPersent:
                var attackerPersent2 = attackerCurHp / attackerMaxHp;
                var ownerPersent2 = ownerCurHp / attackerMaxHp;
                var maxPersent = Fix64.Min(attackerPersent2, ownerPersent2);
                newAttackerCurHp = maxPersent * attackerMaxHp;
                newOwnerCurHp = maxPersent * ownerMaxHp;
                break;
        }
        _attacker.SetCurHp(newAttackerCurHp);
        _buff.Owner.SetCurHp(newOwnerCurHp);
    }


    private Fix64 ShareHpChange(LogicLiveObject attacker, LogicLiveObject target, Fix64 changeValue, bool isDmg)
    {
        if (target == null || _buff == null || _buff.Owner == null)
            return changeValue;
        Fix64 newChangeValue = changeValue;
        LogicLiveObject theOther = target.Gid == _buff.Owner.Gid ? _attacker : _buff.Owner;
        ShareHpChangeEnum _enum = isDmg ? _minusEnum : _plusEnum;
        switch (_enum)
        {
            case ShareHpChangeEnum.Same:
                ChangeHp(attacker, theOther, changeValue, isDmg);
                break;
            case ShareHpChangeEnum.Average:
                var average = changeValue / 2;
                newChangeValue = average;
                ChangeHp(attacker, theOther, average, isDmg);
                break;
            case ShareHpChangeEnum.ByHealth:
                var targetMaxHp = target.AvaiableMaxHp;
                var theOtherMaxHp = theOther.AvaiableMaxHp;
                var totalMaxHp = targetMaxHp + theOtherMaxHp;
                newChangeValue = targetMaxHp / totalMaxHp * changeValue;
                ChangeHp(attacker, theOther, theOtherMaxHp / totalMaxHp * changeValue, isDmg);
                break;
        }
        return newChangeValue;
    }

    private void ChangeHp(LogicLiveObject attacker, LogicLiveObject target, Fix64 changeValue, bool isDmg)
    {
        if (target == null)
            return;
        if (isDmg)
        {
            target.DamagedDirectly(changeValue, FIGHT_HUD_TYPE.NormalDmg, attacker, true);
        }
        else
        {
            target.CuredDirectly(changeValue, FIGHT_HUD_TYPE.Cure, attacker, true);
        }
    }
}
