using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using Excel;
using System.Linq;
using System;
using ETHotfix.Proto;
using UnityEngine.UI;
using System.Text;
using Google.Protobuf.Collections;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using ETModel;

namespace ETHotfix.PetUtils
{
    public static class PetTools
    {
        /// <summary>
        /// 最大品质
        /// </summary>
        private const int MaxRiarity = 10;
        private static PetViewManager manager { get => GameDocument.Instance.PetViewManager; }
        private static BagManager bagManager { get => GameDocument.Instance.BagManager; }
        public static readonly List<PetProperty> RunePropertys = new List<PetProperty>() { PetProperty.Attack, PetProperty.Defensive, PetProperty.Health, PetProperty.CriticalRate, PetProperty.CriticalDamage };
        /// <summary>
        ///  所有 自然 蛮荒 深渊 地狱
        /// </summary>
        /// <param name="petType"></param>
        /// <returns></returns>
        public static string GetPetTypeName(this PetType petType)
        {
            string str = "";
            switch (petType)
            {
                case PetType.All:
                    str = GameDocument.Instance.StrLib[968];
                    break;
                case PetType.Nature:
                    str = GameDocument.Instance.StrLib[118];
                    break;
                case PetType.Wild:
                    str = GameDocument.Instance.StrLib[116];
                    break;
                case PetType.Abyss:
                    str = GameDocument.Instance.StrLib[128];
                    break;
                case PetType.Hell:
                    str = GameDocument.Instance.StrLib[119];
                    break;
            }
            return str;
        }
        /// <summary>
        /// 根据属性类型获得属性名字
        /// </summary>
        /// <param name="type"></param>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static string GetPropertyNameByType(int type)
        {
            string names = GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig(type).name];
            return names;
        }
        /// <summary>
        /// 获取符文基础属性
        /// </summary>
        /// <param name="type"></param>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static int LoadBaseproperties(int type, int bookId, int lvl)
        {
            var baseproperties = GameDocument.Instance.RuneManager.GetPetRuneExpCfgByRun(bookId, lvl).baseproperties;
            foreach (var data in baseproperties)
            {
                if (data[0] == type)
                {
                    return data[1];
                }
            }
            return 0;
        }
        static List<Rune> recommendedRunes = new List<Rune>();
        /// <summary>
        /// 一键装备
        /// </summary>
        public static List<Rune> GetOneKeyEquipment(int oneKeyEquipType, string petId)
        {
            recommendedRunes.Clear();
            int index = oneKeyEquipType;
            var runItem2 = GetBestRune(petId, 2, index);
            var runItem3 = GetBestRune(petId, 3, index);
            var runItem4 = GetBestRune(petId, 4, index);
            var runItem1 = GetBestRune(petId, 1, index);
            if (runItem1 != null) recommendedRunes.Add(runItem1.rune);
            if (runItem2 != null) recommendedRunes.Add(runItem2.rune);
            if (runItem3 != null) recommendedRunes.Add(runItem3.rune);
            if (runItem4 != null) recommendedRunes.Add(runItem4.rune);
            return recommendedRunes;
        }
        static List<PetRuneInfo> tempPetRuneInfos = new List<PetRuneInfo>();
        /// <summary>
        /// 根据类型取得最佳符文（包含已装备的）
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="runeType"></param>
        /// <param name="oneKeyType"></param>
        /// <returns></returns>
        public static PetRuneInfo GetBestRune(string petId, int runeType, int oneKeyType)
        {
            tempPetRuneInfos.Clear();
            List<PetRuneInfo> list = GameDocument.Instance.RuneManager.SortRunes[runeType][oneKeyType];
            PetRuneInfo suitRune = null; ;//如果装备的有则必须比装备的装备好才能替换
            foreach (PetRuneInfo petRuneInfo in list)
            {
                if (string.IsNullOrEmpty(petRuneInfo.rune.RunePet))
                {
                    tempPetRuneInfos.Add(petRuneInfo);
                }
                else if (petRuneInfo.rune.RunePet == petId)
                {
                    suitRune = petRuneInfo;
                }
            }
            //var runeInfos = manager.PetRuneInfo.Where((it) => (string.IsNullOrEmpty(it.rune.RunePet) || (it.rune.RunePet == petId)) && (it.petRuneConfig.runetype == runeType)).
            //    OrderByDescending((it) =>
            //    {
            //        var runePropety = it.rune.GetRunePropety();
            //        int value = 0;
            //        runePropety.TryGetValue(oneKeyType + 1, out value);//服务器记录的一键装备类型为0 1 2 3
            //        return value * 100 + it.petRuneConfig.runerarity * 10 + (it.rune.RunePet == petId ? 1 : 0);
            //    });
            PetRuneInfo bestRune = tempPetRuneInfos.Count > 0 ? tempPetRuneInfos[0] : null;
            if ((suitRune != null))
            {
                if (bestRune == null || (suitRune.GetSortPetRuneweight(oneKeyType) >= bestRune.GetSortPetRuneweight(oneKeyType)))
                {
                    return suitRune;
                }
            }
            return bestRune;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runeInfo"></param>
        /// <param name="oneKeyType"></param>
        /// <returns></returns>
        public static long GetSortPetRuneweight(this PetRuneInfo runeInfo, int oneKeyType)
        {
            var runePropety = SingleRuneCalculator.GetRuneProperty(runeInfo.rune, null, true);
            double value = 0;
            runePropety.TryGetValue(oneKeyType + 1, out value);
            long newNumber = ((long)value) * 10000;
            return newNumber + runeInfo.petRuneConfig.runerarity * 100 + runeInfo.Level;
        }
        const string RuneExRangeStr = "({0}--{1})";
        /// <summary>
        /// 获得额外属性的范围字符串
        /// </summary>
        /// <param name="type"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static string GetRuneExRangePropStr(int type, int min, int max)
        {
            string number1 = LoadAutoPropertyStr(type, min);
            string number2 = LoadAutoPropertyStr(type, max);
            return string.Format(RuneExRangeStr, number1, number2);
        }
        public static Dictionary<int, int> LoadPetBaseProperties(PetInfo petinfo)
        {
            Dictionary<int, int> getPetBaseProperties = new Dictionary<int, int>();
            PetBaseProperties petBaseProperties = manager.FindPetCfgByBookId(petinfo.PetConfig.petid);
            for (int i = 0; i < petBaseProperties.petproperties.Count; i++)
            {
                getPetBaseProperties.Add(petBaseProperties.petproperties[i][0], petBaseProperties.petproperties[i][1]);
            }
            //getPetBaseProperties.Add((int)PetProperty.Range, petBaseProperties.shootrange);
            //getPetBaseProperties.Add((int)PetProperty.Target, petBaseProperties.shoottarget);
            return getPetBaseProperties;
        }
        /// <summary>
        /// 获得某个宠物能够升的最大级
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="extraConsume">额外消耗的资源</param>
        /// <param name="sumConsume">总的消耗的资源</param>
        /// <param name="maxUpCount">最大能够提升多少次（-1表示无限制）</param>
        /// <returns></returns>
        public static int GetLvlUpPetMaxLvl(PetInfo petInfo, List<List<int>> extraConsume, List<List<int>> sumConsume = null, int maxUpCount = -1)
        {
            if (sumConsume == null)
            {
                sumConsume = new List<List<int>>();
            }
            else
            {
                sumConsume.RestRes();
            }
            sumConsume.AddRess(extraConsume);
            int maxLvl = PetLvlUpConditionAgent.Ins.GetMaxLvl(petInfo.InsId);
            if (petInfo.Level >= maxLvl)
            {
                return petInfo.Level;
            }

            int currentUpCount = 0;
            bool isPetCore = petInfo.PetConfig.IsPetCore();
            for (int i = petInfo.Level; i <= maxLvl; i++)
            {
                currentUpCount++;
                var upConsume = GetPetUpConsumeCfg(PetUpType.level, i, petInfo.Id);
                if (upConsume != null)
                {
                    sumConsume.AddRess(upConsume.upconsume);
                    if (isPetCore)
                        sumConsume.AddRess(upConsume.extraconsume);
                }

                if (!ResUtil.EnoughRes(sumConsume))
                {
                    if (i > petInfo.Level)
                    {
                        sumConsume.RemoveRess(upConsume.upconsume);
                        if (isPetCore)
                            sumConsume.RemoveRess(upConsume.extraconsume);
                        return i;
                    }
                    else//表示一级也升不了
                    {
                        return petInfo.Level;
                    }
                }
                if (i == maxLvl)
                {
                    return maxLvl;
                }
                if (maxUpCount > 0)
                {
                    if (currentUpCount > maxUpCount)
                    {
                        return i;
                    }
                }
            }
            return petInfo.Level;
        }
        public static bool CanPetLvlUpWithTip(string petId, int upLvl)
        {
            return PetLvlUpConditionAgent.Ins.IsCondition(petId, upLvl, true);
        }
        /// <summary>
        /// 宠物是否能升级
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="upLvl"></param>
        /// <returns></returns>
        public static bool CanPetLvlUp(string petId, int upLvl)
        {
            return PetLvlUpConditionAgent.Ins.IsCondition(petId, upLvl);
        }

        public static bool HasBreakResId(this List<List<int>> upconsume)
        {
            var breakResId = GameDocument.Instance.GameConfig.petbreakresid;
            for (int i = 0; i < upconsume.Count; i++)
            {
                var item = upconsume[i];
                if (item[1] == breakResId)
                    return true;
            }
            return false;
        }
        static List<List<int>> tempList2 = new List<List<int>>();
        /// <summary>
        /// 获得升级消耗
        /// </summary>
        /// <param name="petUptype">升级类型</param>
        /// <param name="petInfo">升级宠物信息等级</param>
        public static List<List<int>> GetPetUpConsume(PetUpType petUptype, PetInfo petInfo)
        {
            int number = 0;
            switch (petUptype)
            {
                case PetUpType.rarity://升星要对应单独的宠物
                    number = petInfo.Rarity;
                    break;
                case PetUpType.level:
                    number = petInfo.petProto.PetLvl;
                    break;
                case PetUpType.evolution:
                    number = petInfo.petProto.EvolveLv;
                    break;
            }
            var upConsume = GetPetUpConsumeCfg(petUptype, number, petInfo.Id);
            if (upConsume == null)
            {
                return new List<List<int>>();
            }
            if (upConsume.upconsume.HasBreakResId())
            {
                if (petInfo.PetConfig.IsPetCore())
                {
                    tempList2.Clear();
                    tempList2.AddRange(upConsume.upconsume);
                    if (upConsume.extraconsume.Count > 0)
                        tempList2.AddRange(upConsume.extraconsume);

                    return tempList2;
                }
            }
            return upConsume.upconsume;
        }
        /// <summary>
        /// 是否可以升阶(配置表里没有则不可以升级)
        /// </summary>
        /// <returns></returns>
        public static bool CanPetUp(int bookId, int rarity)
        {
            Vector2Int key = new Vector2Int() { x = rarity, y = bookId };
            if (rarity >= GameDocument.Instance.PetViewManager.FindPetCfgByBookId(bookId).maxrarity)
                return false;
            if (manager.PetAdvanceConsume.ContainsKey(key))
            {
                return true;
            }
            if (rarity >= GameDocument.Instance.GameConfig.petadvancerarity[0] && rarity <= GameDocument.Instance.GameConfig.petadvancerarity[1])
            {
                Debug.LogError($"策划,该宠物的品质在进阶品质范围内，但在PetUpConsume配置未配置：宠物id为 :{bookId} 品质为:{rarity}，是否配错？");
            }
            return false;
        }
        /// <summary>
        /// 获得升级消耗
        /// </summary>
        /// <param name="petUptype">升级类型</param>
        /// <param name="number">升级宠物信息等级</param>
        public static PetUpConsume GetPetUpConsumeCfg(PetUpType petUptype, int number, int bookId = 0)
        {
            if (petUptype == PetUpType.rarity)
            {
                Vector2Int key = new Vector2Int() { x = number, y = bookId };
                if (manager.PetAdvanceConsume.ContainsKey(key))
                {
                    return manager.PetAdvanceConsume[key];
                }
                else
                {
                    if (bookId != 0)
                    {
                        int maxrarity = manager.FindPetCfgByBookId(bookId).maxrarity;
                        if (number < maxrarity)
                            Debug.LogError($"策划PetUpConsume配置： not find {petUptype}  bookId:{bookId} number;{number}");
                    }
                }
                return null;
            }
            List<PetUpConsume> petUpConsumes = null;
            PetUpConsume upConsume = null;
            if (manager.PetUpConfig.TryGetValue(petUptype, out petUpConsumes))
            {
                switch (petUptype)
                {
                    case PetUpType.rarity://升星要对应单独的宠物
                        upConsume = petUpConsumes.FirstOrDefault(s => s.uplvl == number && s.petcfgid == bookId);
                        break;
                    case PetUpType.level:
                        upConsume = petUpConsumes.FirstOrDefault(s => s.uplvl == number);
                        break;
                    case PetUpType.evolution:
                        upConsume = petUpConsumes.FirstOrDefault(s => s.uplvl == number);
                        break;
                }
            }
            List<List<int>> petUpConsume = null;
            if (upConsume != null)
            {
                petUpConsume = upConsume.upconsume;
            }
            else
            {
                Debug.Log("upConsume is null");
                upConsume = new PetUpConsume();
                upConsume.upconsume = petUpConsume;
                if (number < MaxRiarity)
                    Debug.LogError($"策划PetUpConsume配置： not find {petUptype}  bookId:{bookId} number;{number}");
            }
            return upConsume;
        }
        /// <summary>
        /// 检查是否能升级
        /// </summary>
        /// <returns></returns>
        public static bool CheckLevelUp(PetUpType petUptype, PetInfo petInfo)
        {
            List<List<int>> upconsumes = GetPetUpConsume(petUptype, petInfo);
            bool enough = true;
            if (upconsumes != null)
            {
                foreach (List<int> upconsume in upconsumes)
                {
                    if (!ResUtil.TryUseResNotShowTip(upconsume))
                    {
                        enough = false;
                        return enough;
                    }
                }
            }
            return enough;
        }
        /// <summary>
        /// 检查是否能升级
        /// </summary>
        /// <returns></returns>
        public static bool CheckLevelUp(PetUpType petUptype, int number, int id = 0)
        {
            List<List<int>> upconsumes = GetPetUpConsumeCfg(petUptype, number, id).upconsume;
            bool enough = true;
            if (upconsumes != null)
            {
                foreach (List<int> upconsume in upconsumes)
                {
                    if (!ResUtil.EnoughRes(upconsume))
                    {
                        enough = false;
                        return enough;
                    }
                }
            }
            return enough;
        }


        ///// <summary>
        ///// 根据服务器获得属性
        ///// </summary>
        ///// <param name="pet"></param>
        ///// <returns></returns>
        //public static Dictionary<int, int> GetSelfPetPropety(this Pet pet)
        //{
        //    Dictionary<int, int> properties = new Dictionary<int, int>();
        //    foreach (var it in pet.PetProperty.Property)
        //    {
        //        if (!properties.ContainsKey(it.PropertyType))
        //        {
        //            properties[it.PropertyType] = it.PropertyValue;
        //        }
        //    }
        //    return properties;
        //}

        public static int GetRuneFightAdd(this List<Rune> runes)
        {
            Dictionary<int, int> suitCounts = new Dictionary<int, int>();

            Dictionary<int, int> suitAdd = new Dictionary<int, int>();
            foreach (Rune rune in runes)
            {
                PetRuneSuitProperties suitProperties = GameDocument.Instance.RuneManager.PetRuneSuitById(GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId).runesuit);
                if (!suitCounts.ContainsKey(suitProperties.suitid))
                {
                    suitCounts[suitProperties.suitid] = 0;
                }
                suitCounts[suitProperties.suitid]++;
            }

            foreach (var it in suitCounts)
            {
                PetRuneSuitProperties suitProperties = GameDocument.Instance.RuneManager.PetRuneSuitById(it.Key);
                foreach (var suit in suitProperties.fightadd) //类型 数值 套件数
                {
                    int count = suit[0];
                    if (it.Value >= count)
                    {//出现套装战力加成
                        if (!suitAdd.ContainsKey(suitProperties.suitid))
                        {
                            suitAdd[suitProperties.suitid] = 0;
                        }
                        suitAdd[suitProperties.suitid] = suit[1];
                    }
                }
            }
            int sumAdd = 0;
            foreach (var it in suitAdd)
            {
                sumAdd += it.Value;
            }
            return sumAdd;
        }
        /// <summary>
        /// 获得属性字符串
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string LoadPropertyStr(int type, long value)
        {
            string plusPropertyAddNumber;
            switch ((PetProperty)type)
            {
                case PetProperty.Attack:
                case PetProperty.Defensive:
                case PetProperty.Health:
                    plusPropertyAddNumber = $"{Mathf.FloorToInt(value.ToRealAttributeNumber()).ToKMString()}";
                    break;
                case PetProperty.Range:
                    plusPropertyAddNumber = GameDocument.Instance.StrLib[(int)value];
                    break;
                case PetProperty.Speed:
                    plusPropertyAddNumber = value.ToString();
                    break;
                default:
                    plusPropertyAddNumber = $"{((int)value).GetPrecentValue().ToFloat2Str()}%";
                    break;
            }
            return plusPropertyAddNumber;
        }
        /// <summary>
        /// 获得属性字符串（自动小数和整数）
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string LoadAutoPropertyStr(int type, int value)
        {
            string plusPropertyAddNumber;
            switch ((PetProperty)type)
            {
                case PetProperty.Attack:
                case PetProperty.Defensive:
                case PetProperty.Health:
                    plusPropertyAddNumber = $"{Mathf.FloorToInt(value.ToRealAttributeNumber()).ToKMString()}";
                    break;
                case PetProperty.Range:
                    plusPropertyAddNumber = GameDocument.Instance.StrLib[value];
                    break;
                case PetProperty.Speed:
                    plusPropertyAddNumber = value.ToString();
                    break;
                default:
                    plusPropertyAddNumber = $"{value.GetPrecentValue().ToAutoFloat2Str()}%";
                    break;
            }
            return plusPropertyAddNumber;
        }
        public static bool IsInTeam(this Pet pet)
        {
            return pet.PetTeamStatus > 0;
        }

