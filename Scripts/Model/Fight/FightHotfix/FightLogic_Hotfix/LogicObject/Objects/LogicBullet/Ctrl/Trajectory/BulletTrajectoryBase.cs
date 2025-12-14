using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public abstract class BulletTrajectoryBase : LogicBulletCtrlBase
{
    private BulletEventTrajectoryBase _eventTrajectory;
    protected BulletInfo _bulletInfo;
    private Fix64 _trackDelay;
    protected Fix64 _speed;
    private Fix64 _zLength;

    List<LogicLiveObject> collideList = new List<LogicLiveObject>();
    protected int _curReturnCount;
    /// <summary>
    /// 是否只命中追踪目标
    /// </summary>
    private bool _isOnlyAimTarget;
    public override void OnDispose()
    {
        base.OnDispose();
    }

    public override void OnInitialize(LogicBullet bullet, IBulletEvent bulletEvent)
    {
        base.OnInitialize(bullet, bulletEvent);
        _eventTrajectory = bulletEvent as BulletEventTrajectoryBase;
        _bulletInfo = bullet.BulletData.bulletInfo;
        _speed = (Fix64)_bulletInfo.speed;
        _trackDelay = (Fix64)_eventTrajectory.delayEmit;
        _zLength = (Fix64)_bulletInfo.zLength;
        _isOnlyAimTarget = _bulletInfo.pathType == BULLET_PATH_TYPE.Trace && !_bulletInfo.isHitPasser && _bulletInfo.returnCount == 0;
    }

    public override void OnStart()
    {
        base.OnStart();
        OnReturn();
    }

    public override void OnUpdate(Fix64 deltaTime)
    {
        base.OnUpdate(deltaTime);
        if (_trackDelay > Fix64.Zero)
        {
            _trackDelay -= deltaTime;
            return;
        }
        if(!_bullet.IsFinish)
            OnTrack(deltaTime);
    }

    protected abstract void OnTrack(Fix64 deltaTime);
    protected abstract void OnReturn();

    protected void MoveTo(FixVector3 newPos, bool isReachAimPos)
    {
        if (_isOnlyAimTarget)
        {
            MoveTo_OnlyAimTarget(newPos, isReachAimPos);
        }
        else
        {
            MoveTo_Normal(newPos, isReachAimPos);
        }
    }

    private void MoveTo_Normal(FixVector3 newPos, bool isReachAimPos)
    {
        //检测碰撞
        collideList.Clear();
        List<LogicLiveObject> targetList = _bullet.BattleLogic.LogicObjectManager.GetLiveListInAll(_bullet.Caster.Gid, _bullet.Caster.Camp, TARGET_CAMP_TYPE.All, _bullet.skillConfig.nothitbasement);
        targetList = SkillSeekTargetUtil.SeekSkillTargets(_bullet.Caster, targetList, _bullet.BulletData.skillInfo.seekTargetInfo);
        if (targetList != null)
        {
            LogicLiveObject liveObject;
            for (var i = targetList.Count - 1; i >= 0; i--)
            {
                liveObject = targetList[i];
                bool isInRange = GeometryUtil.IsPointInRectangle(liveObject.LogicPos, _bullet.LogicPos, newPos, _zLength);
                if (isInRange && CanBeHit(liveObject))
                {
                    collideList.Add(liveObject);
                }
            }
        }


        //更新位置
        _bullet.SetLogicPosOnly(newPos);

        //命中检测
        bool isObstruct = false;
        if (collideList.Count > 0)
        {
            if (_bulletInfo.isPenetrate)
            {
                _bullet.OnCollision(collideList);
            }
            else if (IsForward)
            {
                isObstruct = true;
                _bullet.OnCollision(collideList[0]);
            }
        }

        if (isReachAimPos || isObstruct)
        {
            _curReturnCount++;
            if (_curReturnCount <= _bulletInfo.returnCount)
            {
                Return();
                if (isObstruct)
                {
                    _bullet.AddHitRecord(collideList[0].Gid);
                }
            }
            else
            {
                _bullet.OnFinish();
            }
        }
    }

    protected virtual void MoveTo_OnlyAimTarget(FixVector3 newPos, bool isReachAimPos)
    {
        _bullet.SetLogicPosOnly(newPos);
    }

    private void Return()
    {
        _bullet.ClearHitRecord();
        OnReturn();
        _bullet.CastEvent(LogicObjectEvent.BulletReturn);
    }

    protected bool CanBeHit(LogicLiveObject collideTarget)
    {
        return collideTarget == _bullet.BulletData.target || _bulletInfo.isHitPasser;
    }


    public bool IsForward => _curReturnCount % 2 == 0;
}
