using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive
{
    public class LogicBasement : LogicLiveObject
    {
        private LogicBasementData _basementData;
        public LogicBasement(LogicObjectType objectType) : base(objectType)
        {
        }

        internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            base.OnSetData(battleLogic, logicData);
            _basementData = logicData as LogicBasementData;
        }

        protected override void CurHpChangeByType(Fix64 changeHp)
        {
            base.CurHpChangeByType(changeHp);
            if (Camp == BattleLogic.SelfCamp)
            {
                _battleLogic.EventComponent.Dispatch(ETModel.EventId.UpdateSelfBasementHp);
            }
            else
            {
                _battleLogic.EventComponent.Dispatch(ETModel.EventId.UpdateEnemyBasementHp);
            }
        }

        protected override void KillByType()
        {
            base.KillByType();
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.BasementBroken, Camp);
            //CastEvent(LogicObjectEvent.Animation, AnimationName.Dead);
        }

        public LogicBasementData BasementData => _basementData;

        public override bool IsSelectable => base.IsSelectable && !_battleLogic.HasOnBattlePet(Camp);
    }
}
