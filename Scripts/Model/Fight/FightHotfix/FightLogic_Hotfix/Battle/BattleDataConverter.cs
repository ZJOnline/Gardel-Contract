using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

public struct MonsterStruct
{
    public int monsterId;
    public int level;
    public int rarity;
    public int evolution;
    public bool isBoss;
    public TriggerMonsterType triggerType;
    public List<float> extParams;
}

public class FrameDataListByte
{
    public byte[] data;
}

public static class BattleDataConverter
{
    public static List<MonsterStruct> GetFightMakeMonsters(int fightMakeId, int dynamicLvl = 1)
    {
        List<MonsterStruct> list = new List<MonsterStruct>();
        FightEnemyFix fixConfig = LogicConfigManager.Instance.FightEnemyFix_id[fightMakeId];
        if (fixConfig != null)
        {
            for (var i = 0; i < fixConfig.enemy.Count; i++)
            {
                MonsterStruct monsterStruct = new MonsterStruct();
                var dataList = fixConfig.enemy[i];
                monsterStruct.monsterId = (int)dataList[0];
                monsterStruct.level = GetRealMonsterLevel((int)dataList[1], dynamicLvl);
                monsterStruct.rarity = GetRealMonsterRarity(monsterStruct.monsterId, (int)dataList[2], dynamicLvl);
                monsterStruct.evolution = (int)dataList[3];
                monsterStruct.isBoss = (int)dataList[4] == 1;
                monsterStruct.triggerType = (TriggerMonsterType)(int)dataList[5];
                monsterStruct.extParams = dataList.GetRange(6, dataList.Count - 6);
                list.Add(monsterStruct);
            }
        }
        else
        {
            FightEnemyRandom randomConfig = LogicConfigManager.Instance.FightEnemyRandom_id[fightMakeId];
            if (randomConfig != null)
            {
                FightEnemyTemplate templateCfg = LogicConfigManager.Instance.FightEnemyTemplate_id[randomConfig.templateid];
                if (templateCfg != null)
                {
                    for (var i = 0; i < randomConfig.enemy.Count; i++)
                    {
                        MonsterStruct monsterStruct = new MonsterStruct();
                        monsterStruct.monsterId = randomConfig.enemy[i];
                        monsterStruct.level = GetRealMonsterLevel(randomConfig.level, dynamicLvl);
                        monsterStruct.rarity = GetRealMonsterRarity(monsterStruct.monsterId, randomConfig.rarity, dynamicLvl);
                        monsterStruct.evolution = randomConfig.evolution;
                        monsterStruct.isBoss = i == randomConfig.bossindex;
                        monsterStruct.triggerType = TriggerMonsterType.TimeAutoPos;
                        monsterStruct.extParams = new List<float>();
                        monsterStruct.extParams.Add(templateCfg.time[i]);
                        list.Add(monsterStruct);
                    }
                }
            }
        }
        return list;
    }

    public static LogicPetData GetLogicPetDataByMonsterStruct(MonsterStruct monsterStruct, int index)
    {
        MonsterConfig monsterConfig = LogicConfigManager.Instance.MonsterConfig_id[monsterStruct.monsterId];
        LogicPetData logicPetData = new LogicPetData();
        logicPetData.petCfgId = monsterConfig.petcfgid;
        ModifyPetDataByConfig(logicPetData);

        logicPetData.petIndex = (-index).ToString();
        logicPetData.petLevel = monsterStruct.level;
        logicPetData.petRarity = monsterStruct.rarity;
        logicPetData.petEvolutionLvl = monsterStruct.evolution;
        logicPetData.isBoss = monsterStruct.isBoss;

        var proDic = PropertyUtil.GetMonsterProperty(monsterStruct.monsterId, logicPetData.petLevel, logicPetData.petRarity);
        PropertyUtil.AddPetProperty(logicPetData.initProValueDic, logicPetData.initProPersentDic, proDic);
        logicPetData.scale = monsterConfig.scale == 0 ? Fix64.One : (Fix64)monsterConfig.scale;
        logicPetData.skillList = PetConfigUtil.GetMonsterSkillList(monsterStruct.monsterId, monsterStruct.level, monsterStruct.evolution);
        logicPetData.name = monsterConfig.name;
        logicPetData.initBuffList = monsterConfig.buff;
        return logicPetData;
    }


    /// <summary>
    /// 从阵容配置组装宠物数据(战斗外UI调用接口）
    /// </summary>
    /// <param name="monsterId"></param>
    /// <param name="lvl"></param>
    /// <param name="isBoss"></param>
    /// <param name="rarity"></param>
    /// <param name="valueDic"></param>
    /// <returns></returns>
    public static LogicPetData GetLogicPetDataByConfig(int monsterId, int lvl, int rarity, int evolution, bool isBoss, Dictionary<AttributeEnum, Fix64> valueDic)
    {
        LogicPetData logicPetData = new LogicPetData();
        int monsterCfgId = monsterId;
        MonsterConfig monsterConfig = LogicConfigManager.Instance.MonsterConfig_id[monsterCfgId];
        logicPetData.petCfgId = monsterConfig.petcfgid;
        PetBaseProperties petConfig = PetConfigUtil.GetPetConfig(logicPetData.petCfgId);
        logicPetData.petLevel = lvl;
        logicPetData.petRarity = rarity;
        logicPetData.petEvolutionLvl = evolution;
        logicPetData.name = monsterConfig.name;
        logicPetData.isBoss = isBoss;
        logicPetData.property = valueDic;
        logicPetData.skillList = PetConfigUtil.GetPetSkillList(logicPetData.petCfgId, lvl, evolution);
        ModifyPetDataByConfig(logicPetData);
        return logicPetData;
    }



