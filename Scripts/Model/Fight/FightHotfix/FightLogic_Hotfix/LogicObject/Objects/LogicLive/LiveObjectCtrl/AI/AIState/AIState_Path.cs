using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState
{
    public class AIState_Path : State<LogicLiveObject>
    {
        private readonly Fix64 THINK_TIME_SPAN;
        private Fix64 _thinkTick;
        private int _thinkTimes;

        public AIState_Path(LogicLiveObject owner) : base(owner)
        {
            THINK_TIME_SPAN = (Fix64)LogicConfigManager.Instance.GameConfig.paththinkspan;
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            FixVector3 targetPos = (FixVector3)param;
            Owner.PathTo(targetPos);
            _thinkTick = THINK_TIME_SPAN;
            _thinkTimes = 0;
        }

        public override void OnExit()
        {
            base.OnExit();
            //Owner.StopPath();
        }

        public override void Update()
        {
            base.Update();
            if (Owner.IsPathing)
            {
                if (_thinkTick > Fix64.Zero)
                {
                    _thinkTick -= GameDefine.TimePerFrame;
                }
                else
                {
                    _thinkTick = THINK_TIME_SPAN;
                    Think();
                }
            }
            else
            {
                Think();
            }
        }

        private void Think()
        {
            _thinkTimes++;
            FSM.ForceChangeState<AIState_Init>();
        }
    }
}
