using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Core.Config;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Battle.BattleDriver
{
    public abstract class BaseBattleDriver
    {
        protected BattleLogic _battleLogic;
        protected Action<List<IFightCMD>> _updateAction;
        private bool _isRunning;
        protected bool _isPauseLogic;

        protected readonly int MAX_FRAME = LogicConfigManager.Instance.GameConfig.maxbattledriverframe;

        protected virtual void OnInit() { }
        protected virtual void OnDispose() { }
        protected abstract void OnStart();
        protected abstract void OnStop();

        //闪断重连数据恢复
        public virtual void RevertCMDDuringBattle(int lastFrameIndex, RepeatedField<SC_FrameData> dataList) { }

        //重新登陆重连战斗数据恢复
        public virtual void RevertCMD(int lastFrameIndex, RepeatedField<SC_FrameData> dataList) { }


        public void Init(BattleLogic battleLogic)
        {
            _battleLogic = battleLogic;
            _updateAction = _battleLogic.Update;
            OnInit();
        }

        public void Dispose()
        {
            Stop();
            OnDispose();
            _battleLogic = null;
            _updateAction = null;
            _isPauseLogic = false;
        }

        public void Start()
        {
            if(!_isRunning)
            {
                _isRunning = true;
                OnStart();
            }
        }

        public void Stop()
        {
            if (_isRunning)
            {
                OnStop();
                _isRunning = false;
            }
        }

        public virtual void PauseLogic()
        {
            _isPauseLogic = true;
        }
        public virtual void ResumeLogic()
        {
            _isPauseLogic = false;
        }

        /// <summary>
        /// 暂停播放
        /// </summary>
        public virtual void Pause() { }

        /// <summary>
        /// 恢复播放
        /// </summary>
        public virtual void Resume() { }

        

        public bool IsRunning => _isRunning;

#if !FightLogic
        public virtual DriverTimeSpace TimeSpace => null;
#endif
    }
}

#if !FightLogic
public class DriverTimeSpace : ITimeSpace
{
    private bool _isPause = false;
    private float _deltaTime = 0.0f;
    private float _deltaTimeRecord = 0.0f;
    private float _timeScale = 1.0f;
    private float _timeScaleRecord = 1.0f;
    private List<TimeScaleChangeDelegate> _timeScaleCallbacks = new List<TimeScaleChangeDelegate>();

    public float TimeScale
    {
        get { return _timeScale; }
        set
        {
            if (value != _timeScaleRecord)
            {
                _timeScaleRecord = value;
                if (!_isPause)
                {
                    RefreshTimeScale(_timeScaleRecord);
                }
            }
        }
    }

    private float DeltaTime
    {
        get { return _deltaTime; }
        set
        {
            _deltaTimeRecord = value; RefreshDeltaTime();
        }
    }

    public event TimeScaleChangeDelegate TimeScaleChange
    {
        add { _timeScaleCallbacks.Add(value); }
        remove { _timeScaleCallbacks.Remove(value); }
    }

    public void Pause()
    {
        _isPause = true;
        RefreshTimeScale(0);
    }

    public void Resume()
    {
        _isPause = false;
        RefreshTimeScale(_timeScaleRecord);
    }

    private void RefreshTimeScale(float @new)
    {
        if (_timeScale != @new)
        {
            var oldValue = _timeScale;
            _timeScale = @new;
            OnTimeScaleChange(_timeScale, oldValue);
            RefreshDeltaTime();
        }
    }

    private void RefreshDeltaTime()
    {
        _deltaTime = _deltaTimeRecord * _timeScale;
    }

    private void OnTimeScaleChange(float @new, float @old)
    {
        if (_timeScaleCallbacks.Count == 0)
            return;

        for (int i = 0; i < _timeScaleCallbacks.Count; i++)
        {
            _timeScaleCallbacks[i](@new, @old);
        }
    }

    public void Dispose()
    {
        TimeScale = 1;
        _timeScaleCallbacks.Clear();
    }
}
#endif