    /// <summary>
    /// 怪物属性加成
    /// </summary>
    /// <param name="valueDic"></param>
    /// <param name="persentDic"></param>
    /// <param name="playerLevel"></param>
    /// <param name="fightMake"></param>
    /// <param name="isBoss"></param>
    /// <param name="petLvl"></param>
    public static void PropertyAdjustByConfig(Dictionary<AttributeEnum, Fix64> valueDic, Dictionary<AttributeEnum, Fix64> persentDic, FightMake fightMake, bool isBoss)
    {
        //关卡加成
        PropertyUtil.AddPetProperty(valueDic, persentDic, fightMake.monsterpropertyext);
        //boss加成
        if (isBoss)
        {
            PropertyUtil.AddPetProperty(valueDic, persentDic, fightMake.bosspropertyext);
        }
    }

    public static int GetRealMonsterLevel(int level, int dynamicLvl)
    {
        if (level == -1)
        {
            return Math.Max(1, dynamicLvl);
        }
        else
        {
            return level;
        }
    }

    public static int GetRealMonsterRarity(int monsterCfgId, int rarity, int dynamicLvl)
    {
        if (rarity == -1)
        {
            return PetConfigUtil.GetRarityByLvl(monsterCfgId, dynamicLvl);
        }
        else
        {
            return rarity;
        }
    }



    public static void ModifyPetDataByConfig(LogicPetData logicPetData)
    {
        logicPetData.spineCfgId = PetConfigUtil.GetSpineId(logicPetData.petCfgId, logicPetData.petEvolutionLvl);
        PetSpineConfig spineConfig = PetConfigUtil.GetSpineConfig(logicPetData.spineCfgId);
        logicPetData.rangeRadias = (Fix64)spineConfig.rangeradias;
        logicPetData.hitPos = (Fix64)spineConfig.hitpos;
        PetBaseProperties petConfig = PetConfigUtil.GetPetConfig(logicPetData.petCfgId);
        if (petConfig != null)
        {
            logicPetData.bornId = petConfig.bornid;
            logicPetData.deathId = petConfig.deathid;
            logicPetData.name = petConfig.petname;
        }
    }

    public static LogicPetData GetVirtualPet(VirtualFightPet virtualFightPetConfig, CampEnum camp)
    {
        PetBaseProperties config = PetConfigUtil.GetPetConfig(virtualFightPetConfig.petcfgid);
        var logicPetData = new LogicPetData();
        logicPetData.camp = camp;
        logicPetData.petIndex = virtualFightPetConfig.id.ToString();
        logicPetData.petCfgId = virtualFightPetConfig.petcfgid;
        logicPetData.spineCfgId = virtualFightPetConfig.petcfgid;
        logicPetData.name = config.petname;
        logicPetData.petLevel = virtualFightPetConfig.level;
        logicPetData.petRarity = virtualFightPetConfig.rarity;
        logicPetData.skillList = PetConfigUtil.GetVirtualFightPetSkillList(virtualFightPetConfig);
        logicPetData.rangeRadias = (Fix64)virtualFightPetConfig.rangeradias;
        logicPetData.hitPos = (Fix64)virtualFightPetConfig.hitpos;
        logicPetData.bornId = virtualFightPetConfig.bornid;
        logicPetData.deathId = virtualFightPetConfig.deathid;
        logicPetData.initDir = (FaceDir)virtualFightPetConfig.facedir;

        logicPetData.initCurHpRate = Fix64.One;
        PropertyUtil.AddPetProperty(logicPetData.initProValueDic, logicPetData.initProPersentDic, virtualFightPetConfig.properties);
        logicPetData.property = PropertyUtil.GetFinalAttribute(logicPetData.initProValueDic, logicPetData.initProPersentDic);
        logicPetData.curHp = logicPetData.property[AttributeEnum.Health];
        return logicPetData;
    }

    public static RepeatedField<SC_FrameData> GetVirtualFightOperation(int virtualFightId)
    {
        Dictionary<int, SC_FrameData> frameDic = new Dictionary<int, SC_FrameData>();
        VirtualFightConfig fightConfig = LogicConfigManager.Instance.GetExcelData<VirtualFightConfig>()["id"][virtualFightId];
        RepeatedField<SC_FrameData> frameList = String2FrameDataList(fightConfig.operation);
        return frameList;
    }

    public static bool IsVirtualFight(int battleSubType)
    {
        return battleSubType == -1 || battleSubType == -2;
    }

    public static FIGHT_HUD_TYPE CriticalDmgToFightHudType(CriticalEnum criticalEnum)
    {
        return criticalEnum == CriticalEnum.NoCritical ? FIGHT_HUD_TYPE.NormalDmg : FIGHT_HUD_TYPE.Critical;
    }

    public static string FrameDataList2String(RepeatedField<SC_FrameData> dataList)
    {
        FrameDataListByte dataByte = new FrameDataListByte();
        FrameDataList list = new FrameDataList();
        list.DataList = dataList;
        dataByte.data = list.ToByteArray();
        string json = JsonConvert.SerializeObject(dataByte);
        return json;
    }

    public static RepeatedField<SC_FrameData> String2FrameDataList(string json)
    {
        string fullJson = "{" + $"\"data\":\"{json}\"" + "}";
        FrameDataListByte dataByte = JsonConvert.DeserializeObject<FrameDataListByte>(fullJson);
        FrameDataList list = FrameDataList.Parser.ParseFrom(dataByte.data);
        return list.DataList;
    }
}


