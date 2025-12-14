using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
namespace FightLogic_Hotfix.Scripts.Battle
{
    public class BattleTimeComponent : BattleComponentBase
    {
        private bool _isReady = false;
        private Fix64 _battleReadyLeftTime;
        private Fix64 _battleDuration;
        private Fix64 _battleLeftTime;
        private bool _isSendTimeOut;
        private bool _isInfiniteTime;

        //时间缩放
        private Fix64 _timeScale;
        private Fix64 _duration;

        //技能冻结时间
        private Fix64 _skillFreezeTime;

        private List<LogicTimer> _runningTimerList;
        private List<LogicTimer> _pendingKillTimerList;


        protected override void OnInit()
        {
            base.OnInit();
            _timeScale = Fix64.One;
            _duration = Fix64.Zero;
            _runningTimerList = new List<LogicTimer>();
            _pendingKillTimerList = new List<LogicTimer>();
        }

        protected override void OnDispose()
        {
            _runningTimerList.Clear();
            _runningTimerList = null;
            _pendingKillTimerList.Clear();
            _pendingKillTimerList = null;
            base.OnDispose();
        }

        public Fix64 OnUpdate(Fix64 deltaTime)
        {
            deltaTime *= _timeScale;
            if (!_isReady)
            {
                UpdateReady(deltaTime);
            }
            else
            {
                UpdateRun(deltaTime);
            }
            return deltaTime;
        }

        private void UpdateReady(Fix64 deltaTime)
        {
            _battleReadyLeftTime -= deltaTime;
            if (_battleReadyLeftTime <= Fix64.Zero)
            {
                _battleReadyLeftTime = Fix64.Zero;
                IsReady = true;
            }
        }

        private void UpdateRun(Fix64 deltaTime)
        {
            if (!_battleLogic.IsFinish)
            {
                UpdateLeftTime(deltaTime);
            }
            UpdateSkillFreeze(deltaTime);
        }

        private void UpdateLeftTime(Fix64 deltaTime)
        {
            if (_skillFreezeTime <= Fix64.Zero)
            {
                UpdateTimer(deltaTime);
                if (!_isInfiniteTime)
                {
                    _battleLeftTime -= deltaTime;
                    if (_battleLeftTime <= Fix64.Zero)
                    {
                        if (!_isSendTimeOut)
                        {
                            _isSendTimeOut = true;
                            _battleLeftTime = Fix64.Zero;
                            _battleLogic.EventComponent.Dispatch(ETModel.EventId.BattleTimeOut);
                        }
                    }
                }
            }
        }

        private void UpdateTimer(Fix64 deltaTime)
        {
            LogicTimer timer;
            for (var i = 0; i < _runningTimerList.Count; i++)
            {
                timer = _runningTimerList[i];
                if (timer.CurrentState == LogicTimer.State.Killed)
                {
                    _pendingKillTimerList.Add(timer);
                }
                else
                {
                    timer.Update(deltaTime);
                }
            }
            for (var i = 0; i < _pendingKillTimerList.Count; i++)
            {
                _runningTimerList.Remove(_pendingKillTimerList[i]);
            }
            _pendingKillTimerList.Clear();
        }

        public void SetData(FightMake fightMakeConfig)
        {
            _battleDuration = _battleLeftTime = (Fix64)fightMakeConfig.duration;
            _isInfiniteTime = fightMakeConfig.duration <= 0;

            bool isVirtualFight = BattleDataConverter.IsVirtualFight(_battleLogic.BattleSubType);
            if (isVirtualFight)
            {
                _battleReadyLeftTime = Fix64.Zero;
                IsReady = true;
            }
            else
            {
                _battleReadyLeftTime = LogicConfigManager.Instance.GameConfig.battlereadytime;
            }
        }

        public void SetTimeScale(LogicLiveObject exclude, Fix64 timeScale, Fix64 duration)
        {
            _timeScale = timeScale;
            _duration = duration;
            var allLiveObjects = _battleLogic.AllLiveObjects;
            LogicLiveObject liveObject = null;
            for (int i = 0, count = allLiveObjects.Count; i < count; i++)
            {
                liveObject = allLiveObjects.GetValueByIndex(i);
                if (liveObject.Gid != exclude.Gid)
                {
                    liveObject.SetTimeSacle(LogicTimeSpaceEnum.BornSkill, timeScale, duration);
                }
            }
        }


        #region 技能冻结
        public void SetSkillFreeze(LogicLiveObject exclude, Fix64 duration)
        {
            if (_battleLogic.IsFinish)
                return;
            if (_battleLogic.FrameCount > LogicConfigManager.Instance.GameConfig.cancelskillfreezeframe)
                return;
            _skillFreezeTime = duration;
            var allObjects = _battleLogic.AllObjects;
            LogicObjectBase logicObject = null;
            for (int i = 0, count = allObjects.Count; i < count; i++)
            {
                logicObject = allObjects.GetValueByIndex(i);
                if (logicObject.Gid != exclude.Gid)
                {
                    logicObject.IsSkillFreeze = true;
                }
            }
            if (exclude is LogicPet logicPet)
            {
                _battleLogic.EventComponent.Dispatch(EventId.DarkAllExcept, logicPet.PetIndex);
            }

        }

        private void CancelSkillFreezeTimeout()
        {
            var allObjects = _battleLogic.AllObjects;
            LogicObjectBase logicObject = null;
            for (int i = 0, count = allObjects.Count; i < count; i++)
            {
                logicObject = allObjects.GetValueByIndex(i);
                logicObject.IsSkillFreeze = false;
            }
            _battleLogic.EventComponent.Dispatch(EventId.CancelDarkAll);
        }

        private void UpdateSkillFreeze(Fix64 deltaTime)
        {
            if (_skillFreezeTime > Fix64.Zero)
            {
                _skillFreezeTime -= deltaTime;
                if (_skillFreezeTime <= Fix64.Zero)
                {
                    CancelSkillFreezeTimeout();
                }
                else if (_battleLogic.IsFinish)
                {
                    _skillFreezeTime = Fix64.Zero;
                    CancelSkillFreezeTimeout();
                }
            }
        }
        #endregion

        #region 计时器
        public LogicTimer CreateTimer()
        {
            LogicTimer timer = new LogicTimer();
            _runningTimerList.Add(timer);
            return timer;
        }

        public void KillTimer(LogicTimer timer)
        {
            if (timer == null)
                return;
            timer.CurrentState = LogicTimer.State.Killed;
        }
        #endregion

        public bool IsReady
        {
            get { return _isReady; }
            private set
            {
                if (_isReady != value)
                {
                    _isReady = value;
                    if (_isReady)
                    {
                        _battleLogic.EventComponent.Dispatch(ETModel.EventId.FightRun);
                    }
                }
            }
        }

        //剩余战斗准备时间
        public Fix64 BattleReadyLeftTime => _battleReadyLeftTime;
        //剩余战斗时间
        public Fix64 BattleLeftTime => _battleLeftTime;
        //已战斗的时间 
        public Fix64 BattleTime => IsReady ? _battleDuration - _battleLeftTime : Fix64.Zero;
    }
}