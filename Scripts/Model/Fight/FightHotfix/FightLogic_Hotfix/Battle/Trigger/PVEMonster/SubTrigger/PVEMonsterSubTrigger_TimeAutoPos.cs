using ETModel;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class MonsterTriggerData_TimeAutoPos : MonsterTriggerData_Base
{
    public Fix64 triggerTime;
}

public class PVEMonsterSubTrigger_TimeAutoPos : PVEMonsterSubTrigger_Base
{
    private Fix64 _totalTime;
    private Fix64 _tick;
    private readonly Fix64 TRIGGER_STEP = Fix64.One;

    private Fix64 _selectX;
    private Fix64 _selectZMin;
    private Fix64 _selectZMax;
    protected override void OnInit()
    {
        _totalTime = Fix64.Zero;
        _tick = Fix64.Zero;
        _selectX = _trigger.BattleLogic.MapComponent.Basement2PosX - (Fix64)2;
        _selectZMin = _trigger.BattleLogic.PathContext.StartPosZ + Fix64.One;
        _selectZMax = _trigger.BattleLogic.PathContext.EndPosZ - Fix64.One;
    }


    protected override void OnDispose()
    {
        
    }


    protected override void OnSetTriggerParam(MonsterTriggerData_Base triggerData, List<float> data)
    {
        if (data.Count > 0)
        {
            MonsterTriggerData_TimeAutoPos monsterData = triggerData as MonsterTriggerData_TimeAutoPos;
            monsterData.triggerTime = (Fix64)data[0];
        }
        else
        {
            Log.Error("怪物阵容参数配置错误！");
        }
    }

    protected override void OnIgnoreData(MonsterTriggerData_Base triggerData)
    {
        base.OnIgnoreData(triggerData);
        MonsterTriggerData_TimeAutoPos data = triggerData as MonsterTriggerData_TimeAutoPos;
        _totalTime = Fix64.Max(_totalTime, data.triggerTime);
    }

    protected override bool CanTrigger(MonsterTriggerData_Base triggerData)
    {
        MonsterTriggerData_TimeAutoPos data = triggerData as MonsterTriggerData_TimeAutoPos;
        return _totalTime >= data.triggerTime;
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        _totalTime += deltaTime;
        _tick += deltaTime;
        if (_tick >= TRIGGER_STEP)
        {
            _tick = Fix64.Zero;
            TryTrigger();
        }
    }

    /// <summary>
    /// 召唤位置
    ///     配置表填写按照时间刷怪时，怪物出现位置X坐标固定，固定为怪物基地X坐标位置-2。
    //      Y坐标会在一定范围内进行随机选择，随机范围为上下刷怪区域最大值向内-1。
    //      如刷怪区域为5到-5，则时间刷怪时怪物随机范围为4到-4。
    //      怪物位置被占用时：则向左边选取合适位置。（不会向右选取）
    /// </summary>
    /// <param name="triggerData"></param>
    /// <param name="pos"></param>
    /// <returns></returns>
    protected override bool AnalyzeMonsterPos(MonsterTriggerData_Base triggerData, out FixVector3 pos)
    {
        int petId = triggerData.petData.petCfgId;

        //Fix64 selectX = FightLogic.BattleLogic.SelfBattleLineX2Max;
        //LogicLiveObject frontMonster = FightLogic.BattleLogic.GetFrontPet(FightLogic.BattleLogic.EnemyCamp);
        //if(frontMonster != null)
        //{
        //    selectX = Fix64.Min(selectX, frontMonster.LogicPosX);
        //}

        pos = new FixVector3(_selectX, Fix64.Zero, _trigger.BattleLogic.Random.Range(_selectZMin, _selectZMax));

        IntVector2 tilePos = _trigger.BattleLogic.PathContext.GetTilePosByLogicPos(pos);
        Fix64 skillRange = PetConfigUtil.GetPetNormalSkillRange(petId);
        int skillTileRange = FightMapSetting.ViewSizeToTileSize(skillRange);
        int petTileSize = PetConfigUtil.GetPetTileSize(petId);
        int maxX = skillTileRange;
        int maxY = (_trigger.BattleLogic.PathContext.TileNumY - 1) / 2;
        byte[,] dynamicObatacle = _trigger.BattleLogic.PathContext.GetDynamicObstacle(null);
        IntVector2 selectTile;
        for (var i = 0; i < skillTileRange; i++)
        {
            for (var j = 0; j <= maxY; j++)
            {
                selectTile = new IntVector2(tilePos.x - i, tilePos.y - j);
                bool isWakable = _trigger.BattleLogic.PathContext.IsTileWalkable(selectTile, petTileSize, dynamicObatacle);
                if (isWakable)
                {
                    pos = _trigger.BattleLogic.PathContext.GetLogicPosByTilePos(selectTile);
                    return true;
                }

                selectTile = new IntVector2(tilePos.x - i, tilePos.y + j);
                isWakable = _trigger.BattleLogic.PathContext.IsTileWalkable(selectTile, petTileSize, dynamicObatacle);
                if (isWakable)
                {
                    pos = _trigger.BattleLogic.PathContext.GetLogicPosByTilePos(selectTile);
                    return true;
                }
            }
        }

        selectTile = new IntVector2(tilePos.x, tilePos.y);
        pos = _trigger.BattleLogic.PathContext.GetLogicPosByTilePos(selectTile);
        return true;
    }


}
