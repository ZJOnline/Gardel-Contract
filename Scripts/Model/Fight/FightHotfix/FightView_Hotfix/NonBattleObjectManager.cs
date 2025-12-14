using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using FightLogic_Hotfix.Scripts.Data.LogicData;

public class NonBattleObjectManager : Singleton<NonBattleObjectManager>
{
    private BattleLogic _battleLogic;
    public NonBattleObjectManager()
    {
        _battleLogic = new BattleLogic();
        _battleLogic.SetRandSeed(1);
    }

    public UnitBase CreateUnit(LogicDataBase data)
    {
        var logicObject = _battleLogic.CreateLogicObject(data);
        var unitBase = UnitManager.Instance.CreateUnit(logicObject, null, UnitKind.NonBattle);
        return unitBase;
    }

    public UnitUIModel CreateUIModel(int spineId)
    {
        LogicUIModelData uiModelData = new LogicUIModelData();
        uiModelData.spineCfgId = spineId;
        uiModelData.camp = FightLogic_Hotfix.Scripts.Data.CampEnum.Blue;
        UnitUIModel model = CreateUnit(uiModelData) as UnitUIModel;
        return model;
    }

    public UnitUIModel CreateBrightZModel(int spineId)
    {
        UnitUIModel model = CreateUIModel(spineId);
        model.BrightZOn();
        return model;
    }

    public void DisposeUIModel(UnitUIModel model)
    {
        model?.LogicObject?.OnDispose();
        model?.Dispose();
        model = null;
    }
}
