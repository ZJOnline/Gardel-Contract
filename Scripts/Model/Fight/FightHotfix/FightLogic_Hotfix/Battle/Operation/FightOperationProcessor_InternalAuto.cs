using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class FightOperationProcessor_InternalAuto : FightOperationProcessor_Auto
{
    public FightOperationProcessor_InternalAuto(BattleLogic battleLogic, CampEnum camp) : base(battleLogic, camp)
    {
    }

    protected override Fix64 RandomPosZ()
    {
        return _battleLogic.Random.Range(_battleLogic.PathContext.StartPosZ, _battleLogic.PathContext.EndPosZ);
    }

    protected override void OnSendCMD(IFightCMD fightCMD)
    {
        _battleLogic.UpdateAutoOp(fightCMD);
    }
}
