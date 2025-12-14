using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.Skill;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState
{
    public class AIState_Attack : State<LogicLiveObject>
    {
        public AIState_Attack(LogicLiveObject owner) : base(owner)
        {
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            if (Owner.IsSkillExecuting)
                return;
            SkillReleaseData data = param as SkillReleaseData;
            Owner.StopPath();
            Owner.UseSkill(data);
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void Update()
        {
            base.Update();
            if (!Owner.IsSkillExecuting)
            {
                FSM.ForceChangeState<AIState_Init>();
            }
        }
    }
}
