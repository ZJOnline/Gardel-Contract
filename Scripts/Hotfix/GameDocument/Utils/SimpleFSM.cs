using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    public class SimpleFSM<StateEnum> where StateEnum : Enum
    {
        private StateEnum m_currentState;
        public StateEnum State
        {
            get => m_currentState;
            set
            {
                if (m_currentState.Equals(value)) return;

                var oldState = m_currentState;
                m_currentState = value;
                RaiseStateEvent(oldState, value);
            }
        }

        public delegate ETTask OnStateExitHandle(StateEnum state, StateEnum newState);
        public delegate void OnStateEnterHandle(StateEnum state);
        public event OnStateExitHandle OnStateExit;
        public event OnStateEnterHandle OnStateEnter;

        private async void RaiseStateEvent(StateEnum oldState, StateEnum newState)
        {
            if (OnStateExit != null)
                await OnStateExit.Invoke(oldState, newState);
            OnStateEnter?.Invoke(newState);
        }

        public SimpleFSM(StateEnum defaultState)
        {
            m_currentState = defaultState;
        }

        public void ResetState(StateEnum state)
        {
            m_currentState = state;
        }
    }
}
