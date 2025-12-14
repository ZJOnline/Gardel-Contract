using ETModel;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using UnityEngine;

public class UnitMoveCtrl : UnitCtrlBase
{
    private bool _isChanging;
    private Fix64 _defaultSpeed;
    private Fix64 _curSpeed;
    private bool _isUpdateRotate;
    public UnitMoveCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnDispose()
    {
        _isChanging = false;
        _defaultSpeed = Fix64.Zero;
        _curSpeed = Fix64.Zero;
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isChanging)
        {
            var logicPos = Unit.LogicObject.LogicPos;
            var viewPos = Unit.Position3D.V3ToFixV3();
            var moveDis = _curSpeed * deltaTime;
            var sqrDistance = FixVector3.SqrDistance(logicPos, viewPos);

            if (sqrDistance > moveDis * moveDis)
            {
                var moveStep = (logicPos - viewPos).GetNormalized() * moveDis;
                Unit.SetPosition3D(viewPos + moveStep);
            }
            else
            {
                Unit.SetPosition3D(logicPos);
                _isChanging = false;
            }
            UpdateRoatate(Unit.Position);
        }
    }

    private void UpdateRoatate(Vector3 toPos)
    {
        if (_isUpdateRotate)
        {
            if (toPos.x - Unit.Position.x >= 0)
            {
                var angle = Vector2.SignedAngle(Vector3.right, (toPos - Unit.Position));
                Unit.Transform.localEulerAngles = new Vector3(0, 0, angle);
            }
            else
            {
                var angle = Vector2.SignedAngle(Vector3.left, (toPos - Unit.Position));
                Unit.Transform.localEulerAngles = new Vector3(0, 180, -angle);
            }
        }
    }

    public void InitMoveCtrl(Fix64 speed, bool isUpdateRotate = false)
    {
        _defaultSpeed = speed;
        _curSpeed = speed;
        _isUpdateRotate = isUpdateRotate;
    }

    public void ChangePosSmooth(Fix64 speed)
    {
        _isChanging = true;
        if (speed >= Fix64.Zero)
        {
            _curSpeed = speed;
        }
        else
        {
            _curSpeed = _defaultSpeed;
        }
    }

    public bool IsMoving => _isChanging;
}
