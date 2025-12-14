using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using FightLogic_Model.Scripts.Core.Math.Random;
using System;
using System.Collections.Generic;
/// <summary>
/// 很明显，这是一个战斗公式类
/// </summary>
public static class FightFormula
{
    public static bool CompareByOp(Fix64 value1, Fix64 value2, COMPARE_OP op)
    {
        switch (op)
        {
            case COMPARE_OP.Greater:
                return value1 > value2;
            case COMPARE_OP.GreaterOrEqual:
                return value1 >= value2;
            case COMPARE_OP.Less:
                return value1 < value2;
            case COMPARE_OP.LessOrEqual:
                return value1 <= value2;
            case COMPARE_OP.Equal:
                return value1 == value2;
            case COMPARE_OP.NotEqual:
                return value1 != value2;
        }
        return true;
    }

    public static bool CompareByOp(int value1, int value2, COMPARE_OP op)
    {
        switch (op)
        {
            case COMPARE_OP.Greater:
                return value1 > value2;
            case COMPARE_OP.GreaterOrEqual:
                return value1 >= value2;
            case COMPARE_OP.Less:
                return value1 < value2;
            case COMPARE_OP.LessOrEqual:
                return value1 <= value2;
            case COMPARE_OP.Equal:
                return value1 == value2;
            case COMPARE_OP.NotEqual:
                return value1 != value2;
        }
        return true;
    }

    public static bool CompareByOp(Fix64 value1, Fix64 value2, COMPARE_OP op, DATA_TYPE dataType, Fix64 offset)
    {
        if (dataType == DATA_TYPE.Value)
        {
            switch (op)
            {
                case COMPARE_OP.Greater:
                    return value1 > value2 + offset;
                case COMPARE_OP.GreaterOrEqual:
                    return value1 >= value2 + offset;
                case COMPARE_OP.Less:
                    return value1 < value2 - offset;
                case COMPARE_OP.LessOrEqual:
                    return value1 <= value2 - offset;
                case COMPARE_OP.Equal:
                    return value1 == value2 + offset;
                case COMPARE_OP.NotEqual:
                    return value1 != value2 + offset;
            }
        }
        else if (dataType == DATA_TYPE.Persent)
        {
            value2 = value2 * offset / PropertyUtil.PERSCENT_RATE;
            switch (op)
            {
                case COMPARE_OP.Greater:
                    return value1 > value2;
                case COMPARE_OP.GreaterOrEqual:
                    return value1 >= value2;
                case COMPARE_OP.Less:
                    return value1 < value2;
                case COMPARE_OP.LessOrEqual:
                    return value1 <= value2;
                case COMPARE_OP.Equal:
                    return value1 == value2;
                case COMPARE_OP.NotEqual:
                    return value1 != value2;
            }
        }
        return true;
    }


    /// <summary>
    /// 技能debuff命中几率公式（0-100）,-1时必中
    /// </summary>
    /// <param name="skillHitRate"></param>
    /// <param name="atkHitRate"></param>
    /// <param name="defMissRate"></param>
    /// <returns></returns>
    public static Fix64 GetSkillDebuffHitRate(Fix64 skillHitRate, Fix64 atkHitRate, Fix64 defMissRate)
    {
        if (skillHitRate < Fix64.Zero)
        {
            return Fix64.Hundred;
        }
        else
        {
            return skillHitRate + atkHitRate - defMissRate;
        }
    }

    /// <summary>
    /// 技能debuff是否能命中
    /// </summary>
    /// <param name="skillHitRate"></param>
    /// <param name="atkHitRate"></param>
    /// <param name="defMissRate"></param>
    /// <returns></returns>
    //public static bool IsSkillDebuffHit(Fix64 skillHitRate, Fix64 atkHitRate, Fix64 defMissRate)
    //{
    //    Fix64 hitRate = GetSkillDebuffHitRate(skillHitRate, atkHitRate, defMissRate);
    //    return FixRandomUtil.IsInRate(hitRate);
    //}

