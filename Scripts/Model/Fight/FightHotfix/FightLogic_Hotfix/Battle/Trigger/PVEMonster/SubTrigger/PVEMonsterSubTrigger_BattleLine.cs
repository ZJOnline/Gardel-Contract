using ETModel;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class MonsterTriggerData_BattleLine : MonsterTriggerData_Base
{
    public Fix64 battleLineX;
    public FixVector3 pos;
}

public class PVEMonsterSubTrigger_BattleLine : PVEMonsterSubTrigger_Base
{
    protected override void OnInit()
    {
        _trigger.BattleLogic.EventComponent.Regist(ETModel.EventId.UpdateBattleLinePos, TryTrigger);
        TryTrigger();
    }
    protected override void OnDispose()
    {
        _trigger.BattleLogic.EventComponent.UnRegist(ETModel.EventId.UpdateBattleLinePos, TryTrigger);
    }

    protected override void OnSetTriggerParam(MonsterTriggerData_Base triggerData, List<float> data)
    {
        if (data.Count > 2)
        {
            MonsterTriggerData_BattleLine monsterData = triggerData as MonsterTriggerData_BattleLine;
            monsterData.battleLineX = (Fix64)data[0];
            monsterData.pos = new FixVector3((Fix64)data[1], Fix64.Zero, (Fix64)data[2] * FightMapSetting.XZ_RATIO);
        }
        else
        {
            Log.Error("怪物阵容参数配置错误！");
        }
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {

    }

    protected override bool CanTrigger(MonsterTriggerData_Base triggerData)
    {
        MonsterTriggerData_BattleLine data = triggerData as MonsterTriggerData_BattleLine;
        return GetBattleLinePosX() >= data.battleLineX;
    }

    protected override bool AnalyzeMonsterPos(MonsterTriggerData_Base triggerData, out FixVector3 pos)
    {
        MonsterTriggerData_BattleLine data = triggerData as MonsterTriggerData_BattleLine;
        int tileSize = PetConfigUtil.GetPetTileSize(data.petData.petCfgId);
        if (!_trigger.BattleLogic.PathContext.GetNearWalkablePos(data.pos, tileSize, out pos))
        {
            pos = data.pos;
        }
        return true;
    }

    private Fix64 GetBattleLinePosX()
    {
        return _trigger.BattleLogic.SelfBattleLineX2;
    }

}