        public static bool CanOneKeyLeaveLeave(this Pet pet)
        {
            return pet.PetTeamStatus == 0 && pet.PetLockStatus == 0 && pet.PetChangeStatus == 0;
        }

        public static bool CanOneKeyPetGemLeaveLeave(this PetGemInfo petGemInfo)
        {
            return petGemInfo.gem.GemLockStatus == 0 && string.IsNullOrEmpty(petGemInfo.gem.GemPet);
        }
        /// <summary>
        /// 是否能够转化,或者进阶
        /// </summary>
        /// <param name="pet"></param>
        /// <returns></returns>
        public static bool CanUse(this Pet pet)
        {
            return pet.PetLockStatus == 0 && pet.PetChangeStatus == 0;
        }
        public static List<PetInfo> ToPetInfoList(this List<PetCommonData> petDatas)
        {
            return petDatas.Select((it) => GameDocument.Instance.PetViewManager.FindPetInfoByIdx(it.insId)).ToList();
        }
        public static float GetProportionValue(this int value)
        {
            return value / PropertyUtil.PROPERTY_RATE2;
        }
        public static float GetProportionValue(this double value, bool isUseInt = false)
        {
            if (isUseInt)
                return (long)value / PropertyUtil.PROPERTY_RATE2;
            return (float)value / PropertyUtil.PROPERTY_RATE2;

        }
        /// <summary>
        ///  千分比转成了百分比（x%）
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static double GetKPrecentValue(this int number)
        {
            return number / (double)PropertyUtil.PROPERTY_PERSENT_RATE;
        }
        /// <summary>
        ///  万分比转成了百分比（x%）
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static double GetPrecentValue(this double number)
        {
            return number / PropertyUtil.PROPERTY_PERSENT_RATE1;
        }
        /// <summary>
        ///  万分比转成了百分比（x%）
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static double GetPrecentValue(this int number)
        {
            return (double)number / PropertyUtil.PROPERTY_PERSENT_RATE1;
        }
        /// <summary>
        /// 由实际的万分比获得比例的int值 表示百分之几 （如0.15 相当于15%）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int ToVirtulPrecentValue(this float value)
        {
            return (int)(value * PropertyUtil.PROPERTY_PERSENT_RATE1);
        }
        /// <summary>
        /// 由实际的万分比获得比例的int值 表示百分之几 （如0.15 相当于15%）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int ToVirtulPrecentValue(this double value)
        {
            return (int)(value * PropertyUtil.PROPERTY_PERSENT_RATE1);
        }
        /// <summary>
        /// 获得真实的属性值
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static long ToRealAttributeNumber(this long number)
        {
            return number / PropertyUtil.REAL_ATTRIBUTE_RATE;
        }
        /// <summary>
        /// 获得真实的属性值
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static int ToRealAttributeNumber(this int number)
        {
            return number / PropertyUtil.REAL_ATTRIBUTE_RATE;
        }
        /// <summary>
        /// 获得虚拟的属性值
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static int ToVirtualAttributeNumber(this float number)
        {
            return (int)(number * PropertyUtil.REAL_ATTRIBUTE_RATE);
        }
        /// <summary>
        /// 获得虚拟的属性值
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static int ToVirtualAttributeNumber(this double number)
        {
            return (int)(number * PropertyUtil.REAL_ATTRIBUTE_RATE);
        }
        /// <summary>
        /// 获得真实的战力值
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static long ToRealAbilityNumber(this long number)
        {
            return number / PropertyUtil.REAL_ABILITY_RATE;
        }
        /// <summary>
        /// 获得真实的战力值
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static long ToVirtualAbilityNumber(this long number)
        {
            return number * PropertyUtil.REAL_ABILITY_RATE;
        }
        #region 宠物碎片
        /// <summary>
        /// 获的碎片排序权重
        /// </summary>
        /// <returns></returns>
        public static long GetDebrisSortWeight(this PetDebrisInfo info)
        {
            long number = (info.petDebrisProto.Number >= info.petDebrisConfig.amount ? 1000000 : 0) + info.petDebrisConfig.debrisrarity * 100000 + info.petDebrisConfig.id;
            return number;
        }