    public static Fix64 CaculateBaseDmg(LogicLiveObject attacker, LogicLiveObject defender, int formulaType, List<float> formulaParams)
    {
        switch (formulaType)
        {
            case 1:
                return CaculateBaseDmg1(attacker, defender, formulaParams);
            case 2:
                return CaculateBaseDmgOrCure1(attacker, defender, formulaParams);
            case 3:
                return CaculateBaseDmgOrCure2(attacker, defender, formulaParams);
            case 4:
                return CaculateBaseDmg2(attacker, defender, formulaParams);
            case 5:
                return CaculateBaseDmg3(attacker, defender, formulaParams);
            default:
                Log.Error($"配置了不支持的伤害公式类型：{formulaType}");
                break;
        }
        return Fix64.Zero;
    }

    /// <summary>
    /// 根据释放者攻击力和目标防御力扣血
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="formulaParams"></param>
    /// <returns></returns>
    private static Fix64 CaculateBaseDmg1(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        return CaculateBaseDmg(attacker, defender, formulaParams);
    }

    /// <summary>
    /// 根据目标攻击力和释放者防御力扣血
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="formulaParams"></param>
    /// <returns></returns>
    private static Fix64 CaculateBaseDmg2(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        return CaculateBaseDmg(defender, attacker, formulaParams);
    }

    /// <summary>
    /// 按受击者携带某buff层数扣血
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="formulaParams"></param>
    /// <returns></returns>
    private static Fix64 CaculateBaseDmg3(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        Fix64 dmg = CaculateBaseDmg(attacker, defender, formulaParams);
        int maxCount = 0;
        for (var i = 2; i < formulaParams.Count; i++)
        {
            maxCount = Math.Max(maxCount, defender.GetBuffRealStackCount((int)formulaParams[i]));
        }
        dmg *= maxCount;
        return dmg;
    }

    private static Fix64 CaculateBaseDmg(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        Fix64 defend = defender.GetAttribute(AttributeEnum.Defensive);
        if (defend <= Fix64.Zero)
            return Fix64.Zero;

        Fix64 skillNormalDmgFactor = (Fix64)formulaParams[0] / PropertyUtil.PERSCENT_RATE;//技能普通伤害参数
        Fix64 skillRealDmgFactor = (Fix64)formulaParams[1] / PropertyUtil.PERSCENT_RATE;//技能真实伤害参数
        Fix64 normalDmg = CaculateNormalDmg(attacker, defender, skillNormalDmgFactor);
        Fix64 realDmg = CaculateRealDmg(attacker, skillRealDmgFactor);
        Fix64 finalDmg = normalDmg + realDmg;

        //种族克制系数
        Fix64 rateFactor = PetConfigUtil.IsRestraint(attacker.Race, defender.Race) ? LogicConfigManager.Instance.FightFormulaFactor.racerestraint : Fix64.One;
        finalDmg *= rateFactor;

        return finalDmg;
    }

    /// <summary>
    /// 最终伤害= 攻击方攻击力*伤害系数*(1-(1/(1+攻击方攻击力/(调整系数*防守方防御力))))
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="skillFactor"></param>
    /// <returns></returns>
    private static Fix64 CaculateNormalDmg(LogicLiveObject attacker, LogicLiveObject defender, Fix64 skillFactor)
    {
        //调整系数
        Fix64 commonFactor = (Fix64)LogicConfigManager.Instance.FightFormulaFactor.dmgcommonfactor;
        //攻击方攻击力
        Fix64 attackValue = attacker.GetAttribute(AttributeEnum.Attack);
        //防御方防御力
        Fix64 defendValue = defender.GetAttribute(AttributeEnum.Defensive);
        //伤害系数
        Fix64 atkFactor = attacker.GetAttribute(AttributeEnum.Attack) * skillFactor;
        //防御系数
        Fix64 defFactor = 1 / (1 + attackValue / (commonFactor * defendValue));
        //基础伤害
        Fix64 normalDmg = atkFactor * (1 - defFactor);
        normalDmg = Fix64.Max(Fix64.Zero, normalDmg);
        return normalDmg;
    }

    /// <summary>
    /// 真实伤害=攻击方攻击*技能系数
    /// </summary>
    /// <param name="attack"></param>
    /// <param name="dmgFactor"></param>
    /// <returns></returns>
    private static Fix64 CaculateRealDmg(LogicLiveObject attacker, Fix64 dmgFactor)
    {
        Fix64 attack = attacker.GetAttribute(AttributeEnum.Attack);
        Fix64 realDmg = attack * dmgFactor;
        return realDmg;
    }


