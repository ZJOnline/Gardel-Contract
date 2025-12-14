using ETHotfix.Proto;
using Excel;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 宠物基础属性计算器 包含基础属性，品质，以及等级带来的成长
    /// </summary>
    public class PetBaseCalculator : IPropertyCalculator
    {
        private static PetBaseCalculator ins;
        public static PetBaseCalculator Ins
        {
            get
            {
                if (ins == null)
                {
                    ins = new PetBaseCalculator();
                }
                return ins;
            }
        }
        int id;
        int petLevel;
        int petRarity;
        bool isMonster;
        Dictionary<int, double> propertys = new Dictionary<int, double>();
        Dictionary<int, int> m_petBasePropertie = new Dictionary<int, int>();
        public Dictionary<int, double> Propertys
        {
            get
            {
                return propertys;
            }
        }
        public void SetData(int cfgId, int level, int rarity, bool isMonster)
        {
            id = cfgId;
            petLevel = level;
            petRarity = rarity;
            this.isMonster = isMonster;

            PropertyTool.RestAsAllPropertys(propertys);
            PropertyTool.RestAsAllPropertys(m_petBasePropertie);

            if (id == 0)
            {
                Debug.LogError("计算器请先赋值id level petRarity isMonster");
                return;
            }

            Dictionary<int, int> petBasePropertie = m_petBasePropertie;

            PetBaseProperties config = null;
            if (isMonster)//如果为怪物 则读取怪物配置
            {
                var monsterCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterConfig>()["id"][id];
                petBasePropertie = PropertyUtil.GetPetBaseProperties(id);
                config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(monsterCfg.petcfgid);
            }
            else//如果为宠物 则读取宠物配置
            {
                config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(id);
                foreach (var it in config.petproperties)
                {
                    petBasePropertie[it[0]] = it[1];
                }
            }
            int propertymodel = config.propertymodel;
            var petrarityCfg = GameDocument.Instance.PetViewManager.GetPetRarityCfgByRarityAndPetClass(petRarity, config.propertymodel);
            ///品质加的固定属性
            List<List<int>> fixproperties = isMonster ? petrarityCfg.monsterfixproperties : petrarityCfg.petfixproperties;
            int factor = isMonster ? petrarityCfg.monsterfactor : petrarityCfg.petfactor;
            double value = 0;

            //攻防血成长属性
            foreach (var it in petBasePropertie)
            {
                int key = it.Key;
                if (it.Key <= (int)PetProperty.Health)
                {
                    value =(int)PropertyUtil.PetAddADHRateData(it.Value, petLevel, factor, propertymodel, key, isMonster);//攻防血加成
                }
                else
                {
                    value = it.Value;
                }
                propertys[key] = value;
            }

            if (!isMonster)//怪物不算其它属性战力加成
            {
                List<List<int>> otherGroupFactors = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.PetOtherGroupFactorByLvl(petLevel, propertymodel);
                //其他成长属性
                if (otherGroupFactors != null)
                {
                    foreach (var it in otherGroupFactors)
                    {
                        if (!propertys.ContainsKey(it[0]))
                        {
                            propertys[it[0]] = 0;
                        }
                        propertys[it[0]] += it[1];
                    }
                }
                else
                {
                    Debug.LogError($"PetLvlGroupUpConfig配置有点问题：未找到 lvl:{petLevel},model:{propertymodel}");
                }
            }
            else
            {
                List<List<int>> otherGroupFactors = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.MonsterOtherGroupFactorByLvl(petLevel, propertymodel);
                //其他成长属性
                if (otherGroupFactors != null)
                {
                    foreach (var it in otherGroupFactors)
                    {
                        if (!propertys.ContainsKey(it[0]))
                        {
                            propertys[it[0]] = 0;
                        }
                        propertys[it[0]] += it[1];
                    }
                }
                else
                {
                    Debug.LogError($"PetLvlGroupUpConfig配置有点问题：未找到 lvl:{petLevel},model:{propertymodel}");
                }
            }
            //品质固定属性
            foreach (var list in fixproperties)
            {
                int proId = list[0];
                int proValue = list[1];
                if (propertys.ContainsKey(proId))
                {
                    propertys[proId] += proValue;
                }
                else
                {
                    propertys[proId] = proValue;
                }
            }
        }
    }
}
