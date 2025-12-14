using ETHotfix.Proto;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using System.Linq;
/// <summary>
/// 服务端数据转客户端数据
/// </summary>
public static class FightDataUtil
{
    public static FightStartData WrapFightStartData(SC_EnterFight enterFightData, BattlePlayMode playModel = BattlePlayMode.None)
    {
        FightStartData data = new FightStartData();
        data.battleId = enterFightData.BattleId;
        if(playModel == BattlePlayMode.None)
        {
            data.playMode = enterFightData.SkipBattle ? BattlePlayMode.PureLogic : BattlePlayMode.Normal;
        }
        else
        {
            data.playMode = playModel;
        }
        data.camp = (CampEnum)enterFightData.Camp;
        data.battleType = (C_BattleTypeEnum)enterFightData.BattleType;
        data.battleSubType = (int)enterFightData.SubType;
        data.ruleType = GetRuleType(enterFightData.SubType);
        data.fightMakeId = enterFightData.FightMakeId;
        data.fightParams = enterFightData.FightParams;
        data.randSeed = enterFightData.RandSeed;
        data.monsterDynamicLvl = enterFightData.MonsterDiffLevel;
        //玩家数据
        data.playerInfoList = new List<C_BattlePlayerInfo>();
        for (var i = 0; i < enterFightData.PlayerInfo.Count; i++)
        {
            data.playerInfoList.Add(WrapBattlePlayerInfo(enterFightData, enterFightData.PlayerInfo[i]));
        }
        //阵营额外数据
        data.campExtendInfo = new Dictionary<CampEnum, C_CampExtendInfo>();
        data.campExtendInfo[CampEnum.Blue] = new C_CampExtendInfo();
        data.campExtendInfo[CampEnum.Red] = new C_CampExtendInfo();
        for (var i = 0; i < enterFightData.ExtendProp.Count; i++)
        {
            var extPro = enterFightData.ExtendProp[i];
            CampEnum camp = (CampEnum)extPro.Camp;
            WrapCampExtendInfo(data.campExtendInfo[camp], extPro);
        }
        //服务端没有宠物上场数量上限时，从配置中读取上限
        foreach (var extInfo in data.campExtendInfo.Values)
        {
            if (extInfo.OnBattlePetMaxNum == 0)
            {
                extInfo.OnBattlePetMaxNum = LogicConfigManager.Instance.GetExcelData<BattleSubTypeConfig>()["id"][data.battleSubType].battlepetlimit;
            }
        }

        //怪物剩余阵容
        data.remainMonsters = new Dictionary<string, C_BattleRemainPet>();
        for (var i = 0; i < enterFightData.RemainMonsters.Count; i++)
        {
            var remainMonster = enterFightData.RemainMonsters[i];
            data.remainMonsters.Add(remainMonster.PetId, WrapRemainPet(remainMonster));
        }
        return data;
    }

    private static BattleRuleEnum GetRuleType(BattleSubTypeEnum battleSubType)
    {
        switch (battleSubType)
        {
            case BattleSubTypeEnum.BsteActivityBoss:
            case BattleSubTypeEnum.BsteFestivalBoss:
                return BattleRuleEnum.ActivityBoss;
            default:
                return BattleRuleEnum.Normal;
        }
    }

