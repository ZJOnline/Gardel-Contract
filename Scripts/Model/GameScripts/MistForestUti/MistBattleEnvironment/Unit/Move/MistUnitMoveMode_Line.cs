using GameClass;
using UnityEngine;

public class MistUnitMoveMode_Line : MistUnitMoveMode
{
    private LerpVector2 _oneFrameToward = new LerpVector2();
    private Vector2 _everyFrameDirect;
    private Vector2 _targetPos;
    private bool _isAimingTarget;

    public override void Dismiss()
    {
        _oneFrameToward = new LerpVector2();
        _everyFrameDirect = default;
        _targetPos = default;
        _isAimingTarget = false;
        base.Dismiss();
    }

    protected override bool OnUpdate()
    {
        SetToward(_everyFrameDirect);
        _oneFrameToward.TargetValue = _oneFrameToward.TargetValue.normalized;

        if (_host.IsUnderControl)
        {
            _oneFrameToward.TargetValue = Vector2.zero;
        }

        Move(_oneFrameToward.RealValue);

        _oneFrameToward.Update();
        _oneFrameToward.TargetValue = Vector2.zero;
        return false;
    }

    public void PathTo(Vector2 targetPos)
    {
        _isMoving = true;
        _isAimingTarget = true;
        _targetPos = targetPos;
        SetTowardEveryFrame(targetPos - _host.UnityPosition);
    }

    private void SetToward(Vector2 direct)
    {
        _oneFrameToward.TargetValue += direct;
    }

    private void SetTowardEveryFrame(Vector2 direct)
    {
        _everyFrameDirect = direct;
    }

    void Move(Vector2 direct)
    {
        if (_host.ChaosState) direct *= -1;

        float dirMagnitude = direct.magnitude;
        bool changeToMove = dirMagnitude != 0;
        if (changeToMove == false && _isMoving == true)
        {
            //从运动到静止,重置一次碰撞冷却,立即发起一次碰撞检测
            _host.ClearTouchCoolDownList();
        }
        _isMoving = changeToMove;

        if (_isMoving)
        {
            _host.Toward = direct;

            var result = _onMoveCheckObstruct(direct, _host.UnityPosition, _host.MoveSpeed * dirMagnitude * Time.deltaTime);
            var position = result.Item1;
            if(_isAimingTarget)
            {
                if ((position - _host.UnityPosition).magnitude >= (_targetPos - _host.UnityPosition).magnitude)
                {
                    position = _targetPos;
                    SetTowardEveryFrame(Vector2.zero);
                    _isAimingTarget = false;
                }
            }
            if (result.Item2)
            {
                SetTowardEveryFrame(Vector2.zero);
                _isAimingTarget = false;
            }

            _host.UnityPosition = position;
            _onCheckTouch.Invoke(position);
        }
        else
        {
            _onCheckTouch.Invoke(_host.UnityPosition);
        }
    }

    public override void Abort(MistMoveAbortReason reason)
    {
        base.Abort(reason);
        _isAimingTarget = false;
        SetTowardEveryFrame(Vector2.zero);
    }

    public override float FrictionFactor { get => _oneFrameToward.LerpSpeed; set => _oneFrameToward.LerpSpeed = value; }
}