        #endregion
        /// <summary>
        ///  表示通用品质的配置
        /// </summary>
        /// <param name="rarity"></param>
        /// <returns></returns>
        public static RarityConfig GetPetRarityCfg(this int rarity)
        {
            rarity = rarity.ClampRarity();
            return GameDocument.Instance.PetViewManager.RarityConfigDic[rarity];
        }
        /// <summary>
        /// 获得
        /// </summary>
        /// <param name="rarity"></param>
        /// <returns></returns>
        public static int ClampRarity(this int rarity)
        {
            if (rarity <= 0)
            {
                rarity = 1;
            }
            return Mathf.Min(GameDocument.Instance.PetViewManager.MaxRarity, rarity);
        }
        /// <summary>
        ///  表示职业为1的最大等级配置
        /// </summary>
        /// <param name="rarity"></param>
        /// <returns></returns>
        public static int GetPetMaxLvlByRarity(this int rarity)
        {
            if (rarity <= 0)
                rarity = 1;
            if (GameDocument.Instance.PetViewManager.RarityMaxLvlDic.ContainsKey(rarity))
            {
                return GameDocument.Instance.PetViewManager.RarityMaxLvlDic[rarity];
            }
            return 0;
        }
        /// <summary>
        /// 宠物是否能够满足条件
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="condtion"></param>
        /// <returns></returns>
        public static bool IsPetCondtion(this PetInfo petInfo, List<int> condtion)
        {
            return petInfo.IsPetCondtion(new RarityUpCondition(condtion));
        }
        /// <summary>
        /// 宠物是否能够满足条件
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="condtion"></param>
        /// <returns></returns>
        public static bool IsPetCondtion(this PetInfo petInfo, RarityUpCondition condtion)
        {
            int type = condtion.Type;
            if (type == (int)RarityUpConditionType.FixedPetId)//id指定宠物
            {
                int petBookId = condtion.P1;
                int rarity = condtion.P2;
                if (petInfo.Id == petBookId && petInfo.Rarity == rarity)
                {
                    return true;
                }
            }
            else if (type == (int)RarityUpConditionType.FixedRarity)
            {
                int rarity = condtion.P1;
                int petType = condtion.P3;
                if (petInfo.Rarity == rarity && petInfo.PetType == petType)
                {
                    return true;
                }
            }
            return false;
        }

