using ETHotfix.PetUtils;
using ETHotfix.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 属性计算器接口
    /// </summary>
    public interface IPropertyCalculator
    {
        /// <summary>
        /// 包含了加成属性 1000 1001...
        /// </summary>
        Dictionary<int, double> Propertys { get; }
    }


    public static class PropertyTool
    {
        static readonly int extendAttackType = (int)PetProperty.ExtendAttackRate;
        static readonly int extendDefenceType = (int)PetProperty.ExtendDefenceRate;
        static readonly int extendHealthType = (int)PetProperty.ExtendHealthRate;
        static readonly int extendCriticalRateType = (int)PetProperty.ExtendCriticalRateRate;

        static Dictionary<int, double> basePropDic = new Dictionary<int, double>();
        static Dictionary<int, double> additionPropDic = new Dictionary<int, double>();
        static List<IPropertyCalculator> propertyCalculators = new List<IPropertyCalculator>();
        /// <summary>
        /// 最大常用属性类型值,不包含加成等奇怪属性
        /// </summary>
        public const int MaxPropety = 12;
        /// <summary>
        /// 最大额外属性
        /// </summary>
        public const int MaxExtendPropety = 1005;
        /// <summary>
        /// 最小额外属性
        /// </summary>
        public const int MinExtendPropety = 1000;
        public static void GetPropertys<T>(this List<T> calculators, ref Dictionary<int, double> result) where T : IPropertyCalculator
        {
            RestAsAllPropertys(basePropDic);
            additionPropDic.Clear();
            for (int i = 0; i < calculators.Count; i++)
            {
                T calculator = calculators[i];
                foreach (var pair in calculator.Propertys)
                {
                    int key = pair.Key;
                    PetProperty type = (PetProperty)key;
                    double value = pair.Value;
                    if (type >= PetProperty.AllMainProp)
                    {
                        switch (type)
                        {
                            case PetProperty.AllMainProp:
                                if (!additionPropDic.ContainsKey(extendAttackType))
                                {
                                    additionPropDic.Add(extendAttackType, value);
                                }
                                else
                                {
                                    additionPropDic[extendAttackType] += value;
                                }

                                if (!additionPropDic.ContainsKey(extendDefenceType))
                                {
                                    additionPropDic.Add(extendDefenceType, value);
                                }
                                else
                                {
                                    additionPropDic[extendDefenceType] += value;
                                }

                                if (!additionPropDic.ContainsKey(extendHealthType))
                                {
                                    additionPropDic.Add(extendHealthType, value);
                                }
                                else
                                {
                                    additionPropDic[extendHealthType] += value;
                                }
                                break;
                            case PetProperty.CurrentHealth:
                            case PetProperty.ExtendAttackRate:
                            case PetProperty.ExtendDefenceRate:
                            case PetProperty.ExtendHealthRate:
                            case PetProperty.ExtendCriticalRateRate:
                                if (!additionPropDic.ContainsKey(key))
                                {
                                    additionPropDic.Add(key, value);
                                }
                                else
                                {
                                    additionPropDic[key] += value;
                                }
                                break;
                        }
                    }
                    else
                    {
                        if (!basePropDic.ContainsKey(key))
                        {
                            basePropDic.Add(key, value);
                        }
                        else
                        {
                            basePropDic[key] += value;
                        }
                    }
                }
            }
            foreach (var pair in basePropDic)
            {
                int key = pair.Key;
                PetProperty type = (PetProperty)key;
                double value = pair.Value;

                switch (type)
                {
                    case PetProperty.Null:
                        break;
                    case PetProperty.Attack:
                        if (additionPropDic.ContainsKey(extendAttackType))
                        {
                            var addtion = additionPropDic[extendAttackType];
                            value *= (1 + addtion / PropertyUtil.PROPERTY_RATE);
                        }
                        break;
                    case PetProperty.Defensive:
                        if (additionPropDic.ContainsKey(extendDefenceType))
                        {
                            var addtion = additionPropDic[extendDefenceType];
                            value *= (1 + addtion / PropertyUtil.PROPERTY_RATE);
                        }
                        break;
                    case PetProperty.Health:
                        if (additionPropDic.ContainsKey(extendHealthType))
                        {
                            var addtion = additionPropDic[extendHealthType];
                            value *= (1 + addtion / PropertyUtil.PROPERTY_RATE);
                        }
                        break;
                    case PetProperty.CriticalRate:
                        if (additionPropDic.ContainsKey(extendCriticalRateType))
                        {
                            var addtion = additionPropDic[extendCriticalRateType];
                            value *= (1 + addtion / PropertyUtil.PROPERTY_RATE);
                        }
                        break;
                    default:
                        break;
                }
                if (!result.ContainsKey(key))
                {
                    result.Add(key, value);
                }
                else
                {
                    result[key] += value;
                }
            }
        }

        /// <summary>
        /// 设置包含有所有属性的字典,并重置为0
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static Dictionary<int, T> RestAsAllPropertys<T>(Dictionary<int, T> dic) where T : struct
        {
            for (int i = 1; i <= MaxPropety; i++)//保证所有属性都有
            {
                dic[i] = default;
            }

            for (int i = MinExtendPropety; i <= MaxExtendPropety; i++)
            {
                dic[i] = default;
            }
            return dic;
        }
        /// <summary>
        /// 设置包含有所有属性的字典,并重置为0
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static Dictionary<int, long> RestAsAllPropertys(Dictionary<int, long> dic)
        {
            for (int i = 1; i <= MaxPropety; i++)//保证所有属性都有
            {
                dic[i] = 0;
            }
            for (int i = MinExtendPropety; i <= MaxExtendPropety; i++)
            {
                dic[i] = 0;
            }
            return dic;
        }
        /// <summary>
        /// 设置包含有所有属性的字典,并重置为0
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dic"></param>
        /// <returns></returns>
        public static Dictionary<int, double> RestAsAllPropertys(Dictionary<int, double> dic)
        {
            for (int i = 1; i <= MaxPropety; i++)//保证所有属性都有
            {
                dic[i] = 0;
            }
            for (int i = MinExtendPropety; i <= MaxExtendPropety; i++)
            {
                dic[i] = 0;
            }
            return dic;
        }
        /// <summary>
        /// 获得总的属性包含符文属性((pet+rune)*suit) (真实值没有*1000)   攻防血属性=（基础属性值+符文属性值）*符文套装加成+神器提供属性
        /// </summary>
        /// <param name="runes">符文</param>
        /// <param name="petCfgId">宠物配置id</param>
        /// <param name="petLevel">宠物等级</param>
        /// <param name="petRarity">宠物品质</param>
        /// <param name="isUseRuneSuit">是否使用套装加成属性（已废弃，均会算符文套装属性）</param>
        /// <param name="isUseArtifact">是否使用神器加成属性</param>   
        /// <param name="isMonster">是否是宠物</param>
        /// <param name="sumPropetiesRef">外部字典（防止多余gc）</param>
        /// <returns></returns>
        public static Dictionary<int, double> GetSumPropety(List<Rune> runes, int petCfgId, int petLevel, int petRarity, Dictionary<int, int> upPropertys, int gemId, bool isUseRuneSuit, bool isUseArtifact, bool isMonster, Dictionary<int, double> sumPropetiesRef = null)
        {
            Dictionary<int, double> sumPropeties = null;
            propertyCalculators.Clear();
            if (sumPropetiesRef == null)
            {
                sumPropeties = new Dictionary<int, double>();
            }
            else
            {
                sumPropeties = sumPropetiesRef;
            }
            if (runes != null)
            {
                RuneListCalculator.Ins.SetData(runes, isUseRuneSuit);
                propertyCalculators.Add(RuneListCalculator.Ins);
            }
            if (upPropertys != null)
            {
                PetAwakeUpCalculator.Ins.SetData(upPropertys);
                propertyCalculators.Add(PetAwakeUpCalculator.Ins);
            }
            PetBaseCalculator.Ins.SetData(petCfgId, petLevel, petRarity, isMonster);
            propertyCalculators.Add(PetBaseCalculator.Ins);

            if (gemId > 0)
            {
                GemCalculator.Ins.SetData(gemId);
                propertyCalculators.Add(GemCalculator.Ins);
            }
         
            propertyCalculators.GetPropertys(ref sumPropeties);
            if (isUseArtifact)//神器百分比加完后最后算
            {
                propertyCalculators.Clear();
                propertyCalculators.Add(GlobalExtraCalculator.Ins);
                propertyCalculators.GetPropertys(ref sumPropeties);
            }
            return sumPropeties;
        }
        public static Dictionary<int, double> GetSumPropety(List<Rune> runes, Pet pet, int gemId, bool isUseRuneSuit, bool isUseArtifact)
        {
            Dictionary<int, int> awakeUpLvlsDic = new Dictionary<int, int>();
            PetAwakeUpCalculator.GetAwakeUpLvlsDic(pet, awakeUpLvlsDic);
            return GetSumPropety(runes, pet.PetBookId, pet.PetLvl, pet.PetRarity, awakeUpLvlsDic, gemId, isUseRuneSuit, isUseArtifact, false);
        }
        /// <summary>
        /// 获得宠物属性（不包含符文）
        /// </summary>
        /// <param name="pet"></param>
        /// <returns></returns>
        public static Dictionary<int, double> GetPetPropertyWithOutRune(Pet pet)
        {
            return GetSumPropety(null, pet, pet.GetPetGemCfgId(), false, true);
        }
    }
}