    /// <summary>
    /// 计算基础治疗量
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="paramList"></param>
    /// <returns></returns>
    public static Fix64 CaculateBaseCure(LogicLiveObject attacker, LogicLiveObject defender, int formulaType, List<float> formulaParams)
    {
        switch (formulaType)
        {
            case 1:
                return CaculateBaseCure1(attacker, defender, formulaParams);
            case 2:
                return CaculateBaseDmgOrCure1(attacker, defender, formulaParams);
            case 3:
                return CaculateBaseDmgOrCure2(attacker, defender, formulaParams);
            default:
                Log.Error($"配置了不支持的治疗公式类型：{formulaType}");
                break;
        }
        return Fix64.Zero;
    }

    /// <summary>
    /// 按攻击者攻击力加血( 基础治疗 = 攻击力 * 技能系数 + 基础治疗量）
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="formulaParams"></param>
    /// <returns></returns>
    private static Fix64 CaculateBaseCure1(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        Fix64 skillCureFactor = (Fix64)formulaParams[0];
        Fix64 skillCureBaseValue = (Fix64)formulaParams[1];
        Fix64 attackerAtk = attacker.GetAttribute(AttributeEnum.Attack);
        return attackerAtk * skillCureFactor / PropertyUtil.PERSCENT_RATE + skillCureBaseValue;
    }

    /// <summary>
    /// 按攻击者最大生命百分比加血/扣血
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="formulaParams"></param>
    /// <returns></returns>
    private static Fix64 CaculateBaseDmgOrCure1(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        Fix64 rate = (Fix64)formulaParams[0];
        Fix64 attackerMaxHp = attacker.GetAttribute(AttributeEnum.Health);
        return attackerMaxHp * rate / PropertyUtil.PERSCENT_RATE;
    }

    /// <summary>
    /// 按受击者最大生命百分比加血/扣血
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <param name="formulaParams"></param>
    /// <returns></returns>
    private static Fix64 CaculateBaseDmgOrCure2(LogicLiveObject attacker, LogicLiveObject defender, List<float> formulaParams)
    {
        Fix64 rate = (Fix64)formulaParams[0];
        Fix64 defenderMaxHp = defender.GetAttribute(AttributeEnum.Health);
        return defenderMaxHp * rate / PropertyUtil.PERSCENT_RATE;
    }

    /// <summary>
    /// 计算治疗加成
    /// </summary>
    /// <param name="cure"></param>
    /// <param name="cureAddRate"></param>
    /// <param name="curedAddRate"></param>
    /// <returns></returns>
    public static Fix64 CaculateCureAdd(Fix64 cure, Fix64 cureAddRate, Fix64 curedAddRate)
    {
        return cure * (Fix64.Hundred + cureAddRate) / PropertyUtil.PERSCENT_RATE * (Fix64.Hundred + curedAddRate) / PropertyUtil.PERSCENT_RATE;
    }

    public static Fix64 GetAccuracyRate(Fix64 accuracyValue, Fix64 missValue)
    {
        var param1 = LogicConfigManager.Instance.FightFormulaFactor.hitparam1;
        var param2 = LogicConfigManager.Instance.FightFormulaFactor.hitparams2;
        var accuracyRate = accuracyValue / (accuracyValue + missValue * param1 + param2);
        return accuracyRate;
    }

    /// <summary>
    /// 是否命中
    /// </summary>
    /// <param name="accuracyRate"></param>
    /// <param name="random"></param>
    /// <returns></returns>
    public static bool IsAccuracy(Fix64 accuracyRate, PRandom random)
    {
        accuracyRate = Fix64.Max(accuracyRate, LogicConfigManager.Instance.FightFormulaFactor.minaccuracyrate);
        return random.IsInRate(accuracyRate);
    }

    public static bool IsCritical(Fix64 critical, Fix64 antiCritial, PRandom random)
    {
        var param1 = LogicConfigManager.Instance.FightFormulaFactor.criticalparam1;
        var param2 = LogicConfigManager.Instance.FightFormulaFactor.criticalparam2;
        var criticalRate = critical / (critical + antiCritial * param1 + param2);
        return IsCritical(criticalRate, random);
    }

