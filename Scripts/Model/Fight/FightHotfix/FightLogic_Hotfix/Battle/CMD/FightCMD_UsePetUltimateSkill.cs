using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle;
using Google.Protobuf;

public class FightCMD_UsePetUltimateSkill : FightCMDBase<BattleFrameParam_UsePetUltimateSkill>
{
    protected override void OnSetParam(params object[] data)
    {
        _frameParam.PetId = (string)data[0];
    }

    protected override void OnSetParam(ByteString byteString)
    {
        _frameParam = BattleFrameParam_UsePetUltimateSkill.Parser.ParseFrom(byteString);
    }

    protected override void OnExcute(BattleLogic battleLogic)
    {
        var liveObject = battleLogic.LogicObjectManager.GetPet(_frameParam.PetId);
        liveObject?.UseUltimateSkill();
    }
    public override bool CanExcute(BattleLogic battleLogic)
    {
        return battleLogic.IsReady && BattleDataConverter.IsVirtualFight(battleLogic.BattleSubType);
    }

    public override string ToString()
    {
        return $"UsePetUltimateSkill：{_frameParam.PetId}";
    }
}
