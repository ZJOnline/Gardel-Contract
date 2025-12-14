using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using LitJson;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace FightLogic_Hotfix.Scripts.Skill
{
    public enum PetAttackType
    {
        ShortRange = 1,//近战
        LongRange = 2,//远程
    }

    /// <summary>
    /// 宠物职业
    /// </summary>
    public enum PetClass
    {
        [Description("空类型")]
        None = 0,
        [Description("战士")]
        Warrior = 1,
        [Description("肉盾")]
        Tank = 2,
        [Description("辅助")]
        Support = 3,
        [Description("射手")]
        Shooter = 4,
    }

    public static class PetConfigUtil
    {
        private static Dictionary<int, SkillInfo> _skillInfoDic = new Dictionary<int, SkillInfo>();
        private static Dictionary<int, List<PetSkillLevelConfig>> _skillLvlDic = new Dictionary<int, List<PetSkillLevelConfig>>();
        private static Dictionary<int, int> _petRestraintDic = new Dictionary<int, int>();
        private static List<PetRarityConfig> _rarityConfigs;
        private static Dictionary<int, List<FightBalance>> _fightBalanceDic = new Dictionary<int, List<FightBalance>>();
        private static Dictionary<int, Dictionary<int, int>> _petLvlGroupUpDic = new Dictionary<int, Dictionary<int, int>>();
        private static Dictionary<int, Dictionary<int, int>> _monsterLvlGroupUpDic = new Dictionary<int, Dictionary<int, int>>();
        public static void Clear()
        {
            _skillInfoDic.Clear();
            _skillLvlDic.Clear();
            _petRestraintDic.Clear();
            if (_rarityConfigs != null)
            {
                _rarityConfigs.Clear();
                _rarityConfigs = null;
            }
        }

        public static PetBaseProperties GetPetConfig(int petCfgId)
        {
            return LogicConfigManager.Instance.PetBaseProperties_petid[petCfgId];
        }

        public static PetSpineConfig GetSpineConfig(int assetId)
        {
            return LogicConfigManager.Instance.PetSpineConfig_id[assetId];
        }

        public static PetSpineConfig GetSpineConfig(int petCfgId, int evolutionLvl)
        {
            return GetSpineConfig(GetSpineId(petCfgId, evolutionLvl));
        }

        public static int GetSpineId(int petCfgId, int evolutionLvl)
        {
            var petSkinCfg = LogicConfigManager.Instance.PetSkin_key[petCfgId * 100 + evolutionLvl];
            if (petSkinCfg == null)
                return petCfgId;
            else
                return petSkinCfg.spineid;
        }

        /// <summary>
        /// 获取技能配置
        /// </summary>
        /// <param name="skillId"></param>
        /// <returns></returns>
        public static PetSkillConfig GetSkillConfig(int skillId)
        {
            var skillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[skillId];
            if (skillConfig == null)
            {
                Log.Error($"策划大大，缺少技能配置PetSkillConfig, skillId:{skillId}");
            }
            return skillConfig;
        }

        /// <summary>
        /// 获取技能等级配置
        /// </summary>
        /// <param name="skillId"></param>
        /// <param name="skillLevel"></param>
        /// <returns></returns>
        public static PetSkillLevelConfig GetSkillLevelConfig(int skillId, int skillLevel)
        {
            skillLevel = Math.Max(1, skillLevel);
            var skillLvlConfig = LogicConfigManager.Instance.PetSkillLevelConfig_key[GetSkillLevelConfigKey(skillId, skillLevel)];
            if (skillLvlConfig == null)
            {
                Log.Error($"策划大大，缺少技能等级配置PetSkillLevelConfig, skillId:{skillId}, skillLevel:{skillLevel}");
            }
            return skillLvlConfig;
        }
        /// <summary>
        /// 获取宠物技能解锁等级
        /// </summary>
        /// <param name="skillId"></param>
        /// <returns></returns>
        public static int GetSkillUnlockLvl(int skillId)
        {
            PetSkillLevelConfig levelConfig = GetSkillLevelConfig(skillId, 1);
            return levelConfig == null ? 0 : levelConfig.unlocklvl;
        }


        /// <summary>
        /// 通过宠物等级，获取宠物技能等级(0 级表示未解锁)
        /// </summary>
        /// <param name="skillId"></param>
        /// <param name="petLvl">宠物等级</param>
        /// <param name="petEvolution">宠物觉醒等级</param>
        /// <returns></returns>
        public static int GetSkillLevel(int skillId, int petLvl, int petEvolution)
        {
            List<PetSkillLevelConfig> list = GetLevelConfigsBySkillId(skillId);
            if (list == null)
                return 0;
            int level = 0;
            for (int i = 0; i < list.Count; i++)
            {
                var config = list[i];
                if (petLvl >= config.unlocklvl && petEvolution >= config.unlockevolution)
                {
                    level = config.level;
                }
                else
                {
                    break;
                }
            }
            return level;
        }

        /// <summary>
        /// 获取某技能的所有技能等级配置（按等级从低到高排序）
        /// </summary>
        /// <param name="skillId"></param>
        /// <returns></returns>
        public static List<PetSkillLevelConfig> GetLevelConfigsBySkillId(int skillId)
        {
            lock (_skillLvlDic)
            {
                if (_skillLvlDic.Count == 0)
                {
                    var list = LogicConfigManager.Instance.GetExcelData<PetSkillLevelConfig>().ToList();
                    PetSkillLevelConfig config;
                    for (var i = 0; i < list.Count; i++)
                    {
                        config = list[i];
                        if (!_skillLvlDic.TryGetValue(config.skillid, out List<PetSkillLevelConfig> subList))
                        {
                            subList = new List<PetSkillLevelConfig>();
                            _skillLvlDic.Add(config.skillid, subList);
                        }
                        subList.Add(config);
                    }
                }
                if (_skillLvlDic.ContainsKey(skillId))
                {
                    return _skillLvlDic[skillId];
                }
                Log.Error($"缺失技能等级配置：技能Id{skillId}");
                return null;
            }
        }


        private static string GetSkillLevelConfigKey(int skillId, int skillLevel)
        {
            return $"{skillId},{skillLevel}";
        }

        /// <summary>
        /// 获取当前宠物的技能列表
        /// </summary>
        /// <param name="petCfgId"></param>
        /// <param name="lvl"></param>
        /// <param name="evolution"></param>
        /// <returns></returns>
        public static List<PetSkillData> GetPetSkillList(int petCfgId, int lvl, int evolution)
        {
            PetBaseProperties petConfig = GetPetConfig(petCfgId);
            if (petConfig != null)
            {
                return GetSkillDataList(petConfig.skill, lvl, evolution);
            }
            else
            {
                return new List<PetSkillData>();
            }
        }

        /// <summary>
        /// 获取虚拟战斗宠物技能
        /// </summary>
        /// <param name="virtualFightPetId"></param>
        /// <param name="petLvl"></param>
        /// <returns></returns>
        public static List<PetSkillData> GetVirtualFightPetSkillList(VirtualFightPet virtualFightPetConfig)
        {
            List<PetSkillData> list = new List<PetSkillData>();
            List<int> skills = virtualFightPetConfig.skills;
            int count = skills.Count / 2;
            for (var i = 0; i < count; i++)
            {
                PetSkillData data = new PetSkillData();
                data.skillId = skills[i * 2];
                data.skillLevel = skills[i * 2 + 1];
                list.Add(data);
            }
            return list;
        }

        /// <summary>
        /// 获取怪物技能
        /// </summary>
        /// <param name="monsterCfgId"></param>
        /// <param name="petLvl"></param>
        /// <returns></returns>
        public static List<PetSkillData> GetMonsterSkillList(int monsterCfgId, int petLvl, int evolution)
        {
            MonsterConfig monsterCfg = LogicConfigManager.Instance.MonsterConfig_id[monsterCfgId];
            if (monsterCfg.skill.Count > 0)
            {
                return GetSkillDataList(monsterCfg.skill, petLvl, evolution);
            }
            else
            {
                return GetPetSkillList(monsterCfg.petcfgid, petLvl, evolution);
            }
        }

        private static List<PetSkillData> GetSkillDataList(List<int> skillIdList, int lvl, int evolution)
        {
            List<PetSkillData> list = new List<PetSkillData>();
            if (skillIdList != null)
            {
                for (var i = 0; i < skillIdList.Count; i++)
                {
                    var skillId = skillIdList[i];
                    var skillLevel = GetSkillLevel(skillId, lvl, evolution);
                    if (skillLevel > 0)
                    {
                        PetSkillData petSkillData = new PetSkillData();
                        petSkillData.skillId = skillId;
                        petSkillData.skillLevel = skillLevel;
                        list.Add(petSkillData);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 获取宠物普攻表现配置
        /// </summary>
        /// <param name="petCfgId"></param>
        /// <returns></returns>
        public static SkillInfo GetPetNormalSkillInfo(int petCfgId)
        {
            PetBaseProperties petConfig = GetPetConfig(petCfgId);
            var skillId = petConfig.skill[1];
            return GetPetSkillInfo(skillId);
        }

        public static Fix64 GetPetNormalSkillRange(int petCfgId)
        {
            SkillInfo skillInfo = GetPetNormalSkillInfo(petCfgId);
            if (skillInfo != null)
            {
                return skillInfo.GetRealSkillRange();
            }
            else
            {
                Log.Error("策划大大，阵容中的宠物未配置技能，配置id：" + petCfgId);
                return Fix64.One;
            }
        }


        /// <summary>
        /// 获取宠物技能表现配置
        /// </summary>
        /// <param name="skillId"></param>
        /// <returns></returns>
        public static SkillInfo GetPetSkillInfo(int skillId)
        {
            lock (_skillInfoDic)
            {
                if (_skillInfoDic.TryGetValue(skillId, out SkillInfo skillInfo))
                {
                    return skillInfo;
                }
                else
                {
                    JsonData skillInfoData = LogicConfigManager.Instance.GetJsonData("SkillInfo", skillId);
                    if (skillInfoData != null)
                    {
                        skillInfo = new SkillInfo();
                        skillInfo.FromJsonNode(skillInfoData);
                    }
                    else
                    {
                        skillInfo = null;
                    }

                    _skillInfoDic[skillId] = skillInfo;
                }
                return skillInfo;
            }
        }

        public static bool IsTargetInSkillRange(SkillInfo skillInfo, FixVector3 attackerPos, FixVector3 targetPos)
        {
            if (skillInfo.skillRangeType == SKILL_SEEK_RANGE_TYPE.AroundCircle)
            {
                var skillRange = skillInfo.GetRealSkillRange();
                Fix64 sqrDistance = FixVector3.SqrDistance(attackerPos, targetPos);
                return sqrDistance <= skillRange * skillRange;
            }
            else
            {
                Fix64 xOffset = skillInfo.GetRealSkillRange() / 2;
                Fix64 zOffset = (Fix64)skillInfo.skillRangeZ / 2;
                Fix64 xMin = attackerPos.x - xOffset;
                Fix64 xMax = attackerPos.x + xOffset;
                Fix64 zMin = attackerPos.z - zOffset;
                Fix64 zMax = attackerPos.z + zOffset;
                return targetPos.x >= xMin && targetPos.x <= xMax && targetPos.z >= zMin && targetPos.z <= zMax;
            }
        }

        /// <summary>
        /// 获取宠物寻路尺寸
        /// </summary>
        /// <param name="petCfgId"></param>
        /// <returns></returns>
        public static int GetPetTileSize(int petCfgId)
        {
            PetSpineConfig spineConfig = GetSpineConfig(petCfgId);
            float size = spineConfig.rangeradias;
            return FightMapSetting.ViewSizeToTileSize((Fix64)size);
        }



        /// <summary>
        /// 是否种族克制
        /// </summary>
        /// <param name="petTypeA"></param>
        /// <param name="petTypeB"></param>
        /// <returns></returns>
        public static bool IsRestraint(int petTypeA, int petTypeB)
        {
            lock (_petRestraintDic)
            {
                if (_petRestraintDic.Count == 0)
                {
                    _petRestraintDic = new Dictionary<int, int>();
                    List<int> list = LogicConfigManager.Instance.GameConfig.petrestraint;
                    for (var i = 0; i < list.Count; i++)
                    {
                        _petRestraintDic[list[i]] = (i < list.Count - 1) ? list[i + 1] : list[0];
                    }
                }
                if (_petRestraintDic.TryGetValue(petTypeA, out int result))
                {
                    return result == petTypeB;
                }
                return false;
            }
        }


        /// <summary>
        /// 宠物攻防血属性通过等级成长
        /// </summary>
        /// <returns></returns>
        public static double PetADHGroupFactorByLvl(int lvl, int propertymodel, int propretyType, bool isMonster)
        {
            int factor = 0;
            if (isMonster)
            {
                factor = GetMonsterLvlGroupUpFactor(lvl, propertymodel, propretyType);
            }
            else
            {
                factor = GetPetLvlGroupUpFactor(lvl, propertymodel, propretyType);
            }
            return ((double)factor) / PropertyUtil.PROPERTY_RATE;
        }

        /// <summary>
        /// 宠物其他属性通过等级成长
        /// </summary>
        /// <returns></returns>
        public static List<List<int>> PetOtherGroupFactorByLvl(int lvl, int propertymodel)
        {
            int id = GetPetLvlGroupId(lvl, propertymodel);
            return LogicConfigManager.Instance.PetLvlGroupUpConfig_id[id].otherfactors;
        }
        /// <summary>
        /// 怪物其他属性通过等级成长
        /// </summary>
        /// <returns></returns>
        public static List<List<int>> MonsterOtherGroupFactorByLvl(int lvl, int propertymodel)
        {
            int id = GetPetLvlGroupId(lvl, propertymodel);
            return LogicConfigManager.Instance.PetLvlGroupUpConfig_id[id].monsterotherfactors;
        }

        /// <summary>
        /// 宠物属性通过等级成长
        /// </summary>
        /// <returns></returns>
        public static PetRarityConfig GetPetRarityCfg(int rarity, int propertymodel)
        {
            foreach (PetRarityConfig it in LogicConfigManager.Instance.GetExcelData<PetRarityConfig>())
            {
                if (it.rarity == rarity && propertymodel == it.propertymodel)
                {
                    return it;
                }
            }
            return null;
        }



        public static int GetRarityByLvl(int monsterCfgId, int petLevel)
        {
            if (petLevel <= LogicConfigManager.Instance.GameConfig.dynamicraritylvl)
            {
                MonsterConfig monsterConfig = LogicConfigManager.Instance.MonsterConfig_id[monsterCfgId];
                PetBaseProperties petConfig = GetPetConfig(monsterConfig.petcfgid);
                return petConfig.startrarity;
            }
            else
            {
                if (_rarityConfigs == null)
                {
                    _rarityConfigs = LogicConfigManager.Instance.GetExcelData<PetRarityConfig>().ToList();
                }
                int lastIndex = _rarityConfigs.Count - 1;
                int rarity = _rarityConfigs[lastIndex].key;
                PetRarityConfig config;
                for (var i = lastIndex; i >= 0; i--)
                {
                    config = _rarityConfigs[i];
                    if (petLevel > config.maxlvl)
                    {
                        break;
                    }
                    else if (lastIndex == config.maxlvl)
                    {
                        rarity = config.key;
                        break;
                    }
                    else
                    {
                        rarity = config.key;
                    }
                }
                return rarity;
            }
        }

        public static FightBalance GetFightBalance(int type, Fix64 ratio)
        {
            lock (_fightBalanceDic)
            {
                if (_fightBalanceDic.Count == 0)
                {
                    var configList = LogicConfigManager.Instance.GetExcelData<FightBalance>().ToList();
                    for (var i = 0; i < configList.Count; i++)
                    {
                        var config = configList[i];
                        if (!_fightBalanceDic.TryGetValue(config.type, out List<FightBalance> subList))
                        {
                            subList = new List<FightBalance>();
                            _fightBalanceDic[config.type] = subList;
                        }
                        subList.Add(config);
                    }
                }

                FightBalance selectCfg = null;
                if (_fightBalanceDic.TryGetValue(type, out List<FightBalance> list))
                {
                    for (var i = 0; i < list.Count; i++)
                    {
                        var config = list[i];
                        if (ratio >= (Fix64)config.ratio)
                        {
                            selectCfg = config;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                return selectCfg;
            }
        }

        private static void InitLvlGroupUpDic()
        {
            if (_petLvlGroupUpDic.Count == 0 || _monsterLvlGroupUpDic.Count == 0)
            {
                _petLvlGroupUpDic.Clear();
                _monsterLvlGroupUpDic.Clear();
                var list = LogicConfigManager.Instance.GetExcelData<PetLvlGroupUpConfig>().ToList();
                foreach (var item in list)
                {
                    _petLvlGroupUpDic.Add(item.id, new Dictionary<int, int>());
                    _monsterLvlGroupUpDic.Add(item.id, new Dictionary<int, int>());
                    foreach (var factor in item.factor)
                    {
                        _petLvlGroupUpDic[item.id].Add(factor[0], factor[1]);
                    }
                    foreach (var factor in item.monsterfactor)
                    {
                        _monsterLvlGroupUpDic[item.id].Add(factor[0], factor[1]);
                    }
                }
            }
        }

        public static int GetPetLvlGroupUpFactor(int lvl, int propertymodel, int propertyType)
        {
#if FightLogic
            lock (_petLvlGroupUpDic)
#endif
            {
                InitLvlGroupUpDic();

                int id = GetPetLvlGroupId(lvl, propertymodel);
                if (_petLvlGroupUpDic.TryGetValue(id, out var factors))
                {
                    if (factors.TryGetValue(propertyType, out int value))
                    {
                        return value;
                    }
                }
                return 0;
            }
        }

        public static int GetMonsterLvlGroupUpFactor(int lvl, int propertymodel, int propertyType)
        {
#if FightLogic
            lock (_monsterLvlGroupUpDic)
#endif
            {
                InitLvlGroupUpDic();

                int id = GetPetLvlGroupId(lvl, propertymodel);
                if (_monsterLvlGroupUpDic.TryGetValue(id, out var factors))
                {
                    if (factors.TryGetValue(propertyType, out int value))
                    {
                        return value;
                    }
                }
                return 0;
            }
        }

        /// <summary>
        ///  PetLvlGroupUpConfig_id 键为lvl*100+petclass
        /// </summary>
        /// <param name="lvl"></param>
        /// <param name="propertymodel"></param>
        /// <returns></returns>
        public static int GetPetLvlGroupId(int lvl, int propertymodel)
        {
            int id = lvl * 100 + propertymodel;
            return id;
        }
    }
}
