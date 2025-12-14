using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System.Collections.Generic;

public static class PetBondUtil
{
    /// <summary>
    /// 根据同种族宠物数量获取羁绊等级
    /// </summary>
    /// <param name="num"></param>
    /// <returns></returns>
    public static int GetLvlByNum(int num)
    {
        List<int> levelList = LogicConfigManager.Instance.GameConfig.bondlevel;
        int level = 0;
        for (var i = 0; i < levelList.Count; i++)
        {
            if (num >= levelList[i])
            {
                level = i + 1;
            }
            else
            {
                break;
            }
        }
        return level;
    }


    /// <summary>
    /// 获取羁绊配置
    /// </summary>
    /// <param name="race"></param>
    /// <param name="bondLvl"></param>
    /// <returns></returns>
    public static PetBondConfig GetPetBondConfig(int race, int bondLvl)
    {
        string key = $"{race},{bondLvl}";
        return LogicConfigManager.Instance.PetBondConfig_id[key];
    }

    public static PetBondConfig GetPetBondConfigByNum(int race, int num)
    {
        int lvl = GetLvlByNum(num);
        return GetPetBondConfig(race, lvl);
    }

    /// <summary>
    /// 计算战斗中怪物羁绊buffidList
    /// </summary>
    /// <param name="fightMakeId"></param>
    /// <returns></returns>
    public static List<int> GetBondPowerFactorByFightMake(int fightMakeId)
    {
        Dictionary<int, int> numDic = new Dictionary<int, int>();
        FightMake fightMakeCfg = LogicConfigManager.Instance.FightMake_id[fightMakeId];
        var enemy = BattleDataConverter.GetFightMakeMonsters(fightMakeId);
        for (var i = 0; i < enemy.Count; i++)
        {
            int monsterCfgId = enemy[i].monsterId;
            MonsterConfig monsterConfig = LogicConfigManager.Instance.MonsterConfig_id[monsterCfgId];
            PetBaseProperties petCfg = LogicConfigManager.Instance.PetBaseProperties_petid[monsterConfig.petcfgid];
            int race = petCfg.pettype;
            if (numDic.ContainsKey(race))
            {
                numDic[race] = numDic[race] + 1;
            }
            else
            {
                numDic[race] = 1;
            }
        }
        return GetBuffIdsFactorByNumDic(numDic, true);
    }

    /// <summary>
    /// 根据每个种族数量计算总的羁绊战力加成
    /// </summary>
    /// <param name="numDic"></param>
    /// <param name="addBase">是否加上基础的1</param>
    /// <returns></returns>
    public static List<int> GetBuffIdsFactorByNumDic(Dictionary<int, int> numDic, bool isMonster)
    {
        List<int> buffIdList = new List<int>();
        foreach (var kv in numDic)
        {
            var cfg = GetPetBondConfigByNum(kv.Key, kv.Value);
            if (cfg != null)
            {
                if (isMonster)
                {
                    buffIdList.Add(cfg.monsterbuffid);
                }
                else
                {
                    buffIdList.Add(cfg.buffid);
                }
            }
        }
        return buffIdList;
    }
}
