using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using GameClass;
using System.Collections.Generic;

public class ClientFightManager : GameDocManagerBase
{
    public override void Reset()
    {
    }

    #region 纯客户端战斗
    public void EnterFight(int fightMakeId, BattleSubTypeEnum subTypeEnum)
    {
        EnterFight(fightMakeId, (int)subTypeEnum);
    }
    public void EnterFight(int fightMakeId, int subType)
    {
        var data = GetClientFightStartData(fightMakeId, subType);
        GameDoc.FightManager.EnterFight(data);
    }

    private FightStartData GetClientFightStartData(int fightMakeId, int subType)
    {
        FightStartData fightStartData = new FightStartData();
        fightStartData.isClientBattle = true;
        fightStartData.battleId = 1;
        fightStartData.camp = CampEnum.Blue;
        fightStartData.battleType = C_BattleTypeEnum.PVE;
        fightStartData.battleSubType = subType;
        fightStartData.fightMakeId = fightMakeId;
        fightStartData.randSeed = 1;
        fightStartData.playerInfoList = GetPlayerInfos();
        return fightStartData;
    }

    private List<C_BattlePlayerInfo> GetPlayerInfos()
    {
        var list = new List<C_BattlePlayerInfo>();
        list.Add(GetPlayerInfo(CampEnum.Blue));
        return list;
    }

    private C_BattlePlayerInfo GetPlayerInfo(CampEnum camp)
    {
        var playerInfo = new C_BattlePlayerInfo();
        playerInfo.camp = CampEnum.Blue;
        playerInfo.playerBaseInfo = GetPlayerBaseInfo(camp);
        playerInfo.petList = GetPetList(camp);
        playerInfo.playerSkillList = GetPlayerSkillList();
        return playerInfo;
    }

    private C_PlayerBaseInfo GetPlayerBaseInfo(CampEnum camp)
    {
        var baseInfo = new C_PlayerBaseInfo();
        baseInfo.playerId = GameDoc.PlayerManager.PlayerId;
        baseInfo.playerName = GameDoc.PlayerManager.PlayerName;
        baseInfo.level = GameDoc.PlayerManager.PlayerLv;
        baseInfo.avatar = GameDoc.PlayerManager.AvatarId;
        baseInfo.avatarBorder = GameDoc.PlayerManager.AvatarBorderId;
        return baseInfo;
    }

