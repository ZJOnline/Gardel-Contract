using GameClass;
using UnityEngine;
/// <summary>
/// 弹射
/// </summary>
public class MistUnitMoveMode_Spring : MistUnitMoveMode
{
    private Vector2 _toward;
    private float _startSpeed;
    private float _springTime;

    private float _curSpeed;

    public override bool CanSelectUnderControl => true;

    protected override bool OnUpdate()
    {
        if (_curSpeed > 0)
        {
            _isMoving = false;

            MoveCheckObstructBySpeed(_toward, _curSpeed);

            //0.5秒内速度衰减到0
            _curSpeed -= Time.deltaTime / _springTime * _startSpeed;
            return false;
        }
        else
        {
            return true;
        }
    }

    public void Spring(Vector2 toward, float startSpeed, float springTime)
    {
        _toward = toward.normalized;
        _startSpeed = _curSpeed = startSpeed;
        _springTime = springTime;
    }

    public override void Abort(MistMoveAbortReason reason)
    {
        base.Abort(reason);
        _curSpeed = 0;
    }
}
