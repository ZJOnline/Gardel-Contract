using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using UnityEngine;

public class LiveUnitSkillInteract_RushTarget : LiveUnitSkillInteract_Base
{
    private SkillEventRushTarget _eventRushTarget;

    private bool _isStart;
    private float _tick;
    private Vector3 _endPos;
    private Vector3 _velocity;
    private bool _isRushing;

    public LiveUnitSkillInteract_RushTarget(LiveUnitSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void OnDispose()
    {
        Stop();
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isStart)
        {
            if (_tick < _eventRushTarget.readyDuration)
            {
                _tick += deltaTime;
            }
            else
            {
                UpdateRush(deltaTime);
            }
        }
    }

    public void Start(SkillEventRushTarget eventRushTarget, LogicLiveObject target)
    {
        if (!_isStart)
        {
            _isStart = true;
            _isRushing = false;
            _eventRushTarget = eventRushTarget;

            _tick = 0;
            _ctrl.UnitLive.SetAnimation(eventRushTarget.readyAnimation, AnimationLoopEnum.No, AnimationAddIdleEnum.No);
            UnitBase unitTarget = UnitManager.Instance.GetUpdateUnit(target.Gid);
            _endPos = new Vector3(unitTarget.Position3D.x, 0, unitTarget.Position3D.z);
            _velocity = (_endPos - _ctrl.Unit.Position3D).normalized * eventRushTarget.rushSpeed;
        }
    }

    public void Stop()
    {
        _isStart = false;
        _isRushing = false;
        _ctrl.Unit.RefreshPosition();
        _ctrl.UnitLive.SetAnimation(AnimationName.Idle, AnimationLoopEnum.Loop, AnimationAddIdleEnum.No);
    }

    private void UpdateRush(float deltaTime)
    {
        if (!_isRushing)
        {
            _isRushing = true;
            _ctrl.UnitLive.SetAnimation(_eventRushTarget.rushAnimation, AnimationLoopEnum.No, AnimationAddIdleEnum.No);
        }
        Vector3 offset = _endPos - _ctrl.Unit.Position3D;
        float sqrDistance = Vector3.SqrMagnitude(offset);
        float moveStep = deltaTime * _eventRushTarget.rushSpeed;
        if (sqrDistance > moveStep * moveStep)
        {
            _ctrl.Unit.SetPosition3D(_ctrl.UnitLive.Position3D + _velocity * deltaTime);
        }
        else
        {
            _ctrl.Unit.SetPosition3D(_endPos);
            _isStart = false;
        }
    }
}
