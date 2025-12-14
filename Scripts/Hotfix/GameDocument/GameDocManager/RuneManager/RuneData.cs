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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class PetRuneInfo : ICommonLevel, IBlessLvl
    {
        public Rune rune { get; private set; }
        public PetRuneProperties petRuneConfig;
        public PetRuneSuitProperties petRuneSuitConfig;
        public PetRuneInfo(Rune runes)
        {
            petRuneConfig = GameDocument.Instance.RuneManager.PetRuneBaseFindId(runes.RuneBookId);
            petRuneSuitConfig = GameDocument.Instance.RuneManager.PetRuneSuitById(petRuneConfig.runesuit);
            rune = runes;
            if (runes == null)
            {
                rune = new Rune();
                rune.RuneLvl = 1;
            }
        }
        public PetRuneInfo(int id)
        {
            petRuneConfig = GameDocument.Instance.RuneManager.PetRuneBaseFindId(id);
            petRuneSuitConfig = GameDocument.Instance.RuneManager.PetRuneSuitById(petRuneConfig.runesuit);
            rune = new Rune();
            rune.RuneLvl = 1;
        }
        /// <summary>
        /// 更新符文
        /// </summary>
        /// <param name="rune"></param>
        public void UpdateRune(Rune rune)
        {
            this.rune = rune;
        }
        public int ID => petRuneConfig.runeid;

        public int Level => rune.RuneLvl;

        public int BlessLvl => rune.GetRuneBlessLvl();
    }
    /// <summary>
    /// 符文的额外属性数据
    /// </summary>
    public struct RuneExPropertyData
    {
        public int lvl;
        public int runeId;
        public int propertyType;
        public int propertyValue;
        // 强化次数
        public int upTimes;
        //评级等级
        public int blessLvl;
        public int maxNumber;
        public int minNumber;
        public bool isLock;
        public RuneExPropertyData(Rune rune, int index)
        {
            var property = rune.RuneExProperty.Property[index];
            lvl = rune.RuneLvl;
            propertyType = property.PropertyType;
            propertyValue = property.PropertyValue;
            runeId = rune.RuneBookId;
            upTimes = property.UpTimes;
            blessLvl = 0;
            if (rune.BlessRating != null && rune.BlessRating.ItemLv != null && rune.BlessRating.ItemLv.count > index)
                blessLvl = rune.BlessRating.ItemLv[index];
            minNumber = 0;
            maxNumber = 0;
            if (blessLvl <= 0)
            {
                var petRuneExp = GameDocument.Instance.RuneManager.GetPetRuneExpCfgByRun(runeId, lvl).exbaseproperties;
                int itemIndex = petRuneExp.FindIndexEx((it) => it[0] == property.PropertyType);
                if (itemIndex >= 0)
                {
                    minNumber = petRuneExp[itemIndex][2];
                    maxNumber = petRuneExp[itemIndex][3];
                }
                else
                {
                    minNumber = 0;
                    maxNumber = 0;
                }
            }
            else
            {
                var petRuneConfig = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId);
                var cfg = GameDocument.Instance.RuneManager.GetPetRuneBlessPropertyCfg(petRuneConfig.runerarity);
                if (cfg != null)
                {
                    var item = cfg.showproertyrange.FirstOrDefault((s) => s[0] == property.PropertyType);
                    if (item != null)
                    {
                        minNumber = item[1];
                        maxNumber = item[2];
                    }

                }
            }
            isLock = false;
        }
    }
    /// <summary>
    /// 符文基础属性
    /// </summary>
    public struct RuneBasePropertyData
    {
        public int lvl;
        public int runeId;
        public int propertyType;
        public int propertyValue;
        // 强化次数
        public int upTimes;
        /// <summary>
        /// 评级加成
        /// </summary>
        public int blessAddition;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="index"></param>
        /// <param name="permillageAddition">属性千分比加成</param>
        public RuneBasePropertyData(Rune rune, int index, int permillageAddition)
        {
            var property = rune.RuneBaseProperty.Property[index];
            lvl = rune.RuneLvl;
            propertyType = property.PropertyType;
            propertyValue = property.PropertyValue;
            runeId = rune.RuneBookId;
            upTimes = property.UpTimes;
            blessAddition = 0;
            blessAddition = (int)(propertyValue * ((permillageAddition / PropertyUtil.PROPERTY_RATE) - 1));
        }
    }
    /// <summary>
    /// 符文祝福升级信息
    /// </summary>
    public class RuneBlessUpData
    {
        /// <summary>
        /// 升级前的祝福等级
        /// </summary>
        public int OldBlessLvl;
        /// <summary>
        /// 升级的各个评级 key 为属性索引
        /// </summary>
        public Dictionary<int, int> BlessRating = new Dictionary<int, int>();
    }

    public class RuneRarityUp
    {
        public int RuneId;
        /// <summary>
        /// 升级后的符文id
        /// </summary>
        public int TargetRuneId;
        public List<List<int>> Consumes;
        public int RuneKind;
        public int Rarity;
        public bool CanMake => Consumes != null && TargetRuneId != 0;
    }
}