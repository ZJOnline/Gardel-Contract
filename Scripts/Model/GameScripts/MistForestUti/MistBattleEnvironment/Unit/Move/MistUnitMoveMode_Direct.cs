using GameClass;
using UnityEngine;
/// <summary>
/// 方向控制移动（本机玩家摇杆/键盘控制）
/// </summary>
public class MistUnitMoveMode_Direct : MistUnitMoveMode
{
    private LerpVector2 _oneFrameToward = new LerpVector2();
    private Vector2 _everyFrameDirect;

    public override void Dismiss()
    {
        _oneFrameToward = new LerpVector2();
        _everyFrameDirect = default;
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

    public void SetToward(Vector2 direct)
    {
        _oneFrameToward.TargetValue += direct;
    }

    public void SetTowardEveryFrame(Vector2 direct)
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
            MoveCheckObstructBySpeed(direct, _host.MoveSpeed * dirMagnitude);
        }
        else
        {
            _onCheckTouch.Invoke(_host.UnityPosition);
        }
    }

    public override void Abort(MistMoveAbortReason reason)
    {
        base.Abort(reason);
        SetTowardEveryFrame(Vector2.zero);
    }

    public override float FrictionFactor { get => _oneFrameToward.LerpSpeed; set => _oneFrameToward.LerpSpeed = value; }
}