    /// <summary>
    /// 是否暴击
    /// </summary>
    /// <param name="criticalRate"></param>
    /// <returns></returns>
    public static bool IsCritical(Fix64 criticalRate, PRandom random)
    {
        criticalRate = Fix64.Min(criticalRate, LogicConfigManager.Instance.FightFormulaFactor.maxcriticalrate);
        return random.IsInRate(criticalRate);
    }

    /// <summary>
    /// 计算暴击加成（伤害、治疗通用）
    /// </summary>
    /// <param name="baseValue"></param>
    /// <param name="criticalPowerRate"></param>
    /// <returns></returns>
    public static Fix64 CaculateCriticalAdd(Fix64 baseValue, Fix64 criticalPowerRate)
    {
        criticalPowerRate = Fix64.Clamp(criticalPowerRate, LogicConfigManager.Instance.FightFormulaFactor.mincriticalpowerrate, LogicConfigManager.Instance.FightFormulaFactor.maxcriticalpowerrate);
        baseValue = criticalPowerRate / PropertyUtil.PERSCENT_RATE * baseValue;
        return baseValue;
    }

    public static Fix64 GetCriticalPowerRate(Fix64 criticalPower, Fix64 antiCriticalPower)
    {
        var param1 = LogicConfigManager.Instance.FightFormulaFactor.criticalpowerparam1;
        var param2 = LogicConfigManager.Instance.FightFormulaFactor.criticalpowerparam2;
        var criticalPowerRate = criticalPower / (criticalPower + antiCriticalPower * param1 + param2);
        return criticalPowerRate;
    }

    /// <summary>
    /// 计算致死伤害
    /// </summary>
    /// <param name="isDmgMaxHp"></param>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <returns></returns>
    public static Fix64 CaculateSublethalDamageRate(bool isDmgMaxHp, LogicLiveObject attacker, LogicLiveObject defender)
    {
        if (isDmgMaxHp)
            return Fix64.One;
        Fix64 value = Fix64.Zero;
        if (attacker != null)
        {
            value += attacker.GetAttribute(AttributeEnum.AttackSublethalDamage) / PropertyUtil.PERSCENT_RATE;
        }
        if (defender != null)
        {
            value += defender.GetAttribute(AttributeEnum.DefendSublethalDamage) / PropertyUtil.PERSCENT_RATE;
        }
        value = Fix64.Min(value, Fix64.One);
        return value;
    }


    public static Fix64 GetDmgToBasement(LogicLiveObject attacker)
    {
        if (attacker is LogicPet logicPet)
        {
            int rarity = attacker.Rarity;
            int index = rarity - 1;
            int count = LogicConfigManager.Instance.GameConfig.dmgtobasement.Count;
            if (index < 0)
            {
                index = 0;
            }
            else if (index >= count)
            {
                index = count - 1;
            }
            return (Fix64)LogicConfigManager.Instance.GameConfig.dmgtobasement[index];
        }
        else if (attacker is LogicSummon logicSummon)
        {
            return (Fix64)LogicConfigManager.Instance.GameConfig.dmgtobasement[0];
        }
        return Fix64.One;
    }



    public struct BossDmgStruct
    {
        public long current;
        public long maxValue;
        public int count;
    }

    public static BossDmgStruct GetBossLifeValue(Fix64 bossTotalDmg)
    {
        BossDmgStruct data = new BossDmgStruct();
        int count = 1;
        int X = LogicConfigManager.Instance.GameConfig.bosscalcx;
        float N = LogicConfigManager.Instance.GameConfig.bosscalcn / PropertyUtil.PROPERTY_RATE;
        double currentLifeMaxValue = 0f;
        double totalValue = (double)bossTotalDmg;
        while (true)
        {
            currentLifeMaxValue = X * Math.Pow(N, count - 1);
            if (totalValue <= currentLifeMaxValue) break;

            totalValue -= currentLifeMaxValue;

            count++;
        }
        data.current = (long)totalValue;
        data.maxValue = (long)currentLifeMaxValue;
        data.count = count;
        return data;
    }
}
