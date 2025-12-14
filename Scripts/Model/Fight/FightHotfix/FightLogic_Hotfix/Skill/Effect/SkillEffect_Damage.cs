using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public struct DamageData
{
    /// <summary>
    /// 伤害值
    /// </summary>
    public Fix64 damage;
    /// <summary>
    /// 吸血量
    /// </summary>
    public Fix64 suck;
    /// <summary>
    /// 是否暴击
    /// </summary>
    public CriticalEnum criticalEnum;
    /// <summary>
    /// 是否减少最大血量
    /// </summary>
    public bool isDmgMaxHp;
}

public enum CriticalEnum
{
    //无暴击
    NoCritical = 0,
    //普通暴击
    Critical = 1,
    //战斗天平暴击
    BalanceCritical = 2,
}

[SkillEffect(SkillEffectType.Damage)]
public class SkillEffect_Damage : SkillEffectBase
{
    protected bool _mustCritical;
    protected int _formulaType;
    protected List<float> _formulaParams;

    private static readonly Fix64 DmgRangeMin = (Fix64)0.9;
    private static readonly Fix64 DmgRangeMax = (Fix64)1.1;
    protected override void OnInit()
    {
        _mustCritical = _args[2] == 1;
        _formulaType = (int)_args[3];
        _formulaParams = _args.GetRange(4, _args.Count - 4);
    }

    protected override void OnDispose()
    {
        _formulaParams.Clear();
        _formulaParams = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        DoDamage(target, attacker, defender, count, true, param);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        DoDamage(target, attacker, defender, count, false, null);
    }

    protected virtual DamageData DoDamage(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, bool isDo, SkillEffectParam param)
    {
        DamageData data = this.GetDamageData(attacker, defender, target, count, param);
        if (isDo)
        {
            target.Damaged(data.damage, BattleDataConverter.CriticalDmgToFightHudType(data.criticalEnum), attacker);
        }
        else
        {
            target.Cured(data.damage, FIGHT_HUD_TYPE.Cure, attacker);
        }
        return data;
    }

    public virtual DamageData GetDamageData(LogicLiveObject attacker, LogicLiveObject defender, LogicLiveObject target, int count, SkillEffectParam param)
    {
        DamageData data = new DamageData();
        if (target.IsDamageFree)
            return data;
        if (target.LogicObjectType == LogicObjectType.Basement)
        {
            data.damage = FightFormula.GetDmgToBasement(attacker);
        }
        else
        {
            Fix64 damage = FightFormula.CaculateBaseDmg(attacker, defender, _formulaType, _formulaParams);

            //暴击
            data.criticalEnum = GetCriticalEnum(attacker, defender);
            if (data.criticalEnum != CriticalEnum.NoCritical)
            {
                var criticalPower = attacker.GetAttribute(AttributeEnum.CriticalPower);
                var antiCriticalPower = target.GetAttribute(AttributeEnum.AntiCriticalPower);
                var balanceCriticalPower = attacker.GetAttribute(AttributeEnum.BalanceCriticalPower);
                var criticalPowerRate = FightFormula.GetCriticalPowerRate(criticalPower, antiCriticalPower) * (balanceCriticalPower / PropertyUtil.PERSCENT_RATE + 1);
                damage = FightFormula.CaculateCriticalAdd(damage, criticalPowerRate);
            }

            damage = ProcessDamageReduce(damage, target);
            damage = ProcessDamageAdd(damage, attacker);
            //伤害范围随机
            damage *= attacker.BattleLogic.Random.Range(DmgRangeMin, DmgRangeMax);
            damage *= count;

            data.damage = damage;
            if (param != null && param.dmgAddRate != Fix64.Zero)
            {
                data.damage = (Fix64.Hundred + param.dmgAddRate) / PropertyUtil.PERSCENT_RATE;
            }
        }

        return data;
    }

    private CriticalEnum GetCriticalEnum(LogicLiveObject attacker, LogicLiveObject defender)
    {
        if (_mustCritical)
            return CriticalEnum.Critical;
        Fix64 critical = attacker.GetAttribute(AttributeEnum.Critical);
        Fix64 antiCritical = defender.GetAttribute(AttributeEnum.AntiCritical);
        bool isCritical = FightFormula.IsCritical(critical, antiCritical, attacker.BattleLogic.Random);
        if (isCritical)
            return CriticalEnum.Critical;
        critical = attacker.GetAttribute(AttributeEnum.BalanceCritical);
        isCritical = attacker.BattleLogic.Random.IsInRate(critical);
        if (isCritical)
        {
            return CriticalEnum.BalanceCritical;
        }
        return CriticalEnum.NoCritical;
    }

    //受击者减免伤害/增加伤害
    private Fix64 ProcessDamageReduce(Fix64 damage, LogicLiveObject target)
    {
        Fix64 defenderRedDmg = target.GetAttribute(AttributeEnum.DefReduceDmg);
        return damage * (PropertyUtil.PERSCENT_RATE - defenderRedDmg) / PropertyUtil.PERSCENT_RATE;
    }

    //攻击者增伤/减伤
    private Fix64 ProcessDamageAdd(Fix64 damage, LogicLiveObject attacker)
    {
        Fix64 atkAddDmg = attacker.GetAttribute(AttributeEnum.AtkAddDmg);
        return damage * (PropertyUtil.PERSCENT_RATE + atkAddDmg) / PropertyUtil.PERSCENT_RATE;
    }
}
