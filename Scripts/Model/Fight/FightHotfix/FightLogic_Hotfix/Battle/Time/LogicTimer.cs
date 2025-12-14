using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
namespace FightLogic_Hotfix.Scripts.Battle
{
    public class LogicTimer
    {
        public enum State
        {
            Idle,
            Running,
            Killed,
            Completed
        }

        public string Layer { get; private set; }
        private Fix64 _timeSpan;
        private Action _onComplete;
        private bool _isAutoKill;
        private bool _isEndless;

        public Fix64 TimeElapsed { get; private set; }
        public Fix64 TimeLeft => _timeSpan - TimeElapsed;
        public bool IsRunComplete => TimeLeft <= Fix64.Zero && !_isEndless;

        private State _currentState = State.Idle;
        internal State CurrentState
        {
            get { return _currentState; }
            set
            {
                if (_currentState == value) return;

                _currentState = value;
                if (_currentState == State.Completed)
                {
                    _onComplete?.Invoke();

                    if (_isAutoKill)
                        _currentState = State.Killed;
                }
            }
        }

        public LogicTimer DelayAction(Fix64 timeSpan, Action action = null, string layer = null,
                bool autoStart = true)
        {
            var timer = SetLayer(layer).SetTimeSpan(timeSpan).SetOnComplete(action)
                .SetIsAutoKill(true);

            if (autoStart)
                timer.Run();

            return timer;
        }

        public LogicTimer Run()
        {
            CurrentState = State.Running;

            return this;
        }

        internal bool Update(Fix64 deltaTime)
        {
            if (CurrentState != State.Running) 
                return false;

            if (IsRunComplete)
            {
                CurrentState = State.Completed;
            }
            else
            {
                TimeElapsed += deltaTime;
            }
            return false;
        }

        /// <summary>
        /// Timer can be grouped by layer name and do some operate together
        /// </summary>
        public LogicTimer SetLayer(string layer)
        {
            Layer = layer;
            return this;
        }

        /// <summary>
        /// The time span for timer countdown, unit: second.
        /// </summary>
        public LogicTimer SetTimeSpan(Fix64 time)
        {
            _timeSpan = time;
            return this;
        }

        /// <summary>
        /// Action called when the state of timer set as 'Complete'
        /// </summary>
        public LogicTimer SetOnComplete(Action action)
        {
            _onComplete = action;
            return this;
        }

        /// <summary>
        /// Timer will killself when its state changed to 'Complete'
        /// </summary>
        public LogicTimer SetIsAutoKill(bool b)
        {
            _isAutoKill = b;
            return this;
        }
    }
}