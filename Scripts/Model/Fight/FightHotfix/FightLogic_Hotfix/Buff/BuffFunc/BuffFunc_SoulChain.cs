using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using static LogicEventCtrl;
/// <summary>
/// 灵魂链接战场上属性最高的宠物，分摊受到的伤害
/// </summary>
public class BuffFunc_SoulChain : BuffFuncBase
{
    private Fix64 _range;
    private AttributeEnum _attrId;
    private Fix64 _affordDmgRate;

    private readonly Fix64 CheckInterval = (Fix64)0.5;
    private Fix64 _checkTick;
    private LogicLiveObject _target;
    protected override void OnInit()
    {
        _range = (Fix64)_args[2];
        _attrId = (AttributeEnum)_args[3];
        _affordDmgRate = (Fix64)_args[4];
        _checkTick = Fix64.Zero;
    }

    protected override void OnDispose()
    {
        BreakChain();
    }

    protected override void OnTrigger()
    {

    }

    public override void OnUpdate(Fix64 deltaTime)
    {
        base.OnUpdate(deltaTime);
        _checkTick -= deltaTime;
        if (_checkTick <= Fix64.Zero)
        {
            _checkTick = CheckInterval;
            Check();
        }
    }

    private void Check()
    {
        var list = _buff.Owner.BattleLogic.LogicObjectManager.GetLiveListInAll(Owner.Gid, Owner.Camp, TARGET_CAMP_TYPE.All, true);
        LogicLiveObject liveObject;
        Fix64 maxValue = -Fix64.One;
        LogicLiveObject selectTarget = null;
        for (var i = 0; i < list.Count; i++)
        {
            liveObject = list[i];
            if (IsValideTarget(liveObject))
            {
                Fix64 value = liveObject.GetAttribute(_attrId);
                if (value > maxValue)
                {
                    maxValue = value;
                    selectTarget = liveObject;
                }
            }
        }
        TryChain(selectTarget);
    }

    private bool IsValideTarget(LogicLiveObject target)
    {
        return target.Gid != Owner.Gid && target.Camp == Owner.Camp && LogicObjectUtil.IsTargetInRange(Owner, target, _range);
    }

    private void TryChain(LogicLiveObject target)
    {
        if (target == null)
        {
            BreakChain();
        }
        else
        {
            if (_target != null)
            {
                if (_target.Gid == target.Gid)
                {
                    return;
                }
                else
                {
                    BreakChain();
                }
            }
            AddChain(target);
        }
    }

    private void AddChain(LogicLiveObject target)
    {
        _target = target;
        _target.EventCtrl.Regist<LogicLiveObject>(LogicEventId.Killed, OnTargetKilled);
        _target.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, OnTargetBeDamagedBefore);
    }

    private void BreakChain()
    {
        if (_target != null)
        {
            _target.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.Killed, OnTargetKilled);
            _target.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, OnTargetBeDamagedBefore);
            _target = null;
        }
    }

    private void OnTargetKilled(LogicLiveObject target)
    {
        BreakChain();
    }

    private Fix64 OnTargetBeDamagedBefore(LogicLiveObject attacker, Fix64 damage)
    {
        var affordDmg = damage * _affordDmgRate / PropertyUtil.PERSCENT_RATE;
        Owner.Damaged(affordDmg, FIGHT_HUD_TYPE.NormalDmg, attacker);
        damage -= affordDmg;
        return damage;
    }

    public LogicLiveObject Target => _target;
}
