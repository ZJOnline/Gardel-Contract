using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;
using PetClass = FightLogic_Hotfix.Scripts.Skill.PetClass;



public abstract class FightOperationProcessor_Auto : FightOperationProcessor
{
    private readonly Fix64 TriggerInterval = LogicConfigManager.Instance.GameConfig.autofighttimeinterval;
    private readonly Fix64 SpaceWidth = LogicConfigManager.Instance.GameConfig.autofightspacewidth;
    private readonly Fix64 ShortRangeWidth = LogicConfigManager.Instance.GameConfig.autofightshortrangewidth;
    private Fix64 _tick;
    private int _sign;

    public FightOperationProcessor_Auto(BattleLogic battleLogic, CampEnum camp) : base(battleLogic, camp)
    {
        _tick = Fix64.Zero;
        _sign = _camp == CampEnum.Blue ? 1 : -1;
        //InitAutoRuleList();
    }

    public void Update(Fix64 deltaTime)
    {
        if (CheckUpdateAutoTrigger())
        {
            UpdateAutoTrigger(deltaTime);
        }
    }

    protected virtual bool CheckUpdateAutoTrigger()
    {
        return _isEnable && !_battleLogic.IsFinish && _battleLogic.IsReady && !IsInCDing() && _battleLogic.CanDropPet(_camp);
    }

    private void UpdateAutoTrigger(Fix64 deltaTime)
    {
        _tick += deltaTime;
        if (_tick > TriggerInterval)
        {
            _tick = Fix64.Zero;
            Trigger();
        }
    }

    private void Trigger()
    {
        LogicPetData selectPetData = SelectPet();
        PlacePet(selectPetData);
    }

    private LogicPetData SelectPet()
    {
        List<LogicPetData> list = _battleLogic.GetRemainCards(_camp);
        if (list == null)
            return null;
        int count = list.Count;
        if (count == 0)
            return null;
        LogicPetData selectData = null;
        for (var i = 0; i < count; i++)
        {
            selectData = list[i];
            if (CheckPetValidate(selectData.petIndex))
            {
                return selectData;
            }
        }
        return null;
    }

    protected virtual bool CheckPetValidate(string petIndex)
    {
        return true;
    }

    private bool PlacePet(LogicPetData battlePetData)
    {
        if (battlePetData == null)
            return false;
        PetBaseProperties petConfig = PetConfigUtil.GetPetConfig(battlePetData.petCfgId);
        PetAttackType attackType = (PetAttackType)petConfig.attacktype;
        switch (attackType)
        {
            case PetAttackType.ShortRange:
                return PlaceShortRangePet(battlePetData);
            case PetAttackType.LongRange:
                return PlaceLongRangePet(battlePetData);
        }
        return false;
    }

    private bool PlaceShortRangePet(LogicPetData battlePetData)
    {
        LogicLiveObject frontEnemyPet = _battleLogic.GetFrontEnemyPet(_camp);
        PetBaseProperties petCfg = LogicConfigManager.Instance.PetBaseProperties_petid[battlePetData.petCfgId];
        PetClass petClass = (PetClass)petCfg.petclass;
        Fix64 logicPosZ;
        if (petClass == PetClass.Tank)
        {
            logicPosZ = frontEnemyPet == null ? Fix64.Zero : frontEnemyPet.LogicPosZ;
        }
        else
        {
            logicPosZ = RandomPosZ();
        }
        Fix64 battleLine2X = _battleLogic.GetBattleLineX2(_camp);
        Fix64 shortRangeXEnd = battleLine2X - (SpaceWidth * _sign);
        Fix64 shortRangeXBegin = shortRangeXEnd - (ShortRangeWidth * _sign);
        return TryPlacePetInRange(_camp, battlePetData.petCfgId, battlePetData.petIndex, shortRangeXBegin, shortRangeXEnd, logicPosZ);
    }

    private bool PlaceLongRangePet(LogicPetData battlePetData)
    {
        LogicLiveObject frontEnemyPet = _battleLogic.GetFrontEnemyPet(_camp);
        Fix64 logicPosZ = RandomPosZ();
        Fix64 battleLine2X = _battleLogic.GetBattleLineX2(_camp);
        Fix64 longRangeXEnd = battleLine2X - ((SpaceWidth + ShortRangeWidth) * _sign);
        Fix64 longRangeXBegin = _battleLogic.GetBattleLineX1(_camp);
        return TryPlacePetInRange(_camp, battlePetData.petCfgId, battlePetData.petIndex, longRangeXBegin, longRangeXEnd, logicPosZ);
    }

