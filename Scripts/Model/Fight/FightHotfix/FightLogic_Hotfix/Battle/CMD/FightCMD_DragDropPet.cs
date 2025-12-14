using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Google.Protobuf;

namespace FightLogic_Hotfix.Scripts.Battle.CMD
{
    public class FightCMD_DragDropPet : FightCMDBase<BattleFrameParam_DragDropPet>
    {
        protected override void OnSetParam(params object[] data)
        {
            _frameParam.PetId = (string)data[0];
            _frameParam.Pos = ((FixVector3)data[1]).FixVToFightV();
        }

        protected override void OnSetParam(ByteString byteString)
        {
            _frameParam = BattleFrameParam_DragDropPet.Parser.ParseFrom(byteString);
        }

        protected override void OnExcute(BattleLogic battleLogic)
        {
            if (battleLogic.IsDropPetCDing(_camp))
                return;
            if (battleLogic.IsOnBattlePetLimit(_camp))
                return;
            LogicPetData cardData = battleLogic.GetRemainCard(_camp, _frameParam.PetId);
            if (cardData != null)
            {
                cardData.camp = _camp;
                cardData.pos = _frameParam.Pos.FightVToFixV();
                battleLogic.RemoveCard(_camp, cardData);
                var logicPet = battleLogic.CreateLogicObject(cardData);
                if (_camp == battleLogic.SelfCamp)
                {
                    battleLogic.EventComponent.Dispatch(ETModel.EventId.PetCardOnBattle, cardData);
                }

                battleLogic.EventComponent.Dispatch(ETModel.EventId.PetOnBattle, logicPet);
            }
        }

        public override bool CanExcute(BattleLogic battleLogic)
        {
            return battleLogic.IsReady;
        }

        public override string ToString()
        {
            return $"DragDropPet：{_frameParam.PetId}, Pos：{_frameParam.Pos.X}, {_frameParam.Pos.Y}";
        }
    }
}
