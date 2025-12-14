using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using UnityEngine;

public class UnitBulletTrajectoryTrace : UnitBulletTrajectoryBase
{
    BulletEventTrajectoryTrace _eventTrace;
    private FixVector3 _cacheLogicPos;
    private LogicLiveObject _aimObject;
    public UnitBulletTrajectoryTrace(UnitBase unit) : base(unit)
    {
        _eventTrace = _eventTrajectory as BulletEventTrajectoryTrace;
        if(!_eventTrace.updateRotate)
        {
            Unit.Transform.localEulerAngles = Vector3.zero;
        }
    }

    protected override void OnTrack(float deltaTime)
    {
        if (_cacheLogicPos == default)
        {
            _cacheLogicPos = _unitBullet.LogicBullet.LogicPos;
        }
        if (_aimObject != null)
        {
            FixVector3 aimPos = GetAimPos();
            FixVector3 offset = aimPos - _cacheLogicPos;
            Fix64 sqrDistance = FixVector3.SqrMagnitude(offset);
            float moveStep = deltaTime * _speed;
            if (sqrDistance > moveStep * moveStep)
            {
                _cacheLogicPos += offset.GetNormalized() * (Fix64)moveStep;
                SetPos(_cacheLogicPos.FixV3ToV3(), _eventTrace.updateRotate);
            }
            else
            {
                SetPos(aimPos.FixV3ToV3(), _eventTrace.updateRotate);
                if (_bulletData.bulletInfo.delayDisposeTime <= 0)
                {
                    _unitBullet.LogicBullet.SetVisible(false);
                }
            }
        }
    }

    protected override void OnReturn()
    {
        _unitBullet.LogicBullet.SetVisible(true);
        _aimObject = _unitBullet.LogicBullet.IsForward ? _unitBullet.LogicBullet.BulletData.target : _unitBullet.LogicBullet.Caster;
    }

    //初始位置偏移
    private FixVector3 GetAimPos()
    {
        if (_unitBullet.LogicBullet.IsForward)
        {
            if (_eventTrace.aimEnum == BulletTraceAimEnum.RootPoint)
            {
                return _unitBullet.LogicBullet.BulletData.target.LogicPos;
            }
            else
            {
                return _unitBullet.LogicBullet.BulletData.target.HitPos;
            }
        }
        else
        {
            if (_unitBullet.LogicBullet.Caster.Forward == FaceDir.Right)
            {
                return _unitBullet.LogicBullet.Caster.LogicPos + new FixVector3(_unitBullet.LogicBullet.RelativeOffsetX, _unitBullet.LogicBullet.RelativeOffsetY, _unitBullet.LogicBullet.RelativeOffsetZ);
            }
            else
            {
                return _unitBullet.LogicBullet.Caster.LogicPos + new FixVector3(-_unitBullet.LogicBullet.RelativeOffsetX, _unitBullet.LogicBullet.RelativeOffsetY, _unitBullet.LogicBullet.RelativeOffsetZ);
            }
        }
    }
}
