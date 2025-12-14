using FightLogic_Hotfix.Scripts.Core.FSM;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState
{
    public class AIState_Dead : State<LogicLiveObject>
    {
        public AIState_Dead(LogicLiveObject owner) : base(owner)
        {
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            Owner.StopPath();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void Update()
        {
            base.Update();
        }
    }
}