        const string addStr = "+";
        /// <summary>
        /// 加入进化等级
        /// </summary>
        /// <param name="name"></param>
        /// <param name="evolveLv"></param>
        /// <returns></returns>
        public static string AddEvolveLvString(this string name, int evolveLv)
        {
            if (evolveLv > 0)
            {
                return name + addStr + evolveLv;
            }
            return name;
        }


        public static List<RewardView> OrderPetLeaveList(List<RewardView> inRewards)
        {
            return RewardViewSortTool.SortList(inRewards);
            //List<RewardView> sortList = new List<RewardView>();
            //inRewards.ForEach((s) => sortList.Add(s));

            //RewardView soulStone = sortList.FirstOrDefault(s => s.Type == RewardTypeEnum.RteItem && s.Id == (int)ItemIDEnum.SoulStone);//灵魂石
            //if (soulStone != null)
            //    sortList.Remove(soulStone);
            //var list = sortList.GroupBy((s) => s.Type).OrderByDescending((s) =>
            // {
            //     switch (s.Key)
            //     {
            //         case RewardTypeEnum.RteNull:
            //             break;
            //         case RewardTypeEnum.RteGold://3
            //             return 8;
            //         case RewardTypeEnum.RteDiamond:
            //             break;
            //         case RewardTypeEnum.RteItem:
            //             break;
            //         case RewardTypeEnum.RtePetFragment:
            //             break;
            //         case RewardTypeEnum.RteRune://4
            //             return 7;
            //         case RewardTypeEnum.RtePet://1   
            //             return 10;
            //         case RewardTypeEnum.RteAvatar:
            //             break;
            //         case RewardTypeEnum.RteVipexp:
            //             break;
            //         case RewardTypeEnum.RteExp:
            //             break;
            //         case RewardTypeEnum.RteCoupon:
            //             break;
            //         //case RewardTypeEnum.RteMistIntegral:
            //         //    break;
            //         case RewardTypeEnum.RteAvatarBorder:
            //             break;
            //         case RewardTypeEnum.RteVoidStone:
            //             break;
            //         case RewardTypeEnum.RteTheWarItem:
            //             break;
            //         case RewardTypeEnum.RteGem://2
            //             return 9;
            //     }
            //     return 0;
            // }).ToList();
            //sortList.Clear();
            //int soulIndex = 0;
            //foreach (var it in list)
            //{
            //    sortList.AddRange(it.OrderByDescending((s) => s.Id));
            //    if (soulStone != null)
            //    {
            //        if (it.Key == RewardTypeEnum.RtePet || it.Key == RewardTypeEnum.RteGem)//灵魂石插在宠物或者宝石后面
            //        {
            //            soulIndex = sortList.Count;
            //        }
            //    }
            //}
            //if (soulStone != null)
            //    sortList.Insert(soulIndex, soulStone);
            //return sortList;
        }

