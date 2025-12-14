using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BulletTrajectoryLine : BulletTrajectoryBase
{
    private BulletEventTrajectoryLine _eventLine;
    private Fix64 _initDir;
    private Fix64 _curDir;
    private Fix64 _tick;

    public override void OnInitialize(LogicBullet bullet, IBulletEvent bulletEvent)
    {
        base.OnInitialize(bullet, bulletEvent);
        _eventLine = bulletEvent as BulletEventTrajectoryLine;
        _initDir = _bullet.Caster.Forward == FaceDir.Right ? Fix64.One : -Fix64.One;
    }

    public override void OnUpdate(Fix64 deltaTime)
    {
        base.OnUpdate(deltaTime);
    }

    protected override void OnReturn()
    {
        _curDir = IsForward ? _initDir : -_initDir;
        _tick = Fix64.Zero;
    }

    protected override void OnTrack(Fix64 deltaTime)
    {
        Fix64 moveStep = deltaTime * _speed * _curDir;
        FixVector3 endPos = _bullet.LogicPos + new FixVector3(moveStep, Fix64.Zero, Fix64.Zero);
        _tick += deltaTime;
        if (_tick < _eventLine.lifeTime)
        {
            MoveTo(endPos, false);
        }
        else
        {
            MoveTo(endPos, true);
        }
    }
}
