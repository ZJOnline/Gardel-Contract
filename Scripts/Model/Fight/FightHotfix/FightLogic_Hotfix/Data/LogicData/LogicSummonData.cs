using Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;

public class LogicSummonData : LogicLiveData
{
    /// <summary>
    /// 召唤者
    /// </summary>
    public LogicLiveObject caster;
    public int summonCfgId;

    public override LogicObjectType type => LogicObjectType.Summon;
}
