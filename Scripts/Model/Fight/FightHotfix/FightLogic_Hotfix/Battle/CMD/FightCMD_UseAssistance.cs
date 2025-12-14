using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle;
using Google.Protobuf;

public class FightCMD_UseAssistance : FightCMDBase<BattleFrameParam_UseAssistance>
{
    protected override void OnSetParam(params object[] data)
    {
    }

    protected override void OnSetParam(ByteString byteString)
    {
        _frameParam = BattleFrameParam_UseAssistance.Parser.ParseFrom(byteString);
    }

    protected override void OnExcute(BattleLogic battleLogic)
    {
        var playerCtrl = battleLogic.GetPlayer(_camp);
        playerCtrl?.UseAssistance();
    }

    public override bool CanExcute(BattleLogic battleLogic)
    {
        return true;
    }

    public override string ToString()
    {
        return "UseAssistance";
    }
}
