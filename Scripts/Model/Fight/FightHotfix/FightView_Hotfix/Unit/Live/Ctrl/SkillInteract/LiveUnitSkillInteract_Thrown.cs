using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using UnityEngine;

public class LiveUnitSkillInteract_Thrown : LiveUnitSkillInteract_Base
{
    private enum ThrownState
    {
        Up,
        Suspend,
        Down,
    }

    private int _skillId;
    private int _skillLvl;
    private SkillThrowInfo _throwInfo;
    private ThrowSpeedInfo _speedInfo;

    private Vector3 _initPos;
    private int _attackerDir;
    private ThrownState _curState;
    private Vector3 _offset;

    private bool _isStart;
    private float _totalTick;
    private float _suspendTick;
    private float _downTick;
    private float _upTime;
    private float _topY;//抛到的最高点

    private Effect _effect;


    public LiveUnitSkillInteract_Thrown(LiveUnitSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void OnDispose()
    {
        _isStart = false;
        _throwInfo = null;
        _speedInfo = null;
        ClearEffect();
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isStart)
        {
            _totalTick += deltaTime;
            switch (_curState)
            {
                case ThrownState.Up:
                    UpdateUp(deltaTime);
                    break;
                case ThrownState.Suspend:
                    UpdateSuspend(deltaTime);
                    break;
                case ThrownState.Down:
                    UpdateDown(deltaTime);
                    break;
            }
            UpdateX(deltaTime);

            if (_offset.y <= 0)
            {
                _offset.y = 0;
                _isStart = false;
                ClearEffect();
            }
            UpdatePosition(deltaTime);
        }
    }

    public void Start(LogicLiveObject attacker, SkillThrowInfo throwInfo, int skillId, int skillLvl)
    {
        _isStart = true;
        _skillId = skillId;
        _skillLvl = skillLvl;
        _throwInfo = throwInfo;
        _speedInfo = throwInfo.speedInfo;
        _attackerDir = attacker.Forward == FaceDir.Right ? 1 : -1;
        StartEffect();
        EnterUp();
    }

    private void StartEffect()
    {
        var effect = EffectUtil.CreateBodyEffect(Owner.Gid, _throwInfo.hitTargetFx);
        if (effect != null && _throwInfo.hitTargetFx.effectInfo.effectTime < 0)
        {
            _effect = effect;
        }
    }

    private void ClearEffect()
    {
        if (_effect != null)
        {
            _effect.OnDispose();
            _effect = null;
        }
    }

    private void EnterUp()
    {
        _curState = ThrownState.Up;
        _initPos = Owner.Position3D;
        _offset = Vector3.zero;
        _totalTick = 0;

        if (_speedInfo.yUpAcc >= 0)
        {
            _upTime = _speedInfo.yUpMaxTime;
        }
        else
        {
            if (_speedInfo.yUpMaxTime > 0)
            {
                _upTime = Mathf.Min(_speedInfo.yUpMaxTime, _speedInfo.yUpInitV / -_speedInfo.yUpAcc);
            }
            else
            {
                _upTime = _speedInfo.yUpInitV / -_speedInfo.yUpAcc;
            }
        }
    }

    private void EnterSuspend()
    {
        _curState = ThrownState.Suspend;
        _suspendTick = 0;
    }

    private void EnterDown()
    {
        _curState = ThrownState.Down;
        _downTick = 0;
    }

    private void UpdateUp(float deltaTime)
    {
        _offset.y = _speedInfo.yUpInitV * _totalTick + _speedInfo.yUpAcc * _totalTick * _totalTick / 2;
        if (_totalTick >= _upTime)
        {
            _topY = _offset.y;
            EnterSuspend();
        }
    }

    private void UpdateSuspend(float deltaTime)
    {
        _suspendTick += deltaTime;
        if (_suspendTick >= _speedInfo.suspendDuration)
        {
            EnterDown();
        }
    }

    private void UpdateDown(float deltaTime)
    {
        _downTick += deltaTime;
        _offset.y = (_topY - (_speedInfo.yDownInitV * _downTick + _speedInfo.yDownAcc * _downTick * _downTick / 2));
    }

    private void UpdateX(float deltaTime)
    {
        if (_speedInfo.xInitV != 0 || _speedInfo.xAcc != 0)
        {
            _offset.x = _speedInfo.xInitV * _totalTick + _speedInfo.xAcc * _totalTick * _totalTick / 2;
            _offset.x *= _attackerDir;
        }
    }

    private void UpdatePosition(float deltaTime)
    {
        Owner.SetPosition3D(_initPos + _offset);
    }
}
