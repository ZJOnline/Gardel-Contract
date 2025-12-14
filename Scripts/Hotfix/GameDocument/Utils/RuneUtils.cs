using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.PetUtils
{
    public static class RuneUtils
    {

        const string runeCopyFromat = "({0}){1}";
        /// <summary>
        /// 祝福评级  A级评级（+100%）
        /// </summary>

        public const string runeBlessRatingFormat = "{0}(+{1}%)";

        /// <summary>
        /// 获得符文属性加成以及
        /// </summary>
        /// <param name="runes"></param>
        /// <param name="pet"></param>
        /// <returns></returns>
        public static Dictionary<int, int> GetRuneAddition(this List<Rune> runes, Pet pet)
        {
            //加成后的总属性
            Dictionary<int, double> runePropeties = PropertyTool.GetSumPropety(runes, pet, PetTools.GetPetGemCfgIdByInsId(pet.GemId), true, true);
            //宠物不含符文的属性
            Dictionary<int, double> petBasePropety = PropertyTool.GetPetPropertyWithOutRune(pet);
            Dictionary<int, int> deviationPropeties = new Dictionary<int, int>();
            foreach (var it in petBasePropety)
            {
                if (!deviationPropeties.ContainsKey(it.Key))
                {
                    deviationPropeties[it.Key] = 0;
                }
                double baseValue = petBasePropety[it.Key];
                double sumValue = runePropeties[it.Key];
                if ((PetProperty)it.Key <= PetProperty.Health)
                {
                    baseValue = baseValue.ToVirtualAttributeNumber();
                    sumValue = sumValue.ToVirtualAttributeNumber();
                }
                else if ((PetProperty)it.Key <= PetProperty.Miss)
                {
                    //baseValue = baseValue.ToVirtulPrecentValue();
                    //sumValue = sumValue.ToVirtulPrecentValue();
                }
                deviationPropeties[it.Key] = (int)sumValue - (int)baseValue;
            }
            return deviationPropeties;
        }

        /// <summary>
        /// 符文1减去符文2的差值
        /// </summary>
        /// <param name="rune1"></param>
        /// <param name="rune2"></param>
        public static Dictionary<int, int> RuneSubtraction(Rune rune1, Rune rune2)
        {
            Dictionary<int, double> rune1Propertys = SingleRuneCalculator.GetRuneProperty(rune1, null, true);
            Dictionary<int, double> rune2Propertys = SingleRuneCalculator.GetRuneProperty(rune2, null, true);
            Dictionary<int, int> properties = new Dictionary<int, int>();
            foreach (var it in PetTools.RunePropertys)
            {
                int rune1Value = rune1Propertys.ContainsKey((int)it) ? (int)rune1Propertys[(int)it] : 0;
                int rune2Value = rune2Propertys.ContainsKey((int)it) ? (int)rune2Propertys[(int)it] : 0;
                properties.Add((int)it, rune1Value - rune2Value);
            }
            return properties;
        }

        /// <summary>
        /// 获得新符文所加的属性的索引
        /// </summary>
        /// <param name="old"></param>
        /// <param name="newRune"></param>
        /// <returns></returns>
        public static List<int> GetIndexAdd(this Rune old, Rune newRune)
        {
            if (newRune.RuneExProperty == null || newRune.RuneExProperty.Property.count == 0)
            {
                return null;
            }
            List<int> indexs = null;
            for (int i = 0; i < newRune.RuneExProperty.Property.Count; i++)
            {
                if (old.RuneExProperty == null || old.RuneExProperty.Property.count <= i)
                {
                    if (indexs == null)
                    {
                        indexs = new List<int>();
                    }
                    indexs.Add(i);
                    continue;
                }
                if (old.RuneExProperty.Property[i].UpTimes < newRune.RuneExProperty.Property[i].UpTimes)
                {
                    if (indexs == null)
                    {
                        indexs = new List<int>();
                    }
                    indexs.Add(i);
                }
            }
            return indexs;
        }
        /// <summary>
        /// 获得符文的显示等级
        /// </summary>
        /// <param name="id"></param>
        /// <param name="lvl"></param>
        /// <returns></returns>
        public static int GetRuneViewLvl(int id, int lvl)
        {
            int maxNewProLvl = GameDocument.Instance.RuneManager.GetRuneMinAdvanceLvl(id);
            int showLvl = lvl;
            if (lvl >= maxNewProLvl)
            {
                showLvl = lvl - maxNewProLvl;
            }
            return showLvl;
        }
        public static string GetRuneViewLvl(this Rune rune)
        {
            int lvl = rune.RuneLvl;
            int maxNewProLvl = GameDocument.Instance.RuneManager.GetRuneMinAdvanceLvl(rune.RuneBookId);
            int showLvl = lvl;
            //if (lvl > maxNewProLvl)//屏蔽强化和突破的区分
            //{
            //    return CommonTools.GetLvlString(showLvl).SetColorByForamt(ColorStringUtil.blueForamt);
            //}
            return CommonTools.GetLvlString(showLvl).SetColorByForamt(ColorStringUtil.whiteForamt);
        }
        /// <summary>
        /// 符文是不是已经突破
        /// </summary>
        /// <returns></returns>
        public static bool HasBreakthrough(this Rune rune)
        {
            int maxNewProLvl = GameDocument.Instance.RuneManager.GetRuneMinAdvanceLvl(rune.RuneBookId);
            return rune.RuneLvl >= maxNewProLvl;
        }

        /// <summary>
        /// 是否可以祝福
        /// </summary>
        /// <param name="runeRarity"></param>
        /// <param name="runeLvl"></param>
        /// <returns></returns>
        public static bool CanRuneBless(int runeRarity, int runeLvl)
        {
            return runeLvl >= GameDocument.Instance.RuneManager.GetRuneMaxLvl(runeRarity) && GameDocument.Instance.RuneManager.PetRuneBlessPropertyDic.ContainsKey(runeRarity);
        }
        public static bool CanBlessUp(this Rune rune)
        {
            var cfg = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId);
            if (cfg == null)
                return false;
            int runeRarity = cfg.runerarity;
            return CanRuneBless(runeRarity, rune.RuneLvl);
        }
        /// <summary>
        /// 获得强化字符串 升级，祝福 
        /// </summary>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static string GetRuneintensifyStr(this Rune rune)
        {
            if (rune.CanBlessUp())
            {
                return GameDocument.Instance.StrLib[8879];
            }
            else if (!rune.HasBreakthrough())
            {
                return GameDocument.Instance.StrLib[1094];
            }
            else
            {
                return GameDocument.Instance.StrLib[1094];
            }
        }
        /// <summary>
        /// 升級字符串 等級
        /// </summary>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static string GetRuneLvlUpStr(this Rune rune)
        {
            if (rune.HasBreakthrough())
            {
                return GameDocument.Instance.StrLib[1096];
            }
            else
            {
                return GameDocument.Instance.StrLib[1097];
            }
        }
        /// <summary>
        /// 是否已达最大评级
        /// </summary>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static bool IsMaxBless(this Rune rune)
        {
            var cfg = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId);
            if (GameDocument.Instance.RuneManager.PetRuneBlessPropertyDic.ContainsKey(cfg.runerarity))
            {
                var list2 = GameDocument.Instance.RuneManager.PetRuneBlessPropertyDic[cfg.runerarity].finalproperty;
                bool isMax = true;
                foreach (var item in rune.RuneExProperty.Property)
                {
                    var findIt = list2.FirstOrDefault((s) => s[0] == item.PropertyType && s[1] <= item.PropertyValue);
                    if (findIt == null)
                    {
                        isMax = false;
                        break;
                    }
                }
                return isMax;
            }
            else
            {
                Debug.LogError("该符文不能祝福，应该先判断是否能祝福");
            }
            return false;
        }
        public static Rune CopyRune(this Rune rune)
        {
            Rune cacheRune = new Rune();
            rune.CopyToOtherRune(cacheRune);
            return cacheRune;
        }
        //TODO:Rune类字段发生变化时需要做修改，目前字段为9个
        /// <summary>
        /// 将符文拷贝到其他符文(！！！该方法，需要协议rune类更改时,需要做相应的修改)
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="otherRune"></param>
        public static void CopyToOtherRune(this Rune rune, Rune otherRune)
        {
            otherRune.Id = rune.Id;
            otherRune.RuneBaseProperty = rune.RuneBaseProperty;
            otherRune.RuneBookId = rune.RuneBookId;
            otherRune.RuneExp = rune.RuneExp;
            otherRune.RuneExProperty = rune.RuneExProperty;
            otherRune.RuneLvl = rune.RuneLvl;
            otherRune.RunePet = rune.RunePet;
            otherRune.RuneLockStatus = rune.RuneLockStatus;
            otherRune.BlessRating = rune.BlessRating;
        }
        public static int GetRuneBlessLvl(this Rune rune)
        {
            return rune.BlessRating != null ? rune.BlessRating.TotalLv : 0;
        }



        public static void ShowRuneIntesify(Rune runeInfo)
        {
            if (runeInfo.HasBreakthrough())
            {
                if (runeInfo.RuneLvl >= GetRuneMaxLvl(runeInfo.RuneBookId))
                {
                    if (runeInfo.CanBlessUp())
                    {
                        if (runeInfo.IsMaxBless())
                        {
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[8887]);
                        }
                        else
                        {
                            GameDocument.Instance.UIManager.ShowUI<RuneBlessLvlUpView>().InitRuneInfo(runeInfo);
                        }
                    }
                    else
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1034]);
                    }
                }
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<RuneIntensifyView>().InitRuneInfo(runeInfo);
                }
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<LowRuneIntensifyView>().InitRuneInfo(runeInfo);
            }
        }
        /// <summary>
        /// {0}级评级 示例：S级评价
        /// </summary>
        /// <returns></returns>
        public static string GetBlessRating(this Rune rune)
        {
            int blessLvl = rune.GetRuneBlessLvl();
            if (blessLvl > 0)
            {
                string lvlString = rune.GetBlessLvlString();
                if (!string.IsNullOrEmpty(lvlString))
                {
                    return string.Format(GameDocument.Instance.StrLib[8880], lvlString);
                }
            }
            return string.Empty;
        }
        /// <summary>
        /// 示例：S A B C
        /// </summary>
        /// <returns></returns>
        public static string GetBlessLvlString(this Rune rune)
        {
            int blessLvl = rune.GetRuneBlessLvl();
            if (blessLvl > 0)
            {
                var blessCfg = GameDocument.Instance.RuneManager.GetPetRuneBlessCfg(blessLvl);
                if (blessCfg != null)
                {
                    return GameDocument.Instance.StrLib[blessCfg.tag];
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// 获得符文名字的拷贝字符串
        /// </summary>
        /// <returns></returns>
        public static string GetRuneNameCopyStr(this Rune runeInfo)
        {
            //if (runeInfo.GetRuneBlessLvl() > 0)
            //{
            //    return string.Format(runeCopyFromat, runeInfo.GetBlessLvlString(), GameDocument.Instance.StrLib[GameDocument.Instance.RuneManager.PetRuneBaseFindId(runeInfo.RuneBookId).runename]);
            //}
            //else
            {
                return GameDocument.Instance.StrLib[GameDocument.Instance.RuneManager.PetRuneBaseFindId(runeInfo.RuneBookId).runename];
            }
        }
        /// <summary>
        /// 获得符文祝福基础属性千分比加成，总属性等于该值与基础属性相乘处于1000。 为1000时表示没有加成
        /// </summary>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static int GetBlessBasePermillageAddition(this Rune rune)
        {
            int blessAddition = 1000;
            var blessLvl = rune.GetRuneBlessLvl();
            if (blessLvl > 0)
            {
                var petRuneConfig = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId);
                var cfg = GameDocument.Instance.RuneManager.GetPetRuneBlessRatingCfg(petRuneConfig.runerarity, blessLvl);
                if (cfg != null)
                {
                    blessAddition = cfg.offerproperty;
                }
            }
            return blessAddition;
        }
        /// <summary>
        /// 获得评级字符串（A级评级（+100%））
        /// </summary>
        /// <param name="rune"></param>
        /// <returns></returns>
        public static string GetTotalBlessRatingTip(this Rune rune)
        {
            string tip = null;
            string str = rune.GetBlessRating();
            int baseAddtion = rune.GetBlessBasePermillageAddition();
            if (!string.IsNullOrEmpty(str))
            {
                tip = string.Format(RuneUtils.runeBlessRatingFormat, str, (baseAddtion - PropertyUtil.PROPERTY_RATE) / PropertyUtil.PROPERTY_PERSENT_RATE);
            }
            return tip;
        }
        const string runeLvlForamt = "{0}/{1}";
        public static string GetRuneLvlStrWithMax(this Rune rune)
        {
            return GetRuneLvlStrWithMax(rune.RuneBookId, rune.RuneLvl);
        }
        public static string GetRuneLvlStrWithMax(int id, int lvl)
        {
            return string.Format(runeLvlForamt, lvl, GetRuneMaxLvl(id));
        }
        public static int GetRuneMaxLvl(int id)
        {
            int rarity = GameDocument.Instance.RuneManager.PetRuneBaseFindId(id).runerarity;
            return GameDocument.Instance.RuneManager.GetRuneMaxLvl(rarity);
        }
        public static bool IsEquipRune(string petId)
        {
            return GameDocument.Instance.RuneManager.PetRuneEquipDic.ContainsKey(petId) && GameDocument.Instance.RuneManager.PetRuneEquipDic[petId].Count > 0;
        }
    }
}