    protected abstract Fix64 RandomPosZ();

    private bool TryPlacePetInRange(CampEnum camp, int petCfgId, string petIndex, Fix64 xBegin, Fix64 xEnd, Fix64 z)
    {
        int tilePosY = _battleLogic.PathContext.GetTileYByLogicZ(z);
        int tilePosXBegin = _battleLogic.PathContext.GetTileXByLogicX(xBegin);
        int tilePosXEnd = _battleLogic.PathContext.GetTileXByLogicX(xEnd);
        int petTileSize = PetConfigUtil.GetPetTileSize(petCfgId);
        int realTilePosXBegin = tilePosXBegin + (petTileSize * _sign);
        int realTilePosXEnd = tilePosXEnd - (petTileSize * _sign);
        if (_battleLogic.MirrorComponent.IsGreaterByCamp(camp, realTilePosXEnd, realTilePosXBegin))
        {
            byte[,] dynamicObatacle = _battleLogic.PathContext.GetDynamicObstacle(null);
            int maxY = _battleLogic.PathContext.TileNumY;
            int y;
            for (var i = realTilePosXEnd; _battleLogic.MirrorComponent.IsGreaterByCamp(camp, i, realTilePosXBegin); i -= _sign)
            {
                for (var j = 0; j < maxY; j++)
                {
                    y = tilePosY - j;
                    if (y >= 0)
                    {
                        if (TryPlacePet(i, y, petIndex, petTileSize, dynamicObatacle))
                        {
                            return true;
                        }
                    }

                    y = tilePosY + j;
                    if (y < maxY)
                    {
                        if (TryPlacePet(i, y, petIndex, petTileSize, dynamicObatacle))
                        {
                            return true;
                        }
                    }
                }
            }
        }

        Fix64 posX = _battleLogic.GetBattleLineX1(_camp) + _sign;
        Fix64 posZ = Fix64.Clamp(z, _battleLogic.PathContext.StartPosZ + 1, _battleLogic.PathContext.EndPosZ - 1);
        FixVector3 pos = new FixVector3(posX, Fix64.Zero, posZ);
        DoDropPet(petIndex, pos);
        return false;
    }

    private bool TryPlacePet(int tileX, int tileY, string petIndex, int petTileSize, byte[,] dynamicObatacle)
    {
        IntVector2 tilePos = new IntVector2(tileX, tileY);
        bool isWakable = _battleLogic.PathContext.IsTileWalkable(tilePos, petTileSize, dynamicObatacle);
        if (isWakable)
        {
            FixVector3 pos = _battleLogic.PathContext.GetLogicPosByTilePos(tilePos);
            DoDropPet(petIndex, pos);
            return true;
        }
        return false;
    }






    //private int _curRuleIndex;
    //private static List<AutoOpRuleData> AutoRuleList = new List<AutoOpRuleData>();

    //private void InitAutoRuleList()
    //{
    //    if (AutoRuleList.Count == 0)
    //    {
    //        AddNormalAutoRule(PetClass.Tank, 1, new List<PetClass>() { PetClass.Tank, PetClass.Warrior });
    //        AddNormalAutoRule(PetClass.Shooter, 1, new List<PetClass>() { PetClass.Shooter, PetClass.Support });
    //        AddNormalAutoRule(PetClass.Warrior, 1, new List<PetClass>() { PetClass.Warrior, PetClass.Tank });
    //        AddNormalAutoRule(PetClass.Support, 1, new List<PetClass>() { PetClass.Support, PetClass.Shooter });
    //        AddNormalAutoRule(PetClass.Tank, 3, new List<PetClass>() { PetClass.Tank, PetClass.Warrior });
    //        AddNormalAutoRule(PetClass.Shooter, 4, new List<PetClass>() { PetClass.Shooter, PetClass.Support });
    //        AddNormalAutoRule(PetClass.Warrior, 4, new List<PetClass>() { PetClass.Tank, PetClass.Warrior });
    //        AddNormalAutoRule(PetClass.Support, 3, new List<PetClass>() { PetClass.Support, PetClass.Shooter });
    //        AddRandomAutoRule();
    //    }
    //}

