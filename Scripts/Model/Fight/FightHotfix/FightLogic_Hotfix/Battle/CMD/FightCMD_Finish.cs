using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle;
using Google.Protobuf;

public class FightCMD_Finish : FightCMDBase<BattleFrameParam_Finish>
{
    protected override void OnSetParam(params object[] data)
    {
        _frameParam.WinCamp = (int)data[0];
        _frameParam.IsGm = (bool)data[1];
    }

    protected override void OnSetParam(ByteString byteString)
    {
        _frameParam = BattleFrameParam_Finish.Parser.ParseFrom(byteString);
    }

    public override bool CanExcute(BattleLogic battleLogic)
    {
        if (_frameParam.IsGm)
        {
            return true;
        }
        if (battleLogic.IsClientBattle)
        {
            return true;
        }
        if (battleLogic.SelfCamp != _camp)
        {
            return false;
        }
        return _frameParam.WinCamp != (int)_camp && _frameParam.WinCamp != (int)WinCampEnum.Draw && _frameParam.WinCamp != (int)WinCampEnum.Null;
    }

    public override bool CheckExternalInput(BattleLogic battleLogic)
    {
        return true;
    }

    protected override void OnExcute(BattleLogic battleLogic)
    {
        battleLogic.OnFinish((WinCampEnum)_frameParam.WinCamp, false, _frameParam.IsGm);
    }
}