    public static C_BattlePlayerInfo WrapBattlePlayerInfo(SC_EnterFight enterFightData, BattlePlayerInfo battlePlayerInfo)
    {
        C_BattlePlayerInfo playerInfo = new C_BattlePlayerInfo();
        playerInfo.playerBaseInfo = battlePlayerInfo.PlayerInfo.ToCPlayerBaseInfo();
        playerInfo.playerExtDataDict = WrapPlayerExtDataDict(battlePlayerInfo.PlayerExtData);
        playerInfo.camp = (CampEnum)battlePlayerInfo.Camp;
        playerInfo.playerSkillList = new List<PetSkillData>();
        for (var i = 0; i < battlePlayerInfo.PlayerSkillIdList.Count; i++)
        {
            var skill = battlePlayerInfo.PlayerSkillIdList[i];
            int skillId = skill.SkillId;
            int skillLevel = skill.SkillLv;
            if (skillId > 0 && skillLevel > 0)
            {
                PetSkillData petSkillData = new PetSkillData();
                petSkillData.skillId = skillId;
                petSkillData.skillLevel = skillLevel;
                playerInfo.playerSkillList.Add(petSkillData);
            }
        }
        playerInfo.petList = WrapBattlePetDataList(battlePlayerInfo.PetList, playerInfo.camp);
        playerInfo.friendHelpPets = WrapBattlePetDataList(battlePlayerInfo.FriendHelpPets, playerInfo.camp);
        playerInfo.isInternalAuto = IsInternalAuto(enterFightData, battlePlayerInfo);
        return playerInfo;
    }

    private static bool IsInternalAuto(SC_EnterFight enterFightData, BattlePlayerInfo battlePlayerInfo)
    {
        if (enterFightData.SkipBattle)
            return true;
        else
            return battlePlayerInfo.IsAuto;
    }

    public static Dictionary<int, long> WrapPlayerExtDataDict(PlayerExtDataDict dict)
    {
        Dictionary<int, long> extDataDic = new Dictionary<int, long>();
        if (dict != null)
        {
            for (int j = 0, count = dict.Keys.count; j < count; j++)
            {
                extDataDic.Add((int)dict.Keys[j], dict.Values[j]);
            }
        }
        return extDataDic;
    }

    public static PlayerBaseInfo ToPlayerBaseInfo(this C_PlayerBaseInfo cPlayerBaseInfo)
    {
        PlayerBaseInfo baseInfo = new PlayerBaseInfo();
        baseInfo.PlayerId = cPlayerBaseInfo.playerId;
        baseInfo.PlayerName = cPlayerBaseInfo.playerName;
        baseInfo.Level = cPlayerBaseInfo.level;
        baseInfo.Avatar = cPlayerBaseInfo.avatar;
        baseInfo.AvatarBorder = cPlayerBaseInfo.avatarBorder;
        baseInfo.AvatarBorderRank = cPlayerBaseInfo.avatarBorderRank;
        baseInfo.TitleId = cPlayerBaseInfo.titleId;
        baseInfo.PlayerNameId = cPlayerBaseInfo.playerNameId;
        return baseInfo;
    }

    public static C_PlayerBaseInfo ToCPlayerBaseInfo(this PlayerBaseInfo playerBaseInfo)
    {
        C_PlayerBaseInfo cPlayerBaseInfo = new C_PlayerBaseInfo();
        cPlayerBaseInfo.playerId = playerBaseInfo.PlayerId;
        cPlayerBaseInfo.playerName = playerBaseInfo.PlayerName;
        cPlayerBaseInfo.level = playerBaseInfo.Level;
        cPlayerBaseInfo.avatar = playerBaseInfo.Avatar;
        cPlayerBaseInfo.avatarBorder = playerBaseInfo.AvatarBorder;
        cPlayerBaseInfo.avatarBorderRank = playerBaseInfo.AvatarBorderRank;
        cPlayerBaseInfo.titleId = playerBaseInfo.TitleId;
        cPlayerBaseInfo.playerNameId = playerBaseInfo.PlayerNameId;
        cPlayerBaseInfo.newTitleId = playerBaseInfo.NewTitleId;
        return cPlayerBaseInfo;
    }