        /// <summary>
        /// 获得神器属性
        /// </summary>
        /// <param name="additionKeys"></param>
        /// <param name="additionValues"></param>
        /// <returns></returns>
        public static List<Vector2Int> GetArtifactPropertys(RepeatedField<int> additionKeys, RepeatedField<int> additionValues)
        {
            if (additionKeys == null)
                return null;
            List<Vector2Int> addtions = new List<Vector2Int>();
            for (int i = 0; i < additionKeys.count; i++)
            {
                addtions.Add(new Vector2Int() { x = additionKeys[i], y = additionValues[i] });
            }
            return addtions;
        }
        /// <summary>
        /// 获得神器属性
        /// </summary>
        /// <param name="additionKeys"></param>
        /// <param name="additionValues"></param>
        /// <returns></returns>
        public static List<Vector2Int> GetArtifactVector2Int(this List<ArtifactProperty> artifactProperties)
        {
            List<Vector2Int> addtions = new List<Vector2Int>();
            for (int i = 0; i < artifactProperties.Count; i++)
            {
                addtions.Add(new Vector2Int() { x = artifactProperties[i].PropertyType, y = artifactProperties[i].PropertyValue });
            }
            return addtions;
        }

        public static PetCoreConfig GetPetCoreConfig(this int petCore)
        {
            if (GameDocument.Instance.PetMapManager.TryGetPetCoreConfig(petCore, out var config))
            {
                return config;
            }
            return null;
        }

