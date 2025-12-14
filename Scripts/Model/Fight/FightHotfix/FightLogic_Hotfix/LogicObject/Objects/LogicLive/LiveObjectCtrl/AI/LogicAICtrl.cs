using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI
{
    public class LogicAICtrl : LiveObjectCtrlBase
    {
        private bool _isEnable;
        private StateMachine _sm;
        public LogicAICtrl(LogicLiveObject logicObject) : base(logicObject)
        {
            _sm = new StateMachine(name: "AI");
            List<IState> stateList = new List<IState>();
            stateList.Add(new AIState_Init(LogicLiveObject));
            stateList.Add(new AIState_Idle(LogicLiveObject));
            stateList.Add(new AIState_Path(LogicLiveObject));
            stateList.Add(new AIState_Attack(LogicLiveObject));
            stateList.Add(new AIState_Dead(LogicLiveObject));
            stateList.Add(new AIState_Exception(LogicLiveObject));
            stateList.Add(new AIState_Fear(LogicLiveObject));
            stateList.Add(new AIState_Win(LogicLiveObject));
            _sm.Init(stateList);
        }

        protected override void OnDispose()
        {
            _sm.Destroy();
            _sm.PendingChangeState(null);
        }

        protected override void OnUpdate(Fix64 deltaTime)
        {
            if (_isEnable)
            {
                if (_sm != null)
                {
                    if (LogicLiveObject.IsDead)
                    {
                        _sm.ForceChangeState("AIState_Dead");
                    }
                    else if (LogicLiveObject.IsException)
                    {
                        _sm.ForceChangeState("AIState_Exception");
                    }
                    else if(LogicLiveObject.HasSpecialState(FightSpecialStateEnum.Fear))
                    {
                        _sm.ForceChangeState("AIState_Fear");
                    }
                    _sm.Update();
                }
            }
        }

        internal void Enable(bool isEnable)
        {
            _isEnable = isEnable;
            if (_sm != null)
            {
                if (isEnable)
                {
                    _sm.ForceChangeState<AIState_Init>();
                }
                else
                {
                    _sm.Destroy();
                    _sm.PendingChangeState(null);
                }
            }
        }

        public void ChangeToWinState()
        {
            _sm.ForceChangeState("AIState_Win");
        }

        public string CurStateName => _sm.CurrentStateName;
    }
}
