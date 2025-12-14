using ETModel.Proto;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using CPE = ETModel.Proto.TheWarCellPropertyEnum;
using CTE = ETModel.Proto.TheWarCellTypeEnum;

public partial class WarTile : HexagonalRuleTile
{
    #region TileProperty
    [TileProperty(CPE.TwcpCellType, "地块类型")]
    public CTE TileType
    {
        get => (CTE)GetValueInt(CPE.TwcpCellType);
        set => SetValueInt(CPE.TwcpCellType, (int)value);
    }
    [TileProperty(CPE.TwcpIsBlock, "不可交互")]
    public bool IsBlock
    {
        get => GetValueBool(CPE.TwcpIsBlock);
        set => SetValueBool(CPE.TwcpIsBlock, value);
    }
    [TileProperty(CPE.TwcpLevel, "地块等级")]
    public int Level
    {
        get => GetValueInt(CPE.TwcpLevel);
        set => SetValueInt(CPE.TwcpLevel, value);
    }
    [TileProperty(CPE.TwcpPlayerSpawn, "是否作为玩家出生点", CTE.TwctFootHold)]
    public bool PlayerSpawn
    {
        get => GetValueBool(CPE.TwcpPlayerSpawn);
        set => SetValueBool(CPE.TwcpPlayerSpawn, value);
    }
    [TileProperty(CPE.TwcpSpawnGroupId, "出生点阵营分配ID", CTE.TwctFootHold)]
    public int SpawnGroupId
    {
        get => GetValueInt(CPE.TwcpSpawnGroupId);
        set => SetValueInt(CPE.TwcpSpawnGroupId, value);
    }
    [TileProperty(CPE.TwcpOccupierPlayerId, "当前占领玩家ID", CTE.TwctFootHold, false)]
    public long OccupierPlayerId
    {
        get => GetValueLong(CPE.TwcpOccupierPlayerId);
        set => SetValueLong(CPE.TwcpOccupierPlayerId, value);
    }
    [TileProperty(CPE.TwcpWarGoldEfficacy, "远征币挂机产出（每分钟）", CTE.TwctFootHold)]
    public float WarGoldEfficacy
    {
        get => GetValueFloat(CPE.TwcpWarGoldEfficacy);
        set => SetValueFloat(CPE.TwcpWarGoldEfficacy, value);
    }
    [TileProperty(CPE.TwcpStationTroopWgplus, "(作废)驻扎后货币效率加成（千分比）", CTE.TwctFootHold)]
    public long Resident_WG_Plus
    {
        get => GetValueLong(CPE.TwcpStationTroopWgplus);
        set => SetValueLong(CPE.TwcpStationTroopWgplus, value);
    }
    [TileProperty(CPE.TwcpCanStationTroop, "是否可驻扎", CTE.TwctFootHold)]
    public bool Residentable
    {
        get => GetValueBool(CPE.TwcpCanStationTroop);
        set => SetValueBool(CPE.TwcpCanStationTroop, value);
    }
    [TileProperty(CPE.TwcpStationTroopQuality, "驻扎魔灵品质最低要求", CTE.TwctFootHold)]
    public int ResidentQuality
    {
        get => GetValueInt(CPE.TwcpStationTroopQuality);
        set => SetValueInt(CPE.TwcpStationTroopQuality, value);
    }
    [TileProperty(CPE.TwcpIsDoorPointMode, "是否是开门资源产出模式", CTE.TwctFootHold, false)]
    public bool IsDoorPointMode
    {
        get => GetValueBool(CPE.TwcpIsDoorPointMode);
        set => SetValueBool(CPE.TwcpIsDoorPointMode, value);
    }
    [TileProperty(CPE.TwcpDpefficacy, "开门资源挂机产出（每分钟）", CTE.TwctFootHold)]
    public float Resident_DP_Efficacy
    {
        get => GetValueFloat(CPE.TwcpDpefficacy);
        set => SetValueFloat(CPE.TwcpDpefficacy, value);
    }
    [TileProperty(CPE.TwcpStationTroopDpplus, "(作废)驻扎后开门资源效率加成（千分比）", CTE.TwctFootHold)]
    public long Resident_DP_Plus
    {
        get => GetValueLong(CPE.TwcpStationTroopDpplus);
        set => SetValueLong(CPE.TwcpStationTroopDpplus, value);
    }
    [TileProperty(CPE.TwcpCrTowerLoadValue, "水晶塔当前开门资源装载量", CTE.TwctCrystalTower, false)]
    public int CrTowerLoadValue
    {
        get => GetValueInt(CPE.TwcpCrTowerLoadValue);
        set => SetValueInt(CPE.TwcpCrTowerLoadValue, value);
    }
    [TileProperty(CPE.TwcpCrTowerLoadMaxValue, "水晶塔开门资源总装载量", CTE.TwctCrystalTower)]
    public int CrTowerLoadMaxValue
    {
        get => GetValueInt(CPE.TwcpCrTowerLoadMaxValue);
        set => SetValueInt(CPE.TwcpCrTowerLoadMaxValue, value);
    }
    [TileProperty(CPE.TwcpCrTowerWgexchangeFactor, "远征币兑换比例(1:N)", CTE.TwctCrystalTower)]
    public float CrTower_WG_ExchangeFactor
    {
        get => GetValueFloat(CPE.TwcpCrTowerWgexchangeFactor);
        set => SetValueFloat(CPE.TwcpCrTowerWgexchangeFactor, value);
    }
    [TileProperty(CPE.TwcpHolyWaterExchangeFactor, "圣水兑换比例(1:N)", CTE.TwctCrystalTower)]
    public float CrTower_HolyWater_ExchangeFactor
    {
        get => GetValueFloat(CPE.TwcpHolyWaterExchangeFactor);
        set => SetValueFloat(CPE.TwcpHolyWaterExchangeFactor, value);
    }
    [TileProperty(CPE.TwcpCrTowerHostPortalPos, "关联传送门坐标", CTE.TwctCrystalTower)]
    public Vector2Int CrTowerHostPortalPos
    {
        get => GetValueVector2Int(CPE.TwcpCrTowerHostPortalPos);
        set => SetValueVector2Int(CPE.TwcpCrTowerHostPortalPos, value);
    }
    [TileProperty(CPE.TwcpPortalEnable, "传送门是否激活", CTE.TwctPortal)]
    public bool PortalEnable
    {
        get => GetValueBool(CPE.TwcpPortalEnable);
        set => SetValueBool(CPE.TwcpPortalEnable, value);
    }
    [TileProperty(CPE.TwcpPortalTarget, "传送门目标点", CTE.TwctPortal)]
    public Vector2Int PortalTarget
    {
        get => GetValueVector2Int(CPE.TwcpPortalTarget);
        set => SetValueVector2Int(CPE.TwcpPortalTarget, value);
    }
    [TileProperty(CPE.TwcpMasterCellPos, "主格子坐标", CTE.TwctNull, true, true)]
    public Vector2Int MasterCell
    {
        get => GetValueVector2Int(CPE.TwcpMasterCellPos);
        set => SetValueVector2Int(CPE.TwcpMasterCellPos, value);
    }
    [TileProperty(CPE.TwcpFightMakeCfgId, "FightMakeId", CTE.TwctFootHold)]
    public int FightMakeId
    {
        get => GetValueInt(CPE.TwcpFightMakeCfgId);
        set => SetValueInt(CPE.TwcpFightMakeCfgId, value);
    }
    [TileProperty(CPE.TwcpBattlingTarget, "战斗中玩家ID", CTE.TwctFootHold, false)]
    public long BattlingTargetId
    {
        get => GetValueLong(CPE.TwcpBattlingTarget);
        set => SetValueLong(CPE.TwcpBattlingTarget, value);
    }
    [TileProperty(CPE.TwcpDropItemCfgId, "掉落装备配置组id", CTE.TwctFootHold)]
    public int DropItemConfigId
    {
        get => GetValueInt(CPE.TwcpDropItemCfgId);
        set => SetValueInt(CPE.TwcpDropItemCfgId, value);
    }
    [TileProperty(CPE.TwcpOccupyMonsterNeedEnergy, "占据所需体力(PVE)", CTE.TwctFootHold)]
    public int OccMonsterNeedEnergy
    {
        get => GetValueInt(CPE.TwcpOccupyMonsterNeedEnergy);
        set => SetValueInt(CPE.TwcpOccupyMonsterNeedEnergy, value);
    }
    [TileProperty(CPE.TwcpOccupyPlayerNeedEnergy, "占据所需体力(PVP)", CTE.TwctFootHold)]
    public int OccPlayerNeedEnergy
    {
        get => GetValueInt(CPE.TwcpOccupyPlayerNeedEnergy);
        set => SetValueInt(CPE.TwcpOccupyPlayerNeedEnergy, value);
    }
    [TileProperty(CPE.TwcpValidPortalSourcePos, "是否联动传送门可占据状态", CTE.TwctFootHold)]
    public bool HasPortalSourcePos
    {
        get => GetValueBool(CPE.TwcpValidPortalSourcePos);
        set => SetValueBool(CPE.TwcpValidPortalSourcePos, value);
    }
    [TileProperty(CPE.TwcpPortalSourcePos, "联动传送门坐标", CTE.TwctFootHold)]
    public Vector2Int PortalSourcePos
    {
        get => GetValueVector2Int(CPE.TwcpPortalSourcePos);
        set => SetValueVector2Int(CPE.TwcpPortalSourcePos, value);
    }
    [TileProperty(CPE.TwcpBossMaxHp, "BOSS血量(大于0视为boss格子)", CTE.TwctBossFootHold)]
    public long BossMaxHp
    {
        get => GetValueLong(CPE.TwcpBossMaxHp);
        set => SetValueLong(CPE.TwcpBossMaxHp, value);
    }
    [TileProperty(CPE.TwcpBossCurrentHp, "BOSS当前血量", CTE.TwctBossFootHold)]
    public long BossCurrentMap
    {
        get => GetValueLong(CPE.TwcpBossCurrentHp);
        set => SetValueLong(CPE.TwcpBossCurrentHp, value);
    }
    [TileProperty(CPE.TwcpBossUnlockTargetPosFlag, "是否解锁目标格子Block状态", CTE.TwctBossFootHold)]
    public bool CanUnlockTargetPos
    {
        get => GetValueBool(CPE.TwcpBossUnlockTargetPosFlag);
        set => SetValueBool(CPE.TwcpBossUnlockTargetPosFlag, value);
    }
    [TileProperty(CPE.TwcpBossUnlockTargetPos, "指定解锁Block状态的格子坐标", CTE.TwctBossFootHold)]
    public Vector2Int UnlockTargetPos
    {
        get => GetValueVector2Int(CPE.TwcpBossUnlockTargetPos);
        set => SetValueVector2Int(CPE.TwcpBossUnlockTargetPos, value);
    }
    [TileProperty(CPE.TwcpSpawnOrder, "出生点分配顺序", CTE.TwctFootHold)]
    public int SpawnOrder
    {
        get => GetValueInt(CPE.TwcpSpawnOrder);
        set => SetValueInt(CPE.TwcpSpawnOrder, value);
    }
    [TileProperty(CPE.TwcpHolyWarterEfficacy, "圣水产出效率(每分钟)", CTE.TwctFootHold)]
    public float HolyWaterEfficacy
    {
        get => GetValueFloat(CPE.TwcpHolyWarterEfficacy);
        set => SetValueFloat(CPE.TwcpHolyWarterEfficacy, value);
    }
    [TileProperty(CPE.TwcpCellProtectTime, "占领后冷却时间(秒)", CTE.TwctFootHold)]
    public long CellProtectTime
    {
        get => GetValueLong(CPE.TwcpCellProtectTime);
        set => SetValueLong(CPE.TwcpCellProtectTime, value);
    }
    [TileProperty(CPE.TwcpOccCellWarScore, "占领可得积分", CTE.TwctFootHold)]
    public int OccWarScore
    {
        get => GetValueInt(CPE.TwcpOccCellWarScore);
        set => SetValue(CPE.TwcpOccCellWarScore, value);
    }
    [TileProperty(CPE.TwcpStationTroopBuffCfgIg, "驻扎加成配置组ID", CTE.TwctFootHold)]
    public int StationBuffPlus
    {
        get => GetValueInt(CPE.TwcpStationTroopBuffCfgIg);
        set => SetValueInt(CPE.TwcpStationTroopBuffCfgIg, value);
    }
    [TileProperty(CPE.TwcpCampProducEfficacyPlusHolyWater, "占领后阵营圣水挂机加成比例", CTE.TwctBossFootHold)]
    public float CampProducEfficacyPlus_HolyWater
    {
        get => GetValueFloat(CPE.TwcpCampProducEfficacyPlusHolyWater);
        set => SetValueFloat(CPE.TwcpCampProducEfficacyPlusHolyWater, value);
    }
    [TileProperty(CPE.TwcpCampProducEfficacyPlusWarGold, "占领后阵营远征币挂机加成比例", CTE.TwctBossFootHold)]
    public float CampProducEfficacyPlus_WarGold
    {
        get => GetValueFloat(CPE.TwcpCampProducEfficacyPlusWarGold);
        set => SetValueFloat(CPE.TwcpCampProducEfficacyPlusWarGold, value);
    }
    [TileProperty(CPE.TwcpCampProducEfficacyPlusDp, "占领后阵营开门资源挂机加成比例", CTE.TwctBossFootHold)]
    public float CampProducEfficacyPlus_Dp
    {
        get => GetValueFloat(CPE.TwcpCampProducEfficacyPlusDp);
        set => SetValueFloat(CPE.TwcpCampProducEfficacyPlusDp, value);
    }
    [TileProperty(CPE.TwcpStationTroopHolyWaterPlus, "(作废)驻扎后圣水挂机加成", CTE.TwctFootHold)]
    public float StationTroopHolyWaterEfficacyPlus
    {
        get => GetValueFloat(CPE.TwcpStationTroopHolyWaterPlus);
        set => SetValueFloat(CPE.TwcpStationTroopHolyWaterPlus, value);
    }
    [TileProperty(CPE.TwcpCellTag, "据点类型标记", CTE.TwctFootHold)]
    public WarCellTagFlag CellTag
    {
        get => (WarCellTagFlag)GetValueInt(CPE.TwcpCellTag);
        set => SetValueInt(CPE.TwcpCellTag, (int)value);
    }
    [TileProperty(CPE.TwcpBattleRewardId, "攻打格子奖励Id", CTE.TwctFootHold)]
    public int BattleRewardId
    {
        get => GetValueInt(CPE.TwcpBattleRewardId);
        set => SetValueInt(CPE.TwcpBattleRewardId, value);
    }
    [TileProperty(CPE.TwcpPvpFightMakeId, "PVP FightMakeId", CTE.TwctFootHold)]
    public int PVPFightMakeId
    {
        get => GetValueInt(CPE.TwcpPvpFightMakeId);
        set => SetValueInt(CPE.TwcpPvpFightMakeId, value);
    }
    [TileProperty(CPE.TwcpIsSelfCellStationed, "*已驻扎宠物的自己领地", CTE.TwctFootHold, false)]
    public bool IsSelfCellStationAnyPet
    {
        get => GetValueBool(CPE.TwcpIsSelfCellStationed);
        set => SetValueBool(CPE.TwcpIsSelfCellStationed, value);
    }
    #endregion

    /// <summary> 获得基类类型 </summary>
    /// <param name="subType"></param>
    /// <returns></returns>
    public HashSet<CTE> GetBaseType(CTE subType)
    {
        HashSet<CTE> baseType = new HashSet<CTE>();

        switch (subType)
        {
            case CTE.TwctBossFootHold: baseType.Add(CTE.TwctFootHold); break;
        }

        return baseType;
    }
}