    private static List<LogicPetData> WrapBattlePetDataList(RepeatedField<BattlePetData> battlePetDataList, CampEnum camp)
    {
        LogicPetData petData;
        List<LogicPetData> list = new List<LogicPetData>();
        for (var i = 0; i < battlePetDataList.Count; i++)
        {
            petData = WrapBattlePetData(battlePetDataList[i], camp);
            if (petData != null)
            {
                list.Add(petData);
            }
        }
        return list;
    }
    private static LogicPetData WrapBattlePetData(BattlePetData battlePetData, CampEnum camp)
    {
        var propertyDic = WrapPetPropertyDict(battlePetData.PropDict);
        Fix64 curHpThousandRate = propertyDic[(int)PetProperty.CurrentHealth];
        if (curHpThousandRate <= Fix64.Zero)
        {
            return null;
        }
        else
        {
            LogicPetData petData = new LogicPetData();
            petData.petIndex = battlePetData.PetId;
            petData.camp = camp;
            petData.petCfgId = battlePetData.PetCfgId;
            petData.petLevel = battlePetData.PetLevel;
            petData.petRarity = battlePetData.PetRarity;
            petData.petEvolutionLvl = battlePetData.EvolveLv;
            petData.petUpLvl = battlePetData.Awake;
            petData.ability = battlePetData.Ability;
            petData.initBuffList = battlePetData.BuffList.ToList();
            petData.skillList = PetConfigUtil.GetPetSkillList(petData.petCfgId, petData.petLevel, petData.petEvolutionLvl);
            petData.initCurHpRate = curHpThousandRate / PropertyUtil.PROPERTY_RATE;
            petData.petType = battlePetData.PetType;
            PropertyUtil.AddPetProperty(petData.initProValueDic, petData.initProPersentDic, propertyDic);
            BattleDataConverter.ModifyPetDataByConfig(petData);
            return petData;
        }
    }

    public static void WrapCampExtendInfo(C_CampExtendInfo extInfo, ExtendProperty extPro)
    {
        if (extPro.PropDict != null)
        {
            extInfo.extendProp = WrapPetPropertyDict(extPro.PropDict);
        }

        if (extPro.BuffData != null)
        {
            DictList<int, int> buffDic = new DictList<int, int>();
            for (var j = 0; j < extPro.BuffData.Count; j++)
            {
                var buffData = extPro.BuffData[j];
                buffDic.SetValueByKey(buffData.BuffCfgId, buffData.BuffCount);
            }
            extInfo.extendBuff = buffDic;
        }

        extInfo.OnBattlePetMaxNum = extPro.BattlePetLimit;
    }

    public static C_BattleRemainPet WrapRemainPet(BattleRemainPet battleRemainPet)
    {
        C_BattleRemainPet remainPet = new C_BattleRemainPet();
        remainPet.petId = battleRemainPet.PetId;
        remainPet.camp = (CampEnum)battleRemainPet.Camp;
        remainPet.remainHpRate = (Fix64)battleRemainPet.RemainHpRate / PropertyUtil.PROPERTY_RATE;
        return remainPet;
    }

    public static BattleRemainPet C2S_WrapRemainPet(C_BattleRemainPet remainPet)
    {
        BattleRemainPet battleRemainPet = new BattleRemainPet();
        battleRemainPet.PetId = remainPet.petId;
        battleRemainPet.Camp = (int)remainPet.camp;
        battleRemainPet.RemainHpRate = (int)(remainPet.remainHpRate * PropertyUtil.PROPERTY_RATE);
        return battleRemainPet;
    }

    public static RepeatedField<BattleRemainPet> C2S_WrapRemainPetList(RepeatedField<C_BattleRemainPet> remainPetList)
    {
        RepeatedField<BattleRemainPet> list = new RepeatedField<BattleRemainPet>();
        for (var i = 0; i < remainPetList.Count; i++)
        {
            list.Add(C2S_WrapRemainPet(remainPetList[i]));
        }
        return list;
    }

    public static StatisticData ToStatisticData(this C_StatisticData cStatisticData)
    {
        StatisticData statisticData = new StatisticData();
        statisticData.Damage = (long)cStatisticData.damage;
        statisticData.Damaged = (long)cStatisticData.damaged;
        statisticData.Cure = (long)cStatisticData.cure;
        statisticData.Cured = (long)cStatisticData.cured;
        return statisticData;
    }

    public static Dictionary<int, Fix64> WrapPetPropertyDict(PetPropertyDict dict)
    {
        Dictionary<int, Fix64> propertyDic = new Dictionary<int, Fix64>();
        for (int j = 0, count = dict.Keys.count; j < count; j++)
        {
            propertyDic.Add((int)dict.Keys[j], (Fix64)dict.Values[j]);
        }
        return propertyDic;
    }