    private List<LogicPetData> GetPetList(CampEnum camp)
    {
        var list = new List<LogicPetData>();
        var teamInfo = GameDoc.PrepareWarManager.GetInfoByTeamNum(TeamNumEnum.TneTeam1);
        if (teamInfo != null)
        {
            for (var i = 0; i < teamInfo.PetMap.Count; i++)
            {
                var petPos = teamInfo.PetMap[i];
                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petPos.PetIdx);
                if (petInfo != null)
                {
                    list.Add(GetPet(petInfo, i + 1));
                }
            }
        }
        return list;
    }

    private LogicPetData GetPet(PetInfo petInfo, int index)
    {
        PetBaseProperties petCfg = petInfo.PetConfig;
        var logicPetData = new LogicPetData();
        logicPetData.petIndex = (-index).ToString();
        logicPetData.petCfgId = petCfg.petid;
        logicPetData.spineCfgId = petCfg.petid;
        logicPetData.petLevel = petInfo.Level;
        logicPetData.petRarity = petInfo.Rarity;
        logicPetData.skillList = PetConfigUtil.GetPetSkillList(petCfg.petid, logicPetData.petLevel, 0);
        BattleDataConverter.ModifyPetDataByConfig(logicPetData);

        logicPetData.initCurHpRate = Fix64.One;
        PropertyUtil.AddPetProperty(logicPetData.initProValueDic, logicPetData.initProPersentDic, petInfo.SumProperty);
        logicPetData.property = PropertyUtil.GetFinalAttribute(logicPetData.initProValueDic, logicPetData.initProPersentDic);
        return logicPetData;
    }

    private List<PetSkillData> GetPlayerSkillList()
    {
        List<PetSkillData> list = new List<PetSkillData>();
        var teamInfo = GameDoc.PrepareWarManager.GetInfoByTeamNum(TeamNumEnum.TneTeam1);
        if (teamInfo != null)
        {
            if (teamInfo.LinkSkillId1 > 0)
                list.Add(GetPlayerSkill(teamInfo.LinkSkillId1));
            if (teamInfo.LinkSkillId2 > 0)
                list.Add(GetPlayerSkill(teamInfo.LinkSkillId2));
        }
        return list;
    }

    private PetSkillData GetPlayerSkill(int skillId)
    {
        PetSkillData data = new PetSkillData();
        data.skillId = skillId;
        data.skillLevel = GameDoc.PlayerManager.GetSkillLvl(skillId);
        return data;
    }
    #endregion


    #region 第一场假战斗
    public void EnterEditVirtualFight(int virtualFightId)
    {
        BattleSubTypeEnum subType = BattleSubTypeEnum.BsteVirtualFightEdit;
        var data = GetVirtualFightStartData(virtualFightId);
        data.battleSubType = (int)subType;
        data.playMode = BattlePlayMode.Normal;
        GameDoc.FightManager.EnterFight(data);
    }

    public void EnterVirtualFight(int virtualFightId)
    {
        EventManager.Dispatch(HotfixEventId.EnterVirtualFight);
        BattleSubTypeEnum subType = BattleSubTypeEnum.BsteVirtualFight;
        var data = GetVirtualFightStartData(virtualFightId);
        data.battleSubType = (int)subType;
        data.playMode = BattlePlayMode.ClientPlayback;
        data.SetKeyFrames(BattleDataConverter.GetVirtualFightOperation(virtualFightId));
        GameDoc.FightManager.EnterFight(data);
    }

    public void ExitVirtualFight()
    {
        TargetManager.GoToView(TargetView.MainLine);
    }

    private FightStartData GetVirtualFightStartData(int virtualFightId)
    {
        VirtualFightConfig fightConfig = GameDocument.Instance.ExcelLoader.GetExcelData<VirtualFightConfig>()["id"][virtualFightId];
        FightStartData fightStartData = new FightStartData();
        fightStartData.isClientBattle = true;
        fightStartData.battleId = 1;
        fightStartData.camp = CampEnum.Blue;
        fightStartData.battleType = C_BattleTypeEnum.PVE;
        fightStartData.fightMakeId = fightConfig.fightmakeid;
        fightStartData.randSeed = 1;
        fightStartData.playerInfoList = GetVirtualPlayerInfos(fightConfig);
        fightStartData.virtualFightId = virtualFightId;
        return fightStartData;
    }

    private List<C_BattlePlayerInfo> GetVirtualPlayerInfos(VirtualFightConfig fightConfig)
    {
        var list = new List<C_BattlePlayerInfo>();
        list.Add(GetVirtualPlayerInfo(fightConfig, CampEnum.Blue));
        list.Add(GetVirtualPlayerInfo(fightConfig, CampEnum.Red));
        return list;
    }

    private C_BattlePlayerInfo GetVirtualPlayerInfo(VirtualFightConfig fightConfig, CampEnum camp)
    {
        var playerInfo = new C_BattlePlayerInfo();
        playerInfo.camp = camp;
        playerInfo.playerBaseInfo = GetVirtualPlayerBaseInfo(fightConfig, camp);
        playerInfo.petList = GetVirtualPetList(fightConfig, camp);
        return playerInfo;
    }

    private C_PlayerBaseInfo GetVirtualPlayerBaseInfo(VirtualFightConfig fightConfig, CampEnum camp)
    {
        var baseInfo = new C_PlayerBaseInfo();
        if (camp == CampEnum.Blue)
        {
            baseInfo.playerId = GameDocument.Instance.PlayerManager.PlayerId;
            baseInfo.playerName = GameDocument.Instance.PlayerManager.PlayerName;
            baseInfo.level = fightConfig.selflevel;
            baseInfo.avatar = fightConfig.selfavatar;
            baseInfo.avatarBorder = fightConfig.selfavatarborder;
        }
        else
        {
            baseInfo.playerId = "-1";
            baseInfo.playerName = GameDocument.Instance.StrLib[fightConfig.enemyname];
            baseInfo.level = fightConfig.enemylevel;
            baseInfo.avatar = fightConfig.enemyavatar;
            baseInfo.avatarBorder = fightConfig.enemyavatarborder;
        }
        return baseInfo;
    }

    private List<LogicPetData> GetVirtualPetList(VirtualFightConfig fightConfig, CampEnum camp)
    {
        var list = new List<LogicPetData>();
        var pets = camp == CampEnum.Blue ? fightConfig.selfpets : fightConfig.enemypets;
        for (var i = 0; i < pets.Count; i++)
        {
            int configId = pets[i];
            VirtualFightPet clientPetCfg = GameDocument.Instance.ExcelLoader.GetExcelData<VirtualFightPet>()["id"][configId];
            if (clientPetCfg.triggerparam[0] < 0)
            {
                list.Add(BattleDataConverter.GetVirtualPet(clientPetCfg, camp));
            }
        }
        return list;
    }
    #endregion
}
