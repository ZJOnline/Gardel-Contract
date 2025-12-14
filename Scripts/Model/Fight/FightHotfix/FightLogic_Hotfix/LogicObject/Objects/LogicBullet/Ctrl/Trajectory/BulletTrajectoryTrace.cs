using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BulletTrajectoryTrace : BulletTrajectoryBase
{
    private BulletEventTrajectoryTrace _eventTrace;
    private LogicLiveObject _aimObject;

    public override void OnDispose()
    {
        base.OnDispose();
    }

    public override void OnInitialize(LogicBullet bullet, IBulletEvent bulletEvent)
    {
        base.OnInitialize(bullet, bulletEvent);
        _eventTrace = bulletEvent as BulletEventTrajectoryTrace;
        EnsureTarget();
    }

    private void EnsureTarget()
    {
        if (_bullet.BulletData.bulletInfo.selWhenEmit)
        {
            LogicSkill logicSkill = _bullet.Caster.GetSkill(_bullet.BulletData.skillId);
            _bullet.BulletData.target = _bullet.BattleLogic.LogicObjectManager.SeekSkillTarget(_bullet.Caster, logicSkill.SkillInfo, true);
        }
    }

    protected override void OnTrack(Fix64 deltaTime)
    {
        if (_aimObject != null)
        {
            FixVector3 aimPos = GetAimPos();
            FixVector3 offset = aimPos - _bullet.LogicPos;
            Fix64 sqrDistance = FixVector3.SqrMagnitude(offset);
            Fix64 moveStep = deltaTime * _speed;
            if (sqrDistance > moveStep * moveStep)
            {
                MoveTo(_bullet.LogicPos + offset.GetNormalized() * moveStep, false);
            }
            else
            {
                MoveTo(aimPos, true);
            }
        }
        else
        {
            _bullet.OnFinish();
        }
    }

    protected override void OnReturn()
    {
        _aimObject = IsForward ? _bullet.BulletData.target : _bullet.Caster;
        if (!IsForward)
        {
            _bullet.AddHitRecord(_bullet.BulletData.target.Gid);
        }
    }

    //初始位置偏移
    private FixVector3 GetAimPos()
    {
        if (IsForward)
        {
            if (_eventTrace.aimEnum == BulletTraceAimEnum.RootPoint)
            {
                return _bullet.BulletData.target.LogicPos;
            }
            else
            {
                return _bullet.BulletData.target.HitPos;
            }
        }
        else
        {
            if (_bullet.Caster.Forward == FaceDir.Right)
            {
                return _bullet.Caster.LogicPos + new FixVector3(_bullet.RelativeOffsetX, _bullet.RelativeOffsetY, _bullet.RelativeOffsetZ);
            }
            else
            {
                return _bullet.Caster.LogicPos + new FixVector3(-_bullet.RelativeOffsetX, _bullet.RelativeOffsetY, _bullet.RelativeOffsetZ);
            }
        }
    }

    protected override void MoveTo_OnlyAimTarget(FixVector3 newPos, bool isReachAimPos)
    {
        base.MoveTo_OnlyAimTarget(newPos, isReachAimPos);
        if (newPos == GetAimPos())
        {
            _bullet.OnCollision(_bullet.BulletData.target);
            _bullet.OnFinish();
        }
    }
}