        public static bool CanDiscardPet(int petCount)
        {
            return GameDocument.Instance.PetViewManager.PetDataInfoDic.Count - petCount >= GameDocument.Instance.PrepareWarManager.UnlockPosition;
        }
        public static bool IsPetCore(this PetBaseProperties cfg)
        {
            return cfg.petcore.IsPetCore();
        }
        public static bool IsPetCore(this PetFragmentConfig cfg)
        {
            return cfg.petcore.IsPetCore();
        }

        public static bool IsPetCore(this int petCore)
        {
            return petCore == GameDocument.Instance.GameConfig.bestpetcoretype;
        }
        public static int GetPetGemCfgIdByInsId(string gemId)
        {
            if (GameDocument.Instance.PetGemManager.PetGemInfoDic.ContainsKey(gemId))
            {
                var gem = GameDocument.Instance.PetGemManager.PetGemInfoDic[gemId];
                return gem.ConfigID;
            }
            return 0;
        }
        public static int GetPetGemCfgId(this Pet pet)
        {
            return GetPetGemCfgIdByInsId(pet.GemId);
        }

        #region 觉醒

        /// <summary>
        /// 通过类型获得对应属性值
        /// </summary>
        /// <param name="pet"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static int GetAwakeNumberByType(this Pet pet, int type)
        {
            PetAwake awake = pet.Awake.FirstOrDefault((s) => s.Type == type);
            if (awake == null)
            {
                awake = new PetAwake();
                awake.Type = type;
                return 0;
            }
            return awake.PropertyAddition;
        }
        ///// <summary>
        ///// 获取觉醒属性
        ///// </summary>
        ///// <param name="petbookId"></param>
        ///// <param name="upLevel"></param>
        ///// <returns></returns>
        //public static Dictionary<int, int> GetPetAwakeUpProperties(int petbookId, Dictionary<int, int> upLvs)
        //{
        //    PetAwakenConfig data;
        //    Dictionary<int, int> petUpPropertie = new Dictionary<int, int>();

