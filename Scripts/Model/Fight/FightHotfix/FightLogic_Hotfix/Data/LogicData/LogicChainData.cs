using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;

public class LogicChainData : LogicDataBase
{
    public int skillId;
    public int skillLv;
    public LogicLiveObject caster;
    public LogicLiveObject target;
    public ChainInfo chainInfo;
    public override LogicObjectType type => LogicObjectType.Chain;
}
