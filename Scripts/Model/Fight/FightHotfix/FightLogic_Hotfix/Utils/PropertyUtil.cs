using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public static class PropertyUtil
{
    public const float PROPERTY_RATE = 1000;//用于千分比转值
    public const float PROPERTY_RATE2 = 10000f;//用于万分比转值
    public const float PROPERTY_PERSENT_RATE = 10f;//用于千分比转百分比
    public const float PROPERTY_PERSENT_RATE1 = 100f;//用于万分比转百分比

    /// <summary>
    /// 用来保留小数位后两位
    /// </summary>
    public const float Hundred = 100f;
    /// <summary>
    /// 用来保留小数位后一位
    /// </summary>
    public const float Ten = 10f;
    /// <summary>
    /// 真实的战力比例
    /// </summary>
    public const int REAL_ABILITY_RATE = 1;
    /// <summary>
    /// 属性的战力比例
    /// </summary>
    public const int REAL_ATTRIBUTE_RATE = 1;
    public static readonly Fix64 PERSCENT_RATE = Fix64.Hundred;

    //怪物基础属性
    private static Dictionary<int, Dictionary<int, int>> _monsterBaseProDic = new Dictionary<int, Dictionary<int, int>>();


    /// <summary>
    /// 获取怪物属性（基础属性+升级成长属性）
    /// </summary>
    /// <param name="monsterCfgId"></param>
    /// <param name="petLevel"></param>
    /// <returns></returns>
    public static Dictionary<int, Fix64> GetMonsterProperty(int monsterCfgId, int petLevel, int rarity)
    {
        Dictionary<int, Fix64> dic = new Dictionary<int, Fix64>();
        Dictionary<int, int> petBasePropertie = GetPetBaseProperties(monsterCfgId);
        var monsterConfig = LogicConfigManager.Instance.MonsterConfig_id[monsterCfgId];
        var petConfig = LogicConfigManager.Instance.PetBaseProperties_petid[monsterConfig.petcfgid];
        var propertymodel = petConfig.propertymodel;
        var rarityConfig = PetConfigUtil.GetPetRarityCfg(rarity, propertymodel);
        int factor = 1;
        List<List<int>> fixproperties = null;
        if (rarityConfig == null)
        {
            Log.Error($"策划大大，您配置了错误品质的怪物。怪物ID：{monsterCfgId}, 品质：{rarity}");
        }
        else
        {
            factor = rarityConfig.monsterfactor;
            ///品质加的固定属性
            fixproperties = rarityConfig.monsterfixproperties;
        }
        foreach (var kv in petBasePropertie)//攻防血成长属性
        {
            int proId = kv.Key;
            int proValue = kv.Value;
            if (proId <= 3)
            {
                dic[proId] = PetAddADHRateDataFix64(proValue, petLevel, factor, propertymodel, proId,true);
            }
            else
            {
                dic[proId] = (Fix64)proValue;
            }
        }
        List<List<int>> otherGroupFactors = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.MonsterOtherGroupFactorByLvl(petLevel, propertymodel);
        foreach (var it in otherGroupFactors)//其他成长属性
        {
            if (!dic.ContainsKey(it[0]))
            {
                dic.Add(it[0], Fix64.Zero);
            }
            dic[it[0]] += it[1];
        }

        foreach (var list in fixproperties)//品质固定属性
        {
            int proId = list[0];
            Fix64 proValue = (Fix64)list[1];
            if (dic.ContainsKey(proId))
            {
                dic[proId] += proValue;
            }
            else
            {
                dic[proId] = proValue;
            }
        }
        return dic;
    }

    /// <summary>
    /// 属性值和属性比分开加成
    /// </summary>
    /// <param name="valueDic"></param>
    /// <param name="persentDic"></param>
    /// <param name="propertyDic"></param>
    public static void AddPetProperty(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic, Dictionary<int, long> propertyDic)
    {
        if (propertyDic == null)
            return;

        foreach (var kv in propertyDic)
        {
            int propertyId = kv.Key;
            Fix64 value = (Fix64)kv.Value;

            AddPetProperty(valueDic, persentDic, propertyId, value);
        }
    }

    /// <summary>
    /// 属性值和属性比分开加成
    /// </summary>
    /// <param name="valueDic"></param>
    /// <param name="persentDic"></param>
    /// <param name="propertyDic"></param>
    public static void AddPetProperty(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic, Dictionary<int, Fix64> propertyDic)
    {
        if (propertyDic == null)
            return;

        foreach (var kv in propertyDic)
        {
            int propertyId = kv.Key;
            Fix64 value = kv.Value;

            AddPetProperty(valueDic, persentDic, propertyId, value);
        }
    }

    /// <summary>
    /// 属性值和属性比分开加成
    /// </summary>
    /// <param name="valueDic"></param>
    /// <param name="persentDic"></param>
    /// <param name="propertyList"></param>
    public static void AddPetProperty(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic, List<List<int>> propertyList)
    {
        if (propertyList == null)
            return;

        foreach (var list in propertyList)
        {
            int propertyId = list[0];
            Fix64 value = (Fix64)list[1];
            AddPetProperty(valueDic, persentDic, propertyId, value);
        }
    }

    /// <summary>
    /// 属性值和属性比分开加成
    /// </summary>
    /// <param name="valueDic"></param>
    /// <param name="persentDic"></param>
    /// <param name="propertyId"></param>
    /// <param name="propertyValue"></param>
    public static void AddPetProperty(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic, int propertyId, Fix64 propertyValue)
    {
        if (propertyValue == Fix64.Zero)
            return;
        Property propertyConfig = GetPropertyConfig(propertyId);
        List<List<int>> attributeList = propertyConfig.attribute;
        if (attributeList.Count > 0)
        {
            for (var j = 0; j < attributeList.Count; j++)
            {
                var attrSubList = attributeList[j];
                int attributeId = attrSubList[0];
                var attributeEnum = (AttributeEnum)attributeId;
                var attributeConfig = GetAttributeConfig(attributeId);
                var attributeValue = attrSubList[1] * propertyValue.ToRealValue(attributeConfig.ispersent == 1);
                var attributePersent = attrSubList[2] * propertyValue.ToRealValue(true);
                if (valueDic.TryGetValue(attributeEnum, out Fix64 value))
                {
                    valueDic[attributeEnum] = attributeValue + value;
                }
                else
                {
                    valueDic[attributeEnum] = attributeValue;
                }

                if (persentDic.TryGetValue(attributeEnum, out Fix64 persent))
                {
                    persentDic[attributeEnum] = attributePersent + persent;
                }
                else
                {
                    persentDic[attributeEnum] = attributePersent;
                }
            }
        }
    }

    /// <summary>
    /// 合并属性值和属性比，算出总属性
    /// </summary>
    /// <param name="valueDic"></param>
    /// <param name="persentDic"></param>
    /// <returns></returns>
    public static Dictionary<AttributeEnum, Fix64> GetFinalAttribute(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic)
    {
        if (persentDic == null || persentDic.Count == 0)
            return new Dictionary<AttributeEnum, Fix64>(valueDic);
        Dictionary<AttributeEnum, Fix64> finalDic = new Dictionary<AttributeEnum, Fix64>();
        foreach (var kv in valueDic)
        {
            var attributeEnum = kv.Key;
            var attributeValue = kv.Value;
            Fix64 attributePercent = Fix64.Zero;
            if (persentDic.TryGetValue(attributeEnum, out Fix64 persent))
            {
                attributePercent = persent;
            }
            finalDic.Add(attributeEnum, ((PERSCENT_RATE + attributePercent) / PERSCENT_RATE * attributeValue));
        }
        return finalDic;
    }

    /// <summary>
    /// 获取怪物基础属性
    /// </summary>
    /// <param name="petCfgId"></param>
    /// <returns></returns>
    public static Dictionary<int, int> GetPetBaseProperties(int monsterCfgId)
    {
        lock (_monsterBaseProDic)
        {
            if (!_monsterBaseProDic.TryGetValue(monsterCfgId, out Dictionary<int, int> proDic))
            {
                MonsterConfig monsterConfig = LogicConfigManager.Instance.MonsterConfig_id[monsterCfgId];
                List<List<int>> proList = null;
                if (monsterConfig.properties.Count == 0)
                {
                    PetBaseProperties petBaseProperties = LogicConfigManager.Instance.PetBaseProperties_petid[monsterConfig.petcfgid];
                    proList = petBaseProperties.petproperties;
                }
                else
                {
                    proList = monsterConfig.properties;
                }
                proDic = new Dictionary<int, int>();
                foreach (var data in proList)
                {
                    proDic[data[0]] = data[1];
                }

                _monsterBaseProDic[monsterCfgId] = proDic;
            }

            return proDic;
        }
    }

    /// <summary>
    /// 宠物属性攻防血加成(请同步修改PetAddRateData)
    /// </summary>
    /// <param name="baseValue"></param>
    /// <param name="lvl"></param>
    /// <param name="addRate">除以10000</param>
    /// <param name="corrected">修正值</param>
    /// <returns></returns>
    public static Fix64 PetAddADHRateDataFix64(int baseValue, int lvl, int addRate, int propertymodel, int propertyType, bool isMonster)
    {
        Fix64 realBaseValue = (Fix64)baseValue / PropertyUtil.REAL_ABILITY_RATE;
        double addRates = (addRate) / PROPERTY_RATE;
        return realBaseValue * addRates * FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.PetADHGroupFactorByLvl(lvl, propertymodel, propertyType, isMonster);
    }
    /// <summary>
    /// 宠物攻防血属性加成(请同步修改PetAddRateDataFix64)
    /// </summary>
    /// <param name="baseValue"></param>
    /// <param name="lvl"></param>
    /// <param name="addRate">除以10000</param>
    /// <param name="corrected">修正值</param>
    /// <returns></returns>
    public static double PetAddADHRateData(int baseValue, int lvl, int addRate, int propertymodel, int propertyType, bool isMonster)
    {
        double realBaseValue = baseValue / PropertyUtil.REAL_ABILITY_RATE;
        double addRates = (addRate) / PROPERTY_RATE;
        return realBaseValue * addRates * FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.PetADHGroupFactorByLvl(lvl, propertymodel, propertyType, isMonster);
    }
    ///// <summary>
    ///// 计算宠物觉醒成长 (千分比)
    ///// </summary>
    ///// <param name="baseData">基础属性</param>
    ///// <param name="upLevel">觉醒等级</param>
    ///// <param name="addRate">成长值</param>
    ///// <returns></returns>
    //public static float PetGroupUpDataTwo(float baseData, int upLevel, float addRate)
    //{
    //    float addRates = addRate / PropertyUtil.PROPERTY_RATE2;
    //    float petDatas = baseData / PropertyUtil.PROPERTY_RATE;
    //    return ((upLevel * addRates) + petDatas) * (float)PropertyUtil.PROPERTY_RATE;
    //}
    public static Fix64 ToRealValue(this int num, bool isPersent)
    {
        return ToRealValue((Fix64)num, isPersent);
    }

    public static Fix64 ToRealValue(this long num, bool isPersent)
    {
        return ToRealValue((Fix64)num, isPersent);
    }

    /// <summary>
    /// 值类型不变
    /// 百分比类型把乘以10000的值转换为乘以100的值，即百分号前面的数值
    /// </summary>
    /// <param name="num"></param>
    /// <param name="isPersent">是否是百分比类型</param>
    /// <returns></returns>
    public static Fix64 ToRealValue(this Fix64 num, bool isPersent)
    {
        if (isPersent)
        {
            return num / PROPERTY_PERSENT_RATE1;
        }
        else
        {
            return num / PropertyUtil.REAL_ABILITY_RATE;
        }
    }

    public static Property GetPropertyConfig(int propertyId)
    {
        return LogicConfigManager.Instance.Property_id[propertyId];
    }

    public static FightAttribute GetAttributeConfig(int attributeId)
    {
        return LogicConfigManager.Instance.FightAttribute_id[attributeId];
    }

    public static (Dictionary<AttributeEnum, Fix64>, Dictionary<AttributeEnum, Fix64>) GetActivityBossGrowth(int oldStack, int newStack)
    {
        Dictionary<AttributeEnum, Fix64> valueDic = new Dictionary<AttributeEnum, Fix64>();
        Dictionary<AttributeEnum, Fix64> persentDic = new Dictionary<AttributeEnum, Fix64>();
        var configList = LogicConfigManager.Instance.GetExcelData<ActivityBossGrowth>().ToList();

        ActivityBossGrowth config = null;

        for (var stack = oldStack + 1; stack <= newStack; stack++)
        {
            ActivityBossGrowth selectConfig = null;
            for (var i = 0; i < configList.Count; i++)
            {
                config = configList[i];
                if (stack < config.id)
                {
                    break;
                }
                else if (stack == config.id)
                {
                    selectConfig = config;
                    break;
                }
                else
                {
                    selectConfig = config;
                }
            }
            if (selectConfig == null)
                selectConfig = configList[0];
            AddActivityBossGrowth(valueDic, persentDic, selectConfig);
        }
        return (valueDic, persentDic);
    }


    private static void AddActivityBossGrowth(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic, ActivityBossGrowth config)
    {
        List<List<float>> addAttributeList = config.addattribute;
        foreach (var subList in addAttributeList)
        {
            AttributeEnum attrId = (AttributeEnum)(int)subList[0];
            Fix64 value = (Fix64)subList[1];
            bool isPersent = (int)subList[2] == 1;
            if (isPersent)
            {
                if (persentDic.ContainsKey(attrId))
                {
                    persentDic[attrId] = persentDic[attrId] + value;
                }
                else
                {
                    persentDic[attrId] = value;
                }
            }
            else
            {
                if (valueDic.ContainsKey(attrId))
                {
                    valueDic[attrId] = valueDic[attrId] + value;
                }
                else
                {
                    valueDic[attrId] = value;
                }
            }
        }
    }
}