        //    if (upLvs != null && upLvs.Count > 0)
        //    {
        //        foreach (var upLvl in upLvs)
        //        {
        //            data = ETHotfix.GameDocument.Instance.PetViewManager.GetAwakeCfgByBookId(upLvl.Key, upLvl.Value, petbookId);
        //            if (data != null)
        //            {
        //                foreach (var it in data.properties)
        //                {
        //                    if (!petUpPropertie.ContainsKey(it[0]))
        //                    {
        //                        petUpPropertie.Add(it[0], 0);
        //                    }
        //                    petUpPropertie[it[0]] += it[1];

        //                }
        //            }
        //        }
        //        int totalUpLvl = GetTotalUpLvl(upLvs);
        //        data = ETHotfix.GameDocument.Instance.PetViewManager.GetAwakeCfgByBookId((int)PetProperty.AllMainProp, totalUpLvl, petbookId);
        //        if (data != null)
        //        {
        //            foreach (var it in data.properties)
        //            {
        //                if (!petUpPropertie.ContainsKey(it[0]))
        //                {
        //                    petUpPropertie.Add(it[0], 0);
        //                }
        //                petUpPropertie[it[0]] += it[1];
        //            }
        //        }

        //    }
        //    return petUpPropertie;
        //}
        public static int GetTotalUpLvl(Dictionary<int, int> upLvs)
        {
            int i = 0;
            int min = 0;
            foreach (var it in upLvs)
            {
                if (i == 0)
                {
                    min = it.Value;
                }
                else
                {
                    if (it.Value < min)
                    {
                        min = it.Value;
                    }
                }
                i++;
            }
            return min;
        }