    public static CS_BattleResult GetBattleResult(BattleLogic battleLogic)
    {
        CS_BattleResult tos = new CS_BattleResult();
        if (battleLogic == null)
        {
            tos.BattleId = 0;
            tos.WinnerCamp = 0;
            tos.FightParams = new RepeatedField<FightParamDict>();
            tos.RemainPet = new RepeatedField<BattleRemainPet>();
            tos.EndFrame = 0;
        }
        else
        {
            tos.BattleId = battleLogic.BattleId;
            tos.WinnerCamp = battleLogic.WinCamp;
            tos.FightParams = battleLogic.ResultParam;
            tos.RemainPet = C2S_WrapRemainPetList(battleLogic.RemainPet);
            tos.EndFrame = battleLogic.FrameCount;
        }
        tos.IsGMEnd = false;
        tos.FightVersion = LogicConfigManager.Instance.JsonLoader.GetConfig<FightVersion>().version;
        tos.PlaybackVersion = LogicConfigManager.Instance.GameConfig.fightplaybackversion;
        BattleSubTypeConfig subTypeCfg = LogicConfigManager.Instance.GetExcelData<BattleSubTypeConfig>()["id"][battleLogic.BattleSubType];
        //只有支持回放的战斗上报战斗详情
        if (subTypeCfg.supportedplayback)
        {
            tos.StatisticData = GetBattleStatisticData(battleLogic);
        }
        else
        {
            tos.StatisticData = new BattleStatisticData();
        }
        return tos;
    }

    /// <summary>
    /// 获取战斗统计数据
    /// </summary>
    /// <returns></returns>
    public static BattleStatisticData GetBattleStatisticData(BattleLogic battleLogic)
    {
        BattleStatisticData data = new BattleStatisticData();
        if (battleLogic == null)
            return data;
        data.WinnerCamp = battleLogic.WinCamp;
        data.FightMakeId = battleLogic.FightMakeConfig.id;
        data.PlayerDataList = new RepeatedField<PlayerStatisticData>();

        for (var i = 1; i <= 2; i++)
        {
            CampEnum camp = (CampEnum)i;
            PlayerStatisticData playerData = new PlayerStatisticData();
            playerData.Camp = i;
            if (battleLogic.SelfCamp == camp)
            {
                playerData.PlayerBaseInfo = battleLogic.SelfPlayerBaseInfo.ToPlayerBaseInfo();
            }
            else
            {
                playerData.PlayerBaseInfo = battleLogic.EnemyPlayerBaseInfo.ToPlayerBaseInfo();
            }
            data.PlayerDataList.Add(playerData);

            playerData.PetDataList = new RepeatedField<PetStatisticData>();
            List<LogicPetData> petList = battleLogic.GetPetDataList(camp);
            for (var j = 0; j < petList.Count; j++)
            {
                var petData = petList[j];
                var petStaticsticData = new PetStatisticData();
                petStaticsticData.PetBookId = petData.petCfgId;
                petStaticsticData.PetLvl = petData.petLevel;
                petStaticsticData.PetRarity = petData.petRarity;
                petStaticsticData.StatisticData = battleLogic.GetStatisticData(petData.petIndex).ToStatisticData();
                playerData.PetDataList.Add(petStaticsticData);
            }

        }
        return data;
    }



    /// <summary>
    /// 是否是有胜利条件的战斗
    /// </summary>
    /// <param name="battleLogic"></param>
    /// <returns></returns>
    public static bool IsBattleCanWin(BattleLogic battleLogic)
    {
        if (battleLogic == null)
        {
            return true;
        }
        else
        {
            switch ((BattleSubTypeEnum)battleLogic.BattleSubType)
            {
                case BattleSubTypeEnum.BsteActivityBoss:
                    return false;
                default:
                    return true;
            }
        }
    }
}