    //private void AddNormalAutoRule(PetClass existPetClass, int existPetNum, List<PetClass> autoPlacePetClassList)
    //{
    //    AutoOpRuleData data = new AutoOpRuleData();
    //    data.autoType = AutoOpType.Normal;
    //    data.existPetClass = existPetClass;
    //    data.existPetNum = existPetNum;
    //    data.autoPlacePetClassList = autoPlacePetClassList;
    //    AutoRuleList.Add(data);
    //}

    //private void AddRandomAutoRule()
    //{
    //    AutoOpRuleData data = new AutoOpRuleData();
    //    data.autoType = AutoOpType.Random;
    //    AutoRuleList.Add(data);
    //}


    //private void Trigger()
    //{
    //    List<LogicPetData> list = _battleLogic.GetRemainCards(_camp);
    //    if (list == null || list.Count == 0)
    //        return;

    //    if (_curRuleIndex >= AutoRuleList.Count)
    //    {
    //        _curRuleIndex = 0;
    //    }

    //    LogicPetData selectPetData;
    //    for (var k = _curRuleIndex; k < AutoRuleList.Count; k++)
    //    {
    //        _curRuleIndex++;
    //        AutoOpRuleData ruleData = AutoRuleList[k];
    //        if (ruleData.autoType == AutoOpType.Normal)
    //        {
    //            selectPetData = SelectPetByNormal(ruleData);
    //        }
    //        else
    //        {
    //            selectPetData = SelectPetByRandom(ruleData);
    //        }
    //        if (selectPetData != null && PlacePet(selectPetData))
    //        {
    //            break;
    //        }
    //    }
    //}

    //private LogicPetData SelectPetByNormal(AutoOpRuleData ruleData)
    //{
    //    Fix64 battleLine2X = _battleLogic.GetBattleLineX2(_camp);
    //    Fix64 shortRangeXEnd = battleLine2X - (SpaceWidth * _sign);
    //    Fix64 shortRangeXBegin = shortRangeXEnd - (ShortRangeWidth * _sign);
    //    Fix64 longRangeXEnd = battleLine2X - ((SpaceWidth + ShortRangeWidth) * _sign);
    //    Fix64 longRangeXBegin = _battleLogic.GetBattleLineX1(_camp);


    //    LogicPet logicPet;
    //    bool isMatch = true; //满足条件刷新，不满足跳过
    //    int existNum = 0;
    //    //判断区域类是否存在一定数量某类型宠物
    //    LogicLiveObject liveObject;
    //    for (int i = 0, count = _battleLogic.AllLiveObjects.Count; i < count; i++)
    //    {
    //        liveObject = _battleLogic.AllLiveObjects.GetValueByIndex(i);
    //        if (liveObject.Camp == _camp && liveObject.LogicObjectType == LogicObjectType.Pet)
    //        {
    //            logicPet = liveObject as LogicPet;
    //            if (logicPet.PetClass == ruleData.existPetClass)
    //            {
    //                existNum++;
    //                if (existNum >= ruleData.existPetNum)
    //                {
    //                    isMatch = false;
    //                    break;
    //                }
    //            }
    //        }
    //    }

    //    //满足条件刷新宠物
    //    if (isMatch)
    //    {
    //        for (var i = 0; i < ruleData.autoPlacePetClassList.Count; i++)
    //        {
    //            PetClass selectClass = ruleData.autoPlacePetClassList[i];
    //            LogicPetData battlePetData = _battleLogic.GetRemainCardByClass(_camp, selectClass);
    //            if (battlePetData != null)
    //            {
    //                return battlePetData;
    //            }
    //        }
    //    }

    //    return null;
    //}

    //private LogicPetData SelectPetByRandom(AutoOpRuleData ruleData)
    //{
    //    List<LogicPetData> list = _battleLogic.GetRemainCards(_camp);
    //    return list[0];
    //}
}



//public enum AutoOpType
//{
//    Normal,
//    Random,
//}

//public class AutoOpRuleData
//{
//    public AutoOpType autoType;
//    public PetClass existPetClass;//存在的伙伴类型
//    public int existPetNum;//存在伙伴类型数量(如果小于此数量，则刷宠物）

//    public List<PetClass> autoPlacePetClassList;
//}