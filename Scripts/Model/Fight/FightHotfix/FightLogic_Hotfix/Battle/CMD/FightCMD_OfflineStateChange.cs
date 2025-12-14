using ETModel.Proto;
using Google.Protobuf;
namespace FightLogic_Hotfix.Scripts.Battle.CMD
{
    public class FightCMD_OfflineStateChange : FightCMDBase<BattleFrameParam_OfflineStateChange>
    {
        public override bool CanExcute(BattleLogic battleLogic)
        {
            return true;
        }

        public override bool CheckExternalInput(BattleLogic battleLogic)
        {
            return true;
        }

        protected override void OnExcute(BattleLogic battleLogic)
        {
            battleLogic.SetOffline(_camp, _frameParam.IsOfflline);
        }

        protected override void OnSetParam(params object[] data)
        {
            _frameParam.IsOfflline = (bool)data[0];
        }

        protected override void OnSetParam(ByteString byteString)
        {
            _frameParam = BattleFrameParam_OfflineStateChange.Parser.ParseFrom(byteString);
        }
    }
}