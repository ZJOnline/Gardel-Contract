using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Debug = UnityEngine.Debug;

namespace GPCommon
{
    public static class TimerExtension
    {
        public static bool IsRunning(this Timer timer)
        {
            return timer != null && timer.CurrentState == Timer.State.Running;
        }

        public static void TryKill(this Timer timer)
        {
            if (timer == null || timer.CurrentState == Timer.State.Killed) return;

            TimerManager.Instance.KillTimer(timer);
        }

        public static TaskAwaiter<Timer.State> GetAwaiter(this Timer timer)
        {
            var tcs = new TaskCompletionSource<Timer.State>();

            timer.SetOnStateChanged((s, t) =>
            {
                if (s == Timer.State.Completed || s == Timer.State.Killed)
                    tcs.TrySetResult(s);
            });

            return tcs.Task.GetAwaiter();
        }
    }

    public class TimerManager : MonoBehaviour
    {
        internal static TimerManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("[TimerManager]");
                    DontDestroyOnLoad(go);

                    _instance = go.AddComponent<TimerManager>();
                }

                return _instance;
            }
            private set { _instance = value; }
        }

        private readonly List<Timer> _currentList = new List<Timer>();
        private readonly List<Timer> _pendingDelete = new List<Timer>();

        private double _leaveFocusTimestamp;
        private float _sleepDuration = 0f;
        private static TimerManager _instance;

        public List<Timer> GetCurrentList()
        {
            return _currentList;
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus)
            {
                // Figure out sleep duration
                _sleepDuration = (float) (DateTimeUtils.NowDateTimestampInSec - _leaveFocusTimestamp);

                // Apply sleep duration to timers which want count sleep time
                _currentList.Where(x => x.IsCountSleepTime).ToList().ForEach(x => x.Update(_sleepDuration));
            }
            else
            {
                _leaveFocusTimestamp = DateTimeUtils.NowDateTimestampInSec;
            }
        }

        internal void AddTimer(Timer timer)
        {
            _currentList.Add(timer);
        }

        internal void KillTimer(Timer timer)
        {
            timer.CurrentState = Timer.State.Killed;
            _pendingDelete.Add(timer);
        }

        internal void KillTimerByLayer(string layer)
        {
            _currentList.ForEach(x =>
            {
                if (x.Layer == layer)
                    KillTimer(x);
            });
        }

        void Update()
        {
            // Process timer update
            var deltaTime = Time.deltaTime;

            var c = _currentList.Count;

            for (var i = 0; i < c; i++)
                _currentList[i].Update(deltaTime);

            // Process timer delete
            if (_pendingDelete.Count != 0)
            {
                foreach (var t in _pendingDelete)
                {
                    if (_currentList.Contains(t))
                        _currentList.Remove(t);
                }

                _pendingDelete.Clear();
            }

//#if UNITY_EDITOR
//            Instance.gameObject.name = $"[TimerManager {_currentList.Count}]";
//#endif
        }

        public override string ToString()
        {
            return string.Join("\n", _currentList.Select(x => x.ToString())); 
        }
    }

    public class Timer
    {
        #region Static User Interface

        public static Timer DelayAction(float timeSpan, Action action = null, string layer = null,
            bool autoStart = true)
        {
            var timer = new Timer().SetLayer(layer).SetTimeSpan(timeSpan).SetOnComplete(WrapAction(action))
                .SetIsAutoKill(true);

            if (autoStart)
                timer.Run();

            return timer;
        }

        public static Timer Tween(float timeSpan, Action<float> progress = null, AnimationCurve curve = null,
            string layer = null)
        {
            var timer = new Timer().SetLayer(layer).SetTimeSpan(timeSpan)
                .SetOnProgressUpdate(WrapAction(progress, curve))
                .SetIsAutoKill(true);

            timer.Run();

            return timer;
        }

        public static Timer DelayActionNextFrame(Action action = null, string layer = null, bool autoStart = true)
        {
            return DelayAction(0, action, layer, autoStart);
        }

        public static Timer Endless(string layer = null, bool autoStart = true)
        {
            var timer = new Timer().SetLayer(layer).SetIsEndless(true).SetIsCountSleepTime(true);

            if (autoStart)
                timer.Run();

            return timer;
        }

        public static Timer EndlessRepeat(float timeRepeat, Action action = null, string layer = null,
            bool autoStart = true)
        {
            var timer = new Timer().SetLayer(layer).SetIsEndless(true).SetTimeRepeat(timeRepeat)
                .SetOnRepeatChanged(WrapAction(action));

            if (autoStart)
                timer.Run();

            return timer;
        }

        public static Timer Repeat(float timeSpan, float timeRepeat,
            Action repeatAction = null, Action onComplete = null,
            string layer = null, bool autoStart = true)
        {
            var timer = new Timer().SetLayer(layer).SetTimeSpan(timeSpan).SetTimeRepeat(timeRepeat)
                .SetOnRepeatChanged(WrapAction(repeatAction)).SetOnComplete(WrapAction(onComplete)).SetIsAutoKill(true);

            if (autoStart)
                timer.Run();

            return timer;
        }

        public static Timer UpdateInEveryFrame(Action<Timer> action, string layer = null, bool autoStart = true)
        {
            var timer = new Timer().SetLayer(layer).SetIsEndless(true).SetOnProgressUpdate(action);

            if (autoStart)
                timer.Run();

            return timer;
        }

        // Caution: Await it will wait a frame even if 'predication' return true at that moment.
        public static Timer UpdateUntilReturnTrue(Func<bool> predication, string layer = null, bool autoStart = true)
        {
            var timer = new Timer().SetLayer(layer).SetIsEndless(true).SetIsAutoKill(true).SetOnProgressUpdate((t) =>
            {
                if (predication())
                    t.TryKill();
            });

            if (autoStart)
                timer.Run();

            return timer;
        }

        public static void KillTimerByLayer(string layer)
        {
            TimerManager.Instance.KillTimerByLayer(layer);
        }

        private static Action<Timer> WrapAction(Action action)
        {
            var actionWithTimer = new Action<Timer>((t) => { action?.Invoke(); });

            return actionWithTimer;
        }

        private static Action<Timer> WrapAction(Action<float> action, AnimationCurve curve)
        {
            var actionWithTimer = new Action<Timer>((t) =>
            {
                if (action == null)
                    return;

                if (curve == null)
                    action.Invoke(t.Progress);
                else
                    action.Invoke(curve.Evaluate(t.Progress));
            });

            return actionWithTimer;
        }

        #endregion

        #region Low-Level configuration

        private bool _hasHost;
        private GameObject _host;
        private string _name;
        private float _timeSpan;
        private bool _isEndless;
        private bool _isAutoKill;
        private float _timeRepeat;

        private Action<State, Timer> _onStateChanged;
        private Action<Timer> _onProgressUpdate;
        private Action<Timer> _onComplete;
        private Action<Timer> _onRepeatChanged;


        /// <summary>
        /// Whether life time depend on host.
        /// </summary>
        public Timer BindHost(GameObject host)
        {
            _host = host;
            _hasHost = true;
            return this;
        }

        /// <summary>
        /// The name for debugging, will display in inspector
        /// </summary>
        public Timer SetName(string name)
        {
            _name = name;
            return this;
        }

        /// <summary>
        /// The callstack for debugging, will display in inspector
        /// </summary>
        [Conditional("UNITY_EDITOR")]
        public void EnableCallStack()
        {
            CallStack = Environment.StackTrace;
            CreateTime = DateTime.Now.ToString("HH_mm_ss");
        }

        /// <summary>
        /// The time span for timer countdown, unit: second.
        /// </summary>
        public Timer SetTimeSpan(float time)
        {
            _timeSpan = time;
            return this;
        }

        /// <summary>
        /// Whether or not to count time taht application leave focus
        /// </summary>
        public Timer SetIsCountSleepTime(bool b)
        {
            IsCountSleepTime = b;
            return this;
        }

        /// <summary>
        /// Timer can be grouped by layer name and do some operate together
        /// </summary>
        public Timer SetLayer(string layer)
        {
            Layer = layer;
            return this;
        }

        public Timer SetTimeRepeat(float time)
        {
            _timeRepeat = time;
            return this;
        }

        /// <summary>
        /// Whether or not the timer have endless span time
        /// </summary>
        public Timer SetIsEndless(bool b)
        {
            _isEndless = b;
            return this;
        }

        /// <summary>
        /// Timer will killself when its state changed to 'Complete'
        /// </summary>
        public Timer SetIsAutoKill(bool b)
        {
            _isAutoKill = b;
            return this;
        }

        /// <summary>
        /// Action called when timer state changed
        /// </summary>
        public Timer SetOnStateChanged(Action<State, Timer> action)
        {
            _onStateChanged = action;
            return this;
        }

        /// <summary>
        /// Action called when timer progress changed
        /// </summary>
        public Timer SetOnProgressUpdate(Action<Timer> action)
        {
            _onProgressUpdate = action;
            return this;
        }

        /// <summary>
        /// Action called when timer repeat count changed
        /// </summary>
        public Timer SetOnRepeatChanged(Action<Timer> action)
        {
            _onRepeatChanged = action;
            return this;
        }

        /// <summary>
        /// Action called when the state of timer set as 'Complete'
        /// </summary>
        public Timer SetOnComplete(Action<Timer> action)
        {
            _onComplete = action;
            return this;
        }

        #endregion

        #region Timer State Querying

        public enum State
        {
            Idle,
            Running,
            Killed,
            Completed
        }

        // Debugging properties
        public string CreateTime { get; private set; }
        public string CallStack { get; private set; }

        public float TimeElapsed { get; private set; }
        public int RepeatCount { get; private set; }
        public float TimeLeft => _timeSpan - TimeElapsed;
        public bool IsRunComplete => TimeLeft <= 0f && !_isEndless;
        public string Layer { get; private set; }
        public bool IsCountSleepTime { get; private set; }

        private State _currentState = State.Idle;

        public State CurrentState
        {
            get { return _currentState; }
            set
            {
                if (_currentState == value) return;

                _currentState = value;

                _onStateChanged?.Invoke(value, this);

                if (_currentState == State.Completed)
                {
                    _onComplete?.Invoke(this);

                    if (_isAutoKill)
                        this.TryKill();
                }
            }
        }

        /// <summary>
        /// 0 - 1 value to indicate the progress to complete, if is endless will return 0
        /// </summary>
        public float Progress
        {
            get { return _isEndless ? 0f : Mathf.Clamp01(TimeElapsed / _timeSpan); }
            set
            {
                TimeElapsed = _timeSpan * value;
                _onProgressUpdate?.Invoke(this);
            }
        }

        public override string ToString()
        {
            return $"{CreateTime} {_name} {Layer} {CurrentState} {Progress}";
        }

        #endregion

        #region Runtime operation

        public Timer()
        {
            EnableCallStack();

            Reset();

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEngine.Debug.LogError("Timer can just only play at runtime");
                return;
            }
#endif
            TimerManager.Instance.AddTimer(this);
        }

        public Timer Run()
        {
            CurrentState = State.Running;

            return this;
        }

        public Timer Pause()
        {
            if (CurrentState == State.Running)
                CurrentState = State.Idle;

            return this;
        }

        public Timer Reset()
        {
            // Reset values prepare for use
            TimeElapsed = 0f;
            RepeatCount = 0;

            CurrentState = State.Idle;

            return this;
        }

        public Timer Restart()
        {
            Reset();
            Run();

            return this;
        }

        internal void Update(float deltaTime)
        {
            if (CurrentState != State.Running) return;

            if (_hasHost && _host == null) // Is killed by host
            {
                this.TryKill();
                return;
            }

            if (IsRunComplete)
            {
                CurrentState = State.Completed;
            }
            else
            {
                TimeElapsed += deltaTime;

                // Process repeat count action
                var newRepeatCount = (int) (TimeElapsed / _timeRepeat);

                if (RepeatCount != newRepeatCount)
                {
                    RepeatCount = newRepeatCount;

                    _onRepeatChanged?.Invoke(this);
                }
            }

            _onProgressUpdate?.Invoke(this);
        }

        #endregion
    }
}