using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Data;

namespace FightLogic_Hotfix.Scripts.Battle.CMD
{
    public interface IFightCMD
    {
        CampEnum Camp { get; }
        BattleFrameTypeEnum FrameType { get; }
        void SetFrameType(BattleFrameTypeEnum type);
        void SetParam(CampEnum camp, params object[] data);
        void SetParam(BattleOperation operation);
        BattleOperation ToOperation();
        void Excuete(BattleLogic battleLogic, bool isReady);
        bool CanExcute(BattleLogic battleLogic);
        bool CheckExternalInput(BattleLogic battleLogic);
        void Dispose();
    }
}
