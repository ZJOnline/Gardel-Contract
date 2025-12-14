using ETModel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using UnityEngine;

public abstract class UnitBulletTrajectoryBase : UnitBulletCtrlBase
{
    protected BulletEventTrajectoryBase _eventTrajectory;
    private float _trackDelay;
    protected float _speed;
    protected LogicBulletData _bulletData;
    public UnitBulletTrajectoryBase(UnitBase unit) : base(unit)
    {
        _bulletData = _unitBullet.LogicBullet.BulletData;
        BulletInfo bulletInfo = _bulletData.bulletInfo;
        _eventTrajectory = bulletInfo.eventTrajectory;
        _speed = bulletInfo.speed;
        _trackDelay = _eventTrajectory.delayEmit;
    }

    public override void OnDispose()
    {
        base.OnDispose();
    }

    public override void OnReset()
    {
        base.OnReset();
        OnReturn();
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        if (_trackDelay > 0)
        {
            _trackDelay -= deltaTime;
            return;
        }
        if (!_unitBullet.LogicBullet.IsFinish)
            OnTrack(deltaTime);
    }

    protected abstract void OnTrack(float deltaTime);
    protected abstract void OnReturn();

    protected void MoveStep(Vector3 step)
    {
        SetPos(_unitBullet.Position3D + step);
    }

    protected void SetPos(Vector3 pos, bool isUpdateRotate = true)
    {
        if (pos != Unit.Position3D)
        {
            if (isUpdateRotate)
            {
                UpdateRoatate(pos.ViewV3ToViewV2());
            }
            Unit.SetPosition3D(pos);
        }
    }

    private void UpdateRoatate(Vector3 toPos2D)
    {
        Vector3 startPos = Unit.Position;
        Vector3 endPos = toPos2D;
        if (!_unitBullet.LogicBullet.IsForward && _unitBullet.LogicBullet.BulletData.bulletInfo.isForwardTarget)
        {
            startPos = toPos2D;
            endPos = Unit.Position;
        }

        if (endPos.x - startPos.x >= 0)
        {
            var angle = Vector2.SignedAngle(Vector3.right, (endPos - startPos));
            Unit.Transform.localEulerAngles = new Vector3(0, 0, angle);
        }
        else
        {
            var angle = Vector2.SignedAngle(Vector3.left, (endPos - startPos));
            Unit.Transform.localEulerAngles = new Vector3(0, 180, -angle);
        }
    }

    public void Return()
    {
        Unit.RefreshPosition();
        OnReturn();
    }
}
