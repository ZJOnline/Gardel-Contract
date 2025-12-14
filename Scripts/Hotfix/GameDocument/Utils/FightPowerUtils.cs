using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using ETHotfix.PetUtils;
using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    public interface IEnemyFightPowerManger
    {
        ETHotfix.Proto.BattleSubTypeEnum BattleType { get; }
        /// <summary>
        /// 敌方战力是否来自服务器,需要发送SC_PreWarInfo
        /// </summary>
        bool IsMonseterPowerFromSever { get; }
        /// <summary>
        /// IsMoseterPowerFormFunctionBlock为false时需要调用
        /// </summary>
        /// <param name="BattleType"></param>
        /// <param name="parmers"></param>
        /// <returns>x:buffid y:buff层数</returns>
        List<Vector2Int> GetMonsterBuffs(params string[] parmers);
    }
    public interface ISelfFightPowerManger
    {
        ETHotfix.Proto.BattleSubTypeEnum BattleType { get; }

        /// <summary>
        /// 己方buff
        /// </summary>
        /// <param name="BattleType"></param>
        /// <param name="parmers"></param>
        /// <returns>x:buffid y:buff层数</returns>
        List<Vector2Int> GetSelfBuffs(params string[] parmers);
    }


    /// <summary>
    /// 战力工具类
    /// </summary>
    public static class FightPowerUtils
    {
        static List<Vector2Int> tempBuffList = new List<Vector2Int>();
        #region 基础战力公式
        const double p1 = 1d;
        const double p2 = 2.5d;
        const double p3 = 0.14d;
        const double const1 = -24600d;
        const double p4 = 0.125d;
        /// <summary>
        /// 通过属性算单个宠物的，战力基础公式
        /// </summary>
        /// <param name="attackValue"></param>
        /// <param name="defenseValue"></param>
        /// <param name="hpValue"></param>
        /// <param name="miss"></param>
        /// <param name="hit"></param>
        /// <param name="criticalRateValue"></param>
        /// <param name="critRateResistance"></param>
        /// <param name="criticalValue"></param>
        /// <param name="critDamageResistance"></param>
        /// <param name="constNumber"></param>
        /// <param name="petLvl"></param>
        /// <returns></returns>
        private static double GetFightByProp(double attackValue, double defenseValue, double hpValue, double miss, double hit, double criticalRateValue, double critRateResistance, double criticalValue, double critDamageResistance, double constNumber, int petLvl)
        {
            // 战力 =（攻击 + 防御 * 2.5 + 生命 * 0.14）+（闪避值 + 命中值 + 暴击值 + 免暴值 + 爆伤值 + 抗爆值 - 24600）*0.125 * 宠物等级 
            double s = ((((long)attackValue) * p1 + ((long)defenseValue) * p2 + ((long)hpValue) * p3) + (miss + hit + criticalRateValue + critRateResistance + criticalValue + critDamageResistance + constNumber) * p4 * petLvl);
            //CommonTools.ShowFightNumberLog("(miss + hit + criticalRateValue + critRateResistance + criticalValue + critDamageResistance + constNumber)=>" + (miss + hit + criticalRateValue + critRateResistance + criticalValue + critDamageResistance + constNumber));
            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"(攻击力({(long)attackValue}) *{p1}+ 防御力({(long)defenseValue}) *{p2} + 生命({(long)hpValue})*{p3})+( 闪避值({miss})+命中值({hit})+暴击值({criticalRateValue})+免暴值({critRateResistance})+ 爆伤值({criticalValue})+ 抗爆值({critDamageResistance})-24600)*{p4}*玩家等级（{petLvl}）= {s}");

            return s;
        }
        /// <summary>
        ///  战斗力计算公式 羁绊加成之和(只是多个宠物加成时才算) 这里没有加入羁绊加成 只能表示单个战力
        /// </summary>       
        /// <param name="attackValue">攻击</param>
        /// <param name="defenseValue">防御</param>
        /// <param name="hpValue">生命</param>
        /// <param name="criticalRateValue">暴击几率</param>
        /// <param name="criticalValue">暴击伤害</param>
        /// <param name="additions">属性加成</param>
        /// <param name="miss">属性闪避</param>
        /// <param name="hit">属性命中</param>
        /// <param name="critRateResistance">抗暴击</param>
        /// <param name="critDamageResistance">抗爆伤</param>
        /// <param name="constNumber">一个固定加数</param>
        /// <param name="petLvl">等级</param>
        /// <param name="additonDic">属性加成</param>
        /// <param name="extraFightNumber">附加固定战力</param>
        /// <param name="extraLvlFightNumber">附加等级固定战力</param>
        /// <returns></returns>
        public static long GetFightingValue(double attackValue, double defenseValue, double hpValue,
     double criticalRateValue, double criticalValue, double miss, double hit, double critRateResistance, double critDamageResistance, double constNumber, int petLvl, Dictionary<int, int> additonDic = null, long extraFightNumber = 0, int extraLvlFightNumber = 0, bool isMonster = false)
        {
            CommonTools.ShowAdddtionPropLog(additonDic);
            if (additonDic != null)
            {
                foreach (KeyValuePair<int, int> pair in additonDic)
                {
                    switch ((PetProperty)pair.Key)
                    {
                        case PetProperty.ExtendAttackRate:
                            attackValue *= (1 + pair.Value / PropertyUtil.PROPERTY_RATE);
                            break;
                        case PetProperty.ExtendDefenceRate:
                            defenseValue *= (1 + pair.Value / PropertyUtil.PROPERTY_RATE);
                            break;
                        case PetProperty.ExtendHealthRate:
                            hpValue *= (1 + pair.Value / PropertyUtil.PROPERTY_RATE);
                            break;
                        case PetProperty.ExtendCriticalRateRate:
                            criticalRateValue *= (1 + pair.Value / PropertyUtil.PROPERTY_RATE);
                            break;
                        case PetProperty.Attack:
                            attackValue += pair.Value;
                            break;
                        case PetProperty.Defensive:
                            defenseValue += pair.Value;
                            break;
                        case PetProperty.Health:
                            hpValue += pair.Value;
                            break;
                        case PetProperty.CriticalRate:
                            criticalRateValue += pair.Value;
                            break;
                        case PetProperty.CriticalDamage:
                            criticalValue += pair.Value;
                            break;
                        case PetProperty.Accuracy:
                            hit += pair.Value;
                            break;
                        case PetProperty.Miss:
                            miss += pair.Value;
                            break;
                        case PetProperty.Speed:
                            break;
                        case PetProperty.AttackSpeed:
                            break;
                        case PetProperty.Range:
                            break;
                        case PetProperty.CritRateResistance:
                            critRateResistance += pair.Value;
                            break;
                        case PetProperty.CritDamageResistance:
                            critDamageResistance += pair.Value;
                            break;
                        case PetProperty.AllMainProp:
                            break;
                        case PetProperty.CurrentHealth:
                            break;
                    }
                }
            }
            //战力 =（攻击 + 防御 * 2.5 + 生命 * 0.14）+（闪避值 + 命中值 + 暴击值 + 免暴值 + 爆伤值 + 抗爆值 - 24600）*0.125 * 宠物等级 + 进化技能固定战力 + 符文套装固定战力 + 通用固定战力 + 固定系数战力 * 宠物等级
            var s = GetFightByProp(attackValue, defenseValue, hpValue, miss, hit, criticalRateValue, critRateResistance, criticalValue, critDamageResistance, constNumber, petLvl);

            var fightNumber = (long)(s + extraFightNumber + (extraLvlFightNumber / PropertyUtil.PROPERTY_RATE) * petLvl);

            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"{fightNumber}= 属性战力 （{s}）+extraFightNumber:（{extraFightNumber}）" +
                $"extraLvlFightNumber:（{extraLvlFightNumber}） petLvl:（{petLvl}）");
            return fightNumber;

        }
        public static Dictionary<int, double> SumTempPropeties = new Dictionary<int, double>();
        /// <summary>
        /// 获取单个宠物的战力
        /// </summary>
        /// <param name="id"></param>
        /// <param name="level"></param>
        /// <param name="rarity"></param>
        /// <param name="upLvl"></param>
        /// <param name="runes"></param>
        /// <param name="gemId"></param>
        /// <param name="isUseArtifact"></param>
        /// <param name="isMonster">是否是宠物</param>
        /// <param name="addition">加成</param>
        /// <returns></returns>
        public static long GetFightingValue(int id, int level, int rarity, int evolveLv, Dictionary<int, int> upLvl, List<Rune> runes, int gemId, bool isUseArtifact, bool isMonster, long extraAddFight = 0, int extraLvlFightNumber = 0, Dictionary<int, int> addition = null)
        {
            if (level <= 0 || rarity <= 0)
                return -1;
            PropertyTool.RestAsAllPropertys(SumTempPropeties);
            PropertyTool.GetSumPropety(runes, id, level, rarity, upLvl, gemId, true, false, isMonster, SumTempPropeties);//这里没有算符文的套装加成属性，因为套装战力会有加成

            if (runes != null)//加入符文固定战力
            {
                extraAddFight += runes.GetRuneFightAdd();
                if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog("符文固定战力:" + extraAddFight);
            }
            if (isUseArtifact)//加入神器战力
            {
                extraAddFight += GameDocument.Instance.PlayerManager.ExtraBonusFight;
                if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog("神器战力:" + GameDocument.Instance.PlayerManager.ExtraBonusFight);
            }
            var petEvolveCfg = GameDocument.Instance.PetViewManager.EvolveAgent.GetPetEvolveCfg(id, evolveLv);
            if (petEvolveCfg != null)
            {
                extraAddFight += petEvolveCfg.addability;
            }
            return GetFightingValue(SumTempPropeties[(int)PetProperty.Attack], SumTempPropeties[(int)PetProperty.Defensive], SumTempPropeties[(int)PetProperty.Health],
                SumTempPropeties[(int)PetProperty.CriticalRate], SumTempPropeties[(int)PetProperty.CriticalDamage], SumTempPropeties[(int)PetProperty.Miss], SumTempPropeties[(int)PetProperty.Accuracy], SumTempPropeties[(int)PetProperty.CritRateResistance], SumTempPropeties[(int)PetProperty.CritDamageResistance], const1, level, addition, extraAddFight, extraLvlFightNumber, isMonster);
        }
        #endregion

        #region 己方战力
        /// <summary>
        /// 获取己方宠物战力(针对自己的宠物petinfo)
        /// </summary>
        /// <param name="petDisplay"></param>
        /// <param name="containsBond">是否包含羁绊加成</param>
        /// <param name="containsResonance">是否包含共鸣加成</param>
        /// <param name="buffs">buff列表 x buffid y 层数</param>
        /// <returns></returns>
        public static long GetPetSumFighting<PetData>(this List<PetData> petDisplays, bool containsBond = true, bool containsResonance = true, List<Vector2Int> buffs = null) where PetData : IPetDisplay
        {
            if (petDisplays == null || petDisplays.Count == 0)
                return 0;
            long sumFightValue = 0;


            List<Vector2Int> sumBuffs = new List<Vector2Int>();//所有buff列表（包含羁绊，不含共鸣）
            if (buffs != null)
                sumBuffs.AddRange(buffs);
            if (containsBond)
            {
                Dictionary<int, int> typeDic = new Dictionary<int, int>();
                foreach (var it in petDisplays)
                {
                    int petCfgId = it.Id;
                    int type = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petCfgId].pettype;
                    if (!typeDic.ContainsKey(type))
                    {
                        typeDic.Add(type, 0);
                    }
                    typeDic[type]++;
                }
                sumBuffs.AddBuffList(PetBondUtil.GetBuffIdsFactorByNumDic(typeDic, false));
            }
            List<VibrationInfo> infoList = VibrationManager.Ins.GetTeamVibration(petDisplays);

            List<PetData> orderPets = petDisplays.OrderByDescending((s) => s.Rarity).ToList();
            ///宠物的
            Dictionary<string, List<PetVibrationCfg>> allResonanceOfPet = new Dictionary<string, List<PetVibrationCfg>>();
            foreach (var it in infoList)
            {
                foreach (var value in it.Pets)
                {
                    int cfgId = value.Id;
                    int rarity = value.Rarity;
                    foreach (var pet in orderPets)
                    {
                        if (!allResonanceOfPet.ContainsKey(pet.InsId) || !allResonanceOfPet[pet.InsId].Contains(it.Cfg))//没有相同gourpid时才能进入放入集合（一个宠物只能触发一次相同类型的共鸣）
                        {
                            if (pet.Id == cfgId && pet.Rarity >= rarity)
                            {
                                if (!allResonanceOfPet.ContainsKey(pet.InsId))
                                {
                                    allResonanceOfPet.Add(pet.InsId, new List<PetVibrationCfg>());
                                }
                                allResonanceOfPet[pet.InsId].Add(it.Cfg);
                            }
                        }
                    }
                }
            }
            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"己方战力 start=>");
            int index = 1;

            foreach (var it in petDisplays)
            {
                float buffAddtionFactor = 0;//buff加成系数
                int buffFixFactor1 = 0;//buff固定系数1(公示括号里面)
                int buffFixFactor2 = 0;//buff固定系数2(公示括号外面)
                tempBuffList.Clear();
                if (containsResonance && allResonanceOfPet.ContainsKey(it.InsId))
                {
                    foreach (var cfg in allResonanceOfPet[it.InsId])
                    {
                        int idex = cfg.needpet.FindIndexEx((s) => s[0] == it.Id);
                        tempBuffList.Add(new Vector2Int(cfg.bufflist[idex], 1));
                    }
                }
                tempBuffList.AddRange(sumBuffs);
                foreach (var buff in tempBuffList)
                {
                    int buffId = buff.x;
                    int buffCount = buff.y;
                    Vector3Int buffAdd = GetBuffAddAbility(buffId, buffCount, it.PetType, it.PetConfig.petclass, index);
                    float addtionFactor = buffAdd.x;
                    int fixFactor1 = buffAdd.y * buffCount;
                    int fixFactor2 = buffAdd.z * buffCount;
                    if (CommonTools.IsShowFightNumberLog)
                    {
                        if (PetHasBuffByCondition(buffId, it.PetType, it.PetConfig.petclass, index))
                            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"buff=>id:{buffId} addtionFactor:{addtionFactor} fixFactor1:{fixFactor1} fixFactor2:{fixFactor2}");
                    }
                    buffAddtionFactor += addtionFactor;
                    buffFixFactor1 += fixFactor1;
                    buffFixFactor2 += fixFactor2;
                }
                long value = (long)((it.Ability + buffFixFactor1) * (1 + buffAddtionFactor / PropertyUtil.PROPERTY_RATE)) + buffFixFactor2;//先加羁绊然后转成整形求和

                if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"{GameDocument.Instance.StrLib[it.PetConfig.petname]}:{value} = ({it.Ability}+{buffFixFactor1})*(1+{buffAddtionFactor / PropertyUtil.PROPERTY_RATE})+{buffFixFactor2}");
                sumFightValue += value;
                index++;
            }
            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"sum=> {sumFightValue}");
            tempBuffList.Clear();
            return sumFightValue;
        }

        #endregion

        #region 敌方战力
        /// <summary>
        /// 根据关卡获取怪物的总战斗力(可以包含buff和属性修正值。由于是配置的怪物，所以不需要计算共鸣)
        /// </summary>
        /// <param name="fightMakeId"></param>
        /// <returns></returns>
        public static long GetFightMakeSumFight(int fightMakeId, int dynamicLvl = 1, List<UnityEngine.Vector2Int> buffs = null, List<List<int>> propertyAddition = null)
        {
            long sumFightValue = 0;//总战力
            FightMake fightMakeConfig = GameDocument.Instance.FightConfigManager.GetFightMakeConfig(fightMakeId);
            List<MonsterStruct> enemyList = BattleDataConverter.GetFightMakeMonsters(fightMakeId, dynamicLvl);
            int index = 1;
            tempBuffList.Clear();//所有buff列表（包含羁绊，不含共鸣）
            if (buffs != null)
            {
                tempBuffList.AddRange(buffs);
            }
            List<int> buffids = PetBondUtil.GetBondPowerFactorByFightMake(fightMakeId);
            tempBuffList.AddBuffList(buffids);
            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"敌方战力 start=>");
            foreach (var it in enemyList)
            {
                long fightingValue = 0;
                if (CommonTools.IsShowFightNumberLog)
                {
                    var monsterCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterConfig>()["id"][it.monsterId];
                    var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(monsterCfg.petcfgid);
                    if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"{GameDocument.Instance.StrLib[config.petname]}:");
                }
                Dictionary<int, int> dic = new Dictionary<int, int>();
                if (propertyAddition != null)
                {
                    foreach (var prop in propertyAddition)
                    {
                        dic.Add(prop[0], prop[1]);
                    }
                }

                foreach (var monsterProrp in fightMakeConfig.monsterpropertyext)
                {
                    int key = monsterProrp[0];
                    int number = monsterProrp[1];
                    if (dic.ContainsKey(key))
                    {
                        dic[key] += number;
                    }
                    else
                    {
                        dic.Add(key, number);
                    }
                }
                fightingValue = (long)GetFightingValue(it, dic);
                if (fightingValue < 0)
                    return -1;
                float buffAddtionFactor = 0;//buff加成系数
                int buffFixFactor1 = 0;//buff固定系数1(公示括号里面)
                int buffFixFactor2 = 0;//buff固定系数2(公示括号外面)
                foreach (var buff in tempBuffList)
                {
                    int buffId = buff.x;
                    int buffCount = buff.y;
                    var monsterCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterConfig>()["id"][it.monsterId];
                    var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(monsterCfg.petcfgid);
                    Vector3Int buffAdd = GetBuffAddAbility(buffId, buffCount, config.pettype, config.petclass, index);
                    float addtionFactor = buffAdd.x;
                    int fixFactor1 = buffAdd.y * buffCount;
                    int fixFactor2 = buffAdd.z * buffCount;
                    if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"buff=>id:{buffId} addtionFactor:{addtionFactor} fixFactor1:{fixFactor1} fixFactor2:{fixFactor2}");
                    buffAddtionFactor += addtionFactor;
                    buffFixFactor1 += fixFactor1;
                    buffFixFactor2 += fixFactor2;

                }
                long value = (long)((fightingValue + buffFixFactor1) * (1 + buffAddtionFactor / PropertyUtil.PROPERTY_RATE) + buffFixFactor2);
                if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"{value} = ({fightingValue}+{buffFixFactor1})*(1+{buffAddtionFactor / PropertyUtil.PROPERTY_RATE})+{buffFixFactor2}");
                sumFightValue += value;
                index++;
            }
            long endSumFightValue = (long)(sumFightValue * (GameDocument.Instance.GameConfig.fightshowparameter / PropertyUtil.PROPERTY_RATE));
            if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog($"sum=> {endSumFightValue} =" +
                $" {sumFightValue}*{ GameDocument.Instance.GameConfig.fightshowparameter / PropertyUtil.PROPERTY_RATE}");
            tempBuffList.Clear();
            return endSumFightValue;
        }
        /// <summary>
        /// 获取单个怪物战力
        /// </summary>
        /// <param name="monsterStruct"></param>
        /// <param name="addition"></param>
        /// <returns></returns>
        /// 
        public static long GetFightingValue(MonsterStruct monsterStruct, Dictionary<int, int> addition)
        {
            return GetFightingValue(monsterStruct.monsterId, monsterStruct.level, monsterStruct.rarity, monsterStruct.evolution, null, null, 0, false, true, 0, 0, addition);
        }
        #endregion

        #region  buff

        public static void AddBuffList(this List<Vector2Int> vector2Int, List<int> buffIds)
        {
            foreach (var it in buffIds)
            {
                vector2Int.Add(new Vector2Int(it, 1));
            }
        }

        /// <summary>
        /// （不含buff条件）  根据buff返回战力加成 (x:abilityaddtion y:fixability1 z:fixability2)
        /// </summary>
        /// <param name="buffId"></param>
        /// <param name="buffCount"></param>
        /// <returns></returns>
        public static Vector3Int GetBuffAddAbility(int buffId, int buffCount)
        {
            var buffcfg = BuffManager.Instance.GetBuffConfig(buffId);
            int buffAddtionFactor = buffcfg.abilityaddtion * buffCount;
            int buffFixFactor1 = buffcfg.fixability1 * buffCount;
            int buffFixFactor2 = buffcfg.fixability2 * buffCount;
            return new Vector3Int(buffAddtionFactor, buffFixFactor1, buffFixFactor2);
        }
        /// <summary>
        /// （含buff条件） 根据buff返回战力加成 (x:abilityaddtion y:fixability1 z:fixability2)
        /// </summary>
        /// <param name="buffId"></param>
        /// <param name="buffCount"></param>
        /// <param name="petClass"></param>
        /// <param name="petType"></param>
        /// <param name="petIndex"></param>
        /// <returns></returns>
        public static Vector3Int GetBuffAddAbility(int buffId, int buffCount, int petType, int petClass, int petIndex)
        {
            if (PetHasBuffByCondition(buffId, petType, petClass, petIndex))
            {
                return GetBuffAddAbility(buffId, buffCount);
            }
            return Vector3Int.zero;
        }
        /// <summary>
        /// 通过条件判断宠物是否有该buff
        /// </summary>
        /// <param name="buffid"></param>
        /// <param name="petType">生效种族</param>
        /// <param name="petClass">生效职业</param>
        /// <param name="battleIndex">前几个上场的宠物生效,从1开始</param>
        /// <returns></returns>
        public static bool PetHasBuffByCondition(int buffid, int petType, int petClass, int battleIndex)
        {
            var condition = BuffManager.Instance.GetBuffConditionCfg(buffid);
            if (condition == null)
            {
                return true;
            }
            if (condition.pettype > 0 && petType != condition.pettype)
            {
                return false;
            }
            if (condition.petclass > 0 && petClass != condition.petclass)
            {
                return false;
            }
            if (condition.onbattleindex > 0 && battleIndex > condition.onbattleindex)
            {
                return false;
            }
            return true;
        }
        #endregion
    }
}