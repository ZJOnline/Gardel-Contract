using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicRushCtrl : LiveObjectCtrlBase
{
    private LogicSkill _logicSkill;
    private SkillEventFixRush _eventFixRush;
    private Fix64 _readyTime;
    private Fix64 _totalDuration;
    private Fix64 _speed;
    private Fix64 _tick;

    private bool _isStart;
    private bool _isRush;

    private FixVector3 _newPos;
    private int _rushSign;
    private Fix64 _rushWidth;

    private readonly Fix64 OffsetX = (Fix64)1.1;
    private Fix64 _offsetX;


    private LogicLiveObject _pushTarget;

    /// <summary>
    /// 命中目标计时器
    /// </summary>
    private Dictionary<long, Fix64> _hitTimer = new Dictionary<long, Fix64>();

    public LogicRushCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    protected override void OnDispose()
    {
        _isStart = false;
        _isRush = false;
    }

    protected override void OnUpdate(Fix64 deltaTime)
    {
        if (_isStart)
        {
            _tick += deltaTime;
            if (_tick < _totalDuration)
            {
                if (_tick > _readyTime)
                {
                    _isRush = true;
                    UpdatePos(deltaTime);
                    UpdatePush(deltaTime);
                }
            }
            else
            {
                StopRush();
            }
        }
    }

    private void UpdatePos(Fix64 deltaTime)
    {
        _newPos.x = LogicLiveObject.LogicPosX + _speed * deltaTime * _rushSign;

        Fix64 startX = LogicLiveObject.LogicPosX;
        Fix64 endX = _newPos.x + _offsetX;
        Fix64 xLength = Fix64.Abs(endX - startX);
        Fix64 centerX = (startX + endX) / 2;
        FixVector3 centerPos = new FixVector3(centerX, LogicLiveObject.LogicPos.y, LogicLiveObject.LogicPos.z);
        List<LogicLiveObject> targetList = LogicLiveObject.BattleLogic.LogicObjectManager.GetLiveListInRectangle(centerPos, xLength, _rushWidth, LogicLiveObject.Gid, LogicLiveObject.Camp, TARGET_CAMP_TYPE.Enemy, false);
        OnCollision(targetList);
        LogicLiveObject.SetLogicPosCheckBound(_newPos, false, PosBoundType.X);
    }

    private void OnCollision(List<LogicLiveObject> targetList)
    {
        if (targetList != null && targetList.Count > 0)
        {
            var context = LogicLiveObject.BattleLogic.ComputeComponent.OnBeginHit(LogicLiveObject, _logicSkill.SkillId, _logicSkill.SkillLv);
            for (var i = 0; i < targetList.Count; i++)
            {
                var target = targetList[i];
                if (!_hitTimer.TryGetValue(target.Gid, out Fix64 hitTime))
                {
                    if (target == _logicSkill.CurTarget)
                    {
                        if (_eventFixRush.isHitTarDiff)
                        {
                            LogicLiveObject.BattleLogic.ComputeComponent.OnHit(target, _eventFixRush.targetHitNode, context);
                        }
                        else
                        {
                            LogicLiveObject.BattleLogic.ComputeComponent.OnHit(target, _eventFixRush.hitNode, context);
                        }
                        if (_eventFixRush.isCarryTarget && !target.IsControlFree)
                        {
                            StartPush(target);
                        }
                    }
                    else
                    {
                        if (_eventFixRush.isHitOnPathEnemy)
                        {
                            LogicLiveObject.BattleLogic.ComputeComponent.OnHit(target, _eventFixRush.hitNode, context);
                        }
                    }
                    _hitTimer[target.Gid] = _tick;
                }
            }
            LogicLiveObject.BattleLogic.ComputeComponent.OnEndHit(context);
        }
    }

    internal void StartRush(LogicSkill logicSkill, SkillEventFixRush eventFixRush)
    {
        _isStart = true;
        _tick = Fix64.Zero;
        _hitTimer.Clear();
        _logicSkill = logicSkill;
        _eventFixRush = eventFixRush;
        _readyTime = (Fix64)eventFixRush.rushDelayTime;
        _totalDuration = _readyTime + eventFixRush.rushDuration;
        _speed = (Fix64)_eventFixRush.rushSpeed;
        _newPos = LogicLiveObject.LogicPos;
        _rushSign = LogicLiveObject.Forward == FaceDir.Right ? 1 : -1;
        _offsetX = OffsetX * _rushSign;
        _rushWidth = (Fix64)eventFixRush.GetSkillInfo().skillRangeZ;
        LogicLiveObject.CastEvent(LogicObjectEvent.StartRush, _eventFixRush);
    }

    private void StopRush()
    {
        _isStart = false;
        _isRush = false;
        StopPush();
        LogicLiveObject.CastEvent(LogicObjectEvent.StopRush);
    }

    private void StartPush(LogicLiveObject pushTarget)
    {
        if (pushTarget.LogicObjectType == LogicObjectType.Pet)
        {
            _pushTarget = pushTarget;
            LogicLiveObject.CastEvent(LogicObjectEvent.StartRushPush, _pushTarget);
        }
    }

    private void StopPush()
    {
        if (_pushTarget != null)
        {
            _pushTarget = null;
            LogicLiveObject.CastEvent(LogicObjectEvent.StopRushPush, _pushTarget);
        }
    }

    private void UpdatePush(Fix64 deltaTime)
    {
        if (_pushTarget != null)
        {
            _pushTarget.SetLogicPosCheckBound(LogicLiveObject.LogicPos + new FixVector3(_offsetX, Fix64.Zero, Fix64.Zero), false, PosBoundType.X);
        }
    }
}
