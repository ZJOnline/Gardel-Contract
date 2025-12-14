using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet
{
    public class LogicBullet : LogicSkillObject
    {
        protected PetSkillConfig _petSkillConfig;

        private bool _isFinish;
        //private Fix64 _lifeTime;
        //private Fix64 _lifeTimeTicker;
        private Fix64 _speed;

        private LogicBulletData _logicBulletData;
        private BulletInfo _bulletInfo;
        private BulletTrajectoryBase _bulletTrajectory;
        private BulletDeathCtrl _deathCtrl;

        /// <summary>
        /// 记录已命中过的目标
        /// </summary>
        private Dictionary<long, bool> _hitRecordDic;
        /// <summary>
        /// 记录反弹过的目标
        /// </summary>
        private List<long> _bounceMarkList;
        private long _lastBounceGid;

        private Fix64 _relativeOffsetX;
        private Fix64 _relativeOffsetY;
        private Fix64 _relativeOffsetZ;


        //延迟销毁
        private bool _isStartDelayDispose;
        private Fix64 _delayDisposeTick;

        public LogicBullet(LogicObjectType objectType) : base(objectType)
        {
            _hitRecordDic = new Dictionary<long, bool>();
            _bounceMarkList = new List<long>();
        }

        protected override void OnReset()
        {
            base.OnReset();
            _isFinish = false;
            //_lifeTimeTicker = Fix64.Zero;
        }

        public override void OnDispose()
        {
            if (_isDispose)
                return;

            _isFinish = true;
            _petSkillConfig = null;
            if (_bulletTrajectory != null)
            {
                _bulletTrajectory.OnDispose();
                _bulletTrajectory = null;
            }
            if (_deathCtrl != null)
            {
                _deathCtrl.OnDispose();
                _deathCtrl = null;
            }
            _hitRecordDic.Clear();
            ClearBounceMark();
            _lastBounceGid = 0;
            _isStartDelayDispose = false;

            base.OnDispose();
        }

        internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            base.OnSetData(battleLogic, logicData);
            _logicBulletData = logicData as LogicBulletData;
            _petSkillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[_logicBulletData.skillId];
            _bulletInfo = _logicBulletData.bulletInfo;
            _speed = (Fix64)_bulletInfo.speed;
            Fix64 randomX = (Fix64)_bulletInfo.initRelaPosRange.x;
            Fix64 randomY = (Fix64)_bulletInfo.initRelaPosRange.y;
            _relativeOffsetX = (Fix64)_bulletInfo.initRelaPos.x * Caster.ZoomScale + _battleLogic.Random.Range(-randomX, randomX);
            _relativeOffsetY = (Fix64)_bulletInfo.initRelaPos.y * Caster.ZoomScale + _battleLogic.Random.Range(-randomY, randomY);
            _relativeOffsetZ = (Fix64)_bulletInfo.initRelaPosZ;
            if (_logicBulletData.bulletType == BulletType.Normal)
            {
                Emit();
            }
        }

        internal void Emit()
        {
            InitPos();
            _bulletTrajectory = EnsureBulletTrajectory();
            _bulletTrajectory.OnInitialize(this, _bulletInfo.eventTrajectory);
            _bulletTrajectory.OnStart();
            CastEvent(LogicObjectEvent.BulletEmit);
        }

        private void InitPos()
        {
            int sign = Caster.Forward == FaceDir.Right ? 1 : -1;
            LogicPos = Caster.LogicPos + new FixVector3(_relativeOffsetX * sign, _relativeOffsetY, _relativeOffsetZ);
        }

        protected override void OnUpdate(Fix64 deltaTime)
        {
            if (BattleLogic.IsFinish)
                return;
            base.OnUpdate(deltaTime);
            //UpdateLifeTime(deltaTime);
            if (_bulletTrajectory != null)
            {
                _bulletTrajectory.OnUpdate(deltaTime);
            }
            UpdateDelayDispose(deltaTime);
        }

        //private void UpdateLifeTime(Fix64 deltaTime)
        //{
        //    if (_lifeTimeTicker < _lifeTime)
        //    {
        //        _lifeTimeTicker += deltaTime;
        //        if (_lifeTimeTicker >= _lifeTime)
        //        {
        //            OnFinish();
        //        }
        //    }
        //}

        public void OnFinish()
        {
            if (!_isFinish)
            {
                if (_bulletInfo.eventDeath.deathType != BulletDeathType.None)
                {
                    _deathCtrl = new BulletDeathCtrl();
                    _deathCtrl.OnInitialize(this, _bulletInfo.eventDeath);
                    _deathCtrl.OnStart();
                    if (_deathCtrl.Process())
                    {
                        return;
                    }
                }
                TryDispose();
            }
        }

        private void TryDispose()
        {
            _isFinish = true;
            if (_bulletInfo.delayDisposeTime > 0)
            {
                _isStartDelayDispose = true;
                _delayDisposeTick = (Fix64)_bulletInfo.delayDisposeTime;
            }
            else
            {
                OnDispose();
            }
        }

        private void UpdateDelayDispose(Fix64 deltaTime)
        {
            if (_isStartDelayDispose)
            {
                _delayDisposeTick -= deltaTime;
                if (_delayDisposeTick <= Fix64.Zero)
                {
                    _isStartDelayDispose = false;
                    OnDispose();
                }
            }
        }

        public bool IsForward => _bulletTrajectory.IsForward;

        private BulletTrajectoryBase EnsureBulletTrajectory()
        {
            if (_bulletInfo.eventTrajectory.Match(_bulletTrajectory) == false)
            {
                return _bulletInfo.eventTrajectory.CreateInstance();
            }
            return _bulletTrajectory;
        }

        public void OnCollision(LogicLiveObject target)
        {
            if (target != null)
            {
                OnCollision(new List<LogicLiveObject>() { target });
            }
        }

        public void OnCollision(List<LogicLiveObject> targetList)
        {
            if (targetList != null && targetList.Count > 0)
            {
                switch (_logicBulletData.bulletType)
                {
                    case BulletType.Normal:
                        OnCollision_Normal(targetList);
                        break;
                    case BulletType.Around:
                        OnCollision_Around(targetList);
                        break;
                }
            }
        }

        private void OnCollision_Normal(List<LogicLiveObject> targetList)
        {
            var context = BattleLogic.ComputeComponent.OnBeginHit(Caster, _logicBulletData.skillId, _logicBulletData.skillLv);
            for (var i = 0; i < targetList.Count; i++)
            {
                var target = targetList[i];
                if (!_hitRecordDic.ContainsKey(target.Gid))
                {
                    BattleLogic.ComputeComponent.OnHit(target, _logicBulletData.bulletInfo.hitNode, context);
                    _hitRecordDic[target.Gid] = true;
                }
            }
            BattleLogic.ComputeComponent.OnEndHit(context);
        }

        private void OnCollision_Around(List<LogicLiveObject> targetList)
        {
            for (var i = 0; i < targetList.Count; i++)
            {
                for (var j = 0; j < _logicBulletData.skillEffectListForAround.Count; j++)
                {
                    _logicBulletData.skillEffectListForAround[j].Do(Caster, targetList[i], 1);
                    targetList[i].CastEvent(LogicObjectEvent.BodyEffect, _logicBulletData.hitEffectIdForAround);
                }
            }
        }

        #region 命中目标记录
        public void ClearHitRecord()
        {
            _hitRecordDic.Clear();
        }

        public void ClearHitRecordExclude(long excludeGid)
        {
            _hitRecordDic.TryGetValue(excludeGid, out bool value);
            _hitRecordDic.Clear();
            _hitRecordDic[excludeGid] = value;
        }

        public void AddHitRecord(long gid)
        {
            _hitRecordDic[gid] = true;
        }

        public void RemoveHitRecord(long gid)
        {
            _hitRecordDic.Remove(gid);
        }

        public void SetHitRecordDic(Dictionary<long, bool> dic)
        {
            _hitRecordDic = dic;
        }

        public void CopyHitRecordTo(LogicBullet newBullet)
        {
            newBullet.SetHitRecordDic(new Dictionary<long, bool>(_hitRecordDic));
        }
        #endregion

        #region 反弹目标标记
        public void MarkBounceTarget(long gid)
        {
            _lastBounceGid = gid;
            _bounceMarkList.Add(gid);
        }

        public bool HasBounceMark(long gid)
        {
            return _bounceMarkList.Contains(gid);
        }

        public void ClearBounceMark()
        {
            _bounceMarkList.Clear();
        }

        public long GetLastBounceTarget()
        {
            return _lastBounceGid;
        }

        private void SetBounceData(long lastBounceGid, List<long> markList)
        {
            _lastBounceGid = lastBounceGid;
            _bounceMarkList = markList.ToList();
        }

        public void CopyBounceDataTo(LogicBullet newBullet)
        {
            newBullet.SetBounceData(_lastBounceGid, _bounceMarkList);
        }
        #endregion

        public LogicBulletData BulletData => _logicBulletData;
        public Fix64 Speed => _speed;
        public Fix64 RelativeOffsetX => _relativeOffsetX;
        public Fix64 RelativeOffsetY => _relativeOffsetY;
        public Fix64 RelativeOffsetZ => _relativeOffsetZ;

        public PetSkillConfig skillConfig => _petSkillConfig;

        public bool IsFinish => _isFinish;

        public override LogicLiveObject Caster => _logicBulletData.caster;
    }
}
