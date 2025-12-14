using FightLogic_Hotfix.Scripts.Data;
using UnityEngine;

public class UnitBulletTrajectoryLine : UnitBulletTrajectoryBase
{
    private BulletEventTrajectoryLine _eventLine;
    private int _initDir;
    private int _curDir;
    private float _tick;
    private float _lifeTime;
    private const float _smoothTime = 0.1f;
    public UnitBulletTrajectoryLine(UnitBase unit) : base(unit)
    {
        _eventLine = _bulletData.bulletInfo.eventTrajectory as BulletEventTrajectoryLine;
        _initDir = _unitBullet.LogicBullet.Caster.Forward == FaceDir.Right ? 1 : -1;
        _lifeTime = _eventLine.lifeTime + _smoothTime;
    }

    protected override void OnTrack(float deltaTime)
    {
        _tick += deltaTime;
        if (_tick <= _lifeTime)
        {
            float moveStep = deltaTime * _speed * _curDir;
            MoveStep(new Vector3(moveStep, 0, 0));
        }
    }

    protected override void OnReturn()
    {
        _curDir = _unitBullet.LogicBullet.IsForward ? _initDir : -_initDir;
        _tick = 0;
    }
}
