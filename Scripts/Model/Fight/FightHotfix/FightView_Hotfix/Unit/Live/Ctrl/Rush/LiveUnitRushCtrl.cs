using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using UnityEngine;

public class LiveUnitRushCtrl : LiveUnitCtrlBase
{
    private SkillEventFixRush _eventFixRush;
    private float _readyTime;
    private float _totalDuration;
    private float _speed;
    private float _tick;

    private bool _isStart;
    private bool _isRush;

    private Effect _readyEffect;
    private Effect _rushEffect;

    private Vector3 _newPos;
    private int _rushSign;
    private float _boundXMin;
    private float _boundXMax;

    private const float OffsetX = 0.5f;
    private float _offsetX;

    public LiveUnitRushCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnReset()
    {
    }

    public override void OnDispose()
    {
        StopRush();
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isStart)
        {
            _tick += deltaTime;
            if (_tick < _totalDuration)
            {
                if (_tick > _readyTime)
                {
                    if (!_isRush)
                    {
                        _isRush = true;
                        _rushEffect = EffectUtil.CreateBodyEffect(UnitLive.Gid, _eventFixRush.rushEffect);
                        UnitLive.SetAnimation(_eventFixRush.rushAnimation, AnimationLoopEnum.Loop, AnimationAddIdleEnum.No);
                    }
                    UpdatePos(deltaTime);
                    UpdatePush(deltaTime);
                }
            }
        }
    }

    private void UpdatePos(float deltaTime)
    {
        _newPos.x = UnitLive.Position3D.x + _speed * deltaTime * _rushSign;
        _newPos.x = Mathf.Clamp(_newPos.x, _boundXMin, _boundXMax);
        UnitLive.SetPosition3D(_newPos);
    }

    public void StartRush(SkillEventFixRush eventFixRush)
    {
        ClearEffect();
        _isStart = true;
        _tick = 0;
        _eventFixRush = eventFixRush;
        _readyTime = _eventFixRush.rushDelayTime;
        _totalDuration = _readyTime + _eventFixRush.rushDuration;
        _speed = _eventFixRush.rushSpeed;
        _newPos = UnitLive.Position3D;
        _rushSign = UnitLive.LogicLiveObject.Forward == FaceDir.Right ? 1 : -1;
        _offsetX = OffsetX * _rushSign;
        _boundXMin = (float)UnitLive.LogicLiveObject.BattleLogic.PathContext.StartPosX;
        _boundXMax = (float)UnitLive.LogicLiveObject.BattleLogic.PathContext.EndPosX;

        _readyEffect = EffectUtil.CreateBodyEffect(UnitLive.Gid, _eventFixRush.readyEffect);
        UnitLive.SetAnimation(_eventFixRush.readyAnimation, AnimationLoopEnum.No, AnimationAddIdleEnum.No);
    }

    public void StopRush()
    {
        _isStart = false;
        ClearEffect();
        UnitLive.RefreshPosition();
        if (_isRush)
        {
            _isRush = false;
            UnitLive.SetAnimation(AnimationName.Idle);
        }
    }

    private void ClearEffect()
    {
        if (_readyEffect != null)
        {
            _readyEffect.OnDispose();
            _readyEffect = null;
        }
        if (_rushEffect != null)
        {
            _rushEffect.OnDispose();
            _rushEffect = null;
        }
    }


    private UnitLive _pushTarget;
    public void StartPush(UnitLive pushTarget)
    {
        _pushTarget = pushTarget;
    }

    public void StopPush()
    {
        if (_pushTarget != null)
        {
            _pushTarget.RefreshPosition();
            _pushTarget = null;
        }
    }

    private void UpdatePush(float deltaTime)
    {
        if (_pushTarget != null)
        {
            _pushTarget.SetPosition3D(UnitLive.Position3D + new Vector3(_offsetX, 0, 0));
        }
    }
}