        public static int GetPetAwakeLvl(this Pet pet, int type)
        {
            var petawke = pet.Awake.FirstOrDefault((it) => it.Type == type);
            return petawke == null ? 0 : petawke.Level;
        }
        public static bool CanAwakUp(int petLvl, int upLvl, int awakeType, int awakeLvl, int curExp, int propertyModel, List<ItemPetAwakeExpConfig> configs)
        {
            var config = manager.PetAwakenLogic.GetAwakeCfg(awakeType, awakeLvl, propertyModel);
            if (config.petlvl > petLvl)
                return false;//宠物等级不够觉醒
            if (config.needexp == 0)//已达最大等级不能升级
                return false;
            if (awakeLvl > upLvl)//不能大于突破等级
                return false;
            int itemExp = 0;
            for (int i = 0; i < configs.Count; i++)
            {
                var it = configs[i];
                int itemId = it.itemid;
                long bagItemCount = GameDocument.Instance.BagManager.GetItemNumber(itemId);
                int needExp = config.needexp - curExp - itemExp;
                int needMaxCount = Mathf.CeilToInt((float)needExp / it.exp);//向上取整，获得最大需要物品的数量
                int needItemCount = (int)Mathf.Min(bagItemCount, needMaxCount);
                itemExp += it.exp * needItemCount;

                if (config.needexp <= (itemExp + curExp))
                {//找到合适的可以升一级了
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}