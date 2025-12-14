using Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl.Skill;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.Path;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;
using static LogicEventCtrl;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public struct AnimationName
    {
        public const string Idle = "idle";
        public const string Dead = "dead";
        public const string FakeDead = "fakeDead";//假死动作
        public const string FakeDeadIdle = "fakeDeadIdle";//假死待机动作
        public const string FakeDieDead = "fakeDieDead";//假死时死亡动作
        public const string Action = "action";
        public const string Walk = "walk";
        public const string Down = "down";//击倒(重击)
        public const string Hit = "hit";//受击
        public const string Flick = "flick";//击退（只有一帧）
        public const string Reborn = "reborn";
        public const string Win = "win";//胜利
        public const string Win1 = "win1";
        public const string Win2 = "win2";
        public const string Skill = "skill";
        public const string Skill1 = "skill1";
        public const string Skill2 = "skill2";
        public const string Skill3 = "skill3";
        public const string Skill4 = "skill4";
    }

    public enum AnimationLoopEnum
    {
        Auto,
        No,
        Loop,
    }

    public enum AnimationAddIdleEnum
    {
        Auto,
        No,
        AddIdle,
    }

    /// <summary>
    /// 可战斗单位（宠物、召唤物、基地）
    /// </summary>
    public abstract class LogicLiveObject : LogicObjectBase
    {
        private LogicLiveData _logicLiveData;
        private Charactor _charactor;
        public LogicObjectExtDataCenter ExtDataCenter { private set; get; }

        protected LogicTimeCtrl _timeCtrl;
        protected LogicSkillCtrl _skillCtrl;
        protected LogicSkillInteractCtrl _skillInteractCtrl;
        protected LogicPathCtrl _pathCtrl;
        protected LogicAICtrl _aiCtrl;
        protected LogicBornCtrl _bornCtrl;
        protected LogicDeathCtrl _deathCtrl;
        protected LogicBuffCtrl _buffCtrl;
        protected LogicHaloCtrl _haloCtrl;
        protected LogicSummonCtrl _summonCtrl;
        protected LogicRushCtrl _rushCtrl;
        protected LogicShieldCtrl _shieldCtrl;
        protected LogicAroundBulletCtrl _aroundBulletCtrl;
        protected LogicScaleCtrl _scaleCtrl;
        public LogicEventCtrl EventCtrl;

        private int _pathTileSize;
        private Fix64 _pathBoundXMin;
        private Fix64 _pathBoundXMax;
        private Fix64 _pathBoundZMin;
        private Fix64 _pathBoundZMax;

        private bool _isDead;

        public LogicLiveObject(LogicObjectType objectType) : base(objectType)
        {
            EventCtrl = new LogicEventCtrl(this);
        }

        protected override void OnReset()
        {
            base.OnReset();
            _isDead = false;
            EventCtrl?.OnReset();
            _timeCtrl?.OnReset();
            _skillCtrl?.OnReset();
            _skillInteractCtrl?.OnReset();
            _pathCtrl?.OnReset();
            _aiCtrl?.OnReset();
            _bornCtrl?.OnReset();
            _deathCtrl?.OnReset();
            _buffCtrl?.OnReset();
            _haloCtrl?.OnReset();
            _summonCtrl?.OnReset();
            _rushCtrl?.OnReset();
            _shieldCtrl?.OnReset();
            _scaleCtrl?.OnReset();
            _aroundBulletCtrl?.OnReset();
        }

        public override void OnDispose()
        {
            _timeCtrl?.Dispose();
            _skillCtrl?.Dispose();
            _skillInteractCtrl?.Dispose();
            _pathCtrl?.Dispose();
            _aiCtrl?.Dispose();
            _bornCtrl?.Dispose();
            _deathCtrl?.Dispose();
            _buffCtrl?.Dispose();
            _haloCtrl?.Dispose();
            _summonCtrl?.Dispose();
            _rushCtrl?.Dispose();
            _shieldCtrl?.Dispose();
            _scaleCtrl?.Dispose();
            _aroundBulletCtrl?.Dispose();
            EventCtrl?.Dispose();

            _charactor.Dispose();
            _charactor = null;
            ExtDataCenter.Dispose();
            ExtDataCenter = null;
            base.OnDispose();
        }

        /// <summary>
        /// 移除不销毁数据，切换场景时统一销毁
        /// </summary>
        public override void OnRemove()
        {
            _timeCtrl?.Dispose();
            _skillInteractCtrl?.Dispose();
            _pathCtrl?.Dispose();
            _aiCtrl?.Dispose();
            _bornCtrl?.Dispose();
            _deathCtrl?.Dispose();
            _buffCtrl?.Dispose();
            _haloCtrl?.Dispose();
            _summonCtrl?.Dispose();
            _rushCtrl?.Dispose();
            _shieldCtrl?.Dispose();
            _scaleCtrl?.Dispose();
            _aroundBulletCtrl?.Dispose();

            base.OnRemove();
        }

        protected override void OnUpdate(Fix64 deltaTime)
        {
            base.OnUpdate(deltaTime);
            if (!BattleLogic.IsFinish)
            {
                if (_timeCtrl != null)
                {
                    _timeCtrl.Update(deltaTime);
                    deltaTime *= _timeCtrl.TimeSpace.TimeScale;
                }
                _timeCtrl?.Update(deltaTime);
                _pathCtrl?.Update(deltaTime);
                _bornCtrl?.Update(deltaTime);
                _buffCtrl?.Update(deltaTime);
                _haloCtrl?.Update(deltaTime);
                _shieldCtrl?.Update(deltaTime);
                _aroundBulletCtrl?.Update(deltaTime);
            }

            _aiCtrl?.Update(deltaTime);
            _deathCtrl?.Update(deltaTime);
            _skillCtrl?.Update(deltaTime);
            _skillInteractCtrl?.Update(deltaTime);
            _rushCtrl?.Update(deltaTime);
        }

        internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            base.OnSetData(battleLogic, logicData);
            _logicLiveData = logicData as LogicLiveData;
            _charactor = new Charactor(this, _logicLiveData.curHp, _logicLiveData.property);
            ExtDataCenter = new LogicObjectExtDataCenter(this);
            LogicPos = _logicLiveData.pos;
            FaceTo(_logicLiveData.initDir == FaceDir.None ? (Camp == CampEnum.Blue ? FaceDir.Right : FaceDir.Left) : _logicLiveData.initDir);
            OnUpdateZoom();
        }

        public int SpineId => _logicLiveData.spineCfgId;

        #region 受击
        //受击动作
        public void BeHitted(HitDisturbType type)
        {
            if (CheckHitted(type))
            {
                switch (type)
                {
                    case HitDisturbType.PathDisturb:
                        if (IsPathing)
                        {
                            bool isSuccAttach = BuffProcessor.AttachBuff(this, BuffId.PathHit, this);
                            if (isSuccAttach)
                                CastEvent(LogicObjectEvent.HitAnimation, type);
                        }
                        break;
                    case HitDisturbType.NoDisturb:
                        CastEvent(LogicObjectEvent.HitAnimation, type);
                        break;
                    default:
                        BuffProcessor.AttachBuff(this, BuffId.ForceHit, this);
                        CastEvent(LogicObjectEvent.HitAnimation, type);
                        break;
                }
            }
        }

        private bool CheckHitted(HitDisturbType type)
        {
            if (LogicObjectType == LogicObjectType.Basement)
                return false;
            if (!IsSelectable)
                return false;
            if (IsPauseAnimation)
                return false;
            if (IsFakeDead)
                return false;

            bool isBoss = this is LogicPet logicPet && logicPet.IsBoss;
            if (isBoss)
            {
                List<int> bossFreeBuff = LogicConfigManager.Instance.GameConfig.bossfreebuff;
                switch (type)
                {
                    case HitDisturbType.ForceDisturb:
                        if (bossFreeBuff.Contains(BuffId.ForceHit))
                        {
                            return false;
                        }
                        break;
                    case HitDisturbType.PathDisturb:
                        if (bossFreeBuff.Contains(BuffId.PathHit))
                        {
                            return false;
                        }
                        break;
                }
            }
            return true;
        }
        #endregion

        #region 时间
        public ILogicTimeSpace GetLogicTimeSpace()
        {
            return _timeCtrl != null ? _timeCtrl.TimeSpace : null;
        }

        public void SetTimeSacle(LogicTimeSpaceEnum type, Fix64 timeScale, Fix64 duration)
        {
            _timeCtrl?.SetTimeScale(type, timeScale, duration);
        }
        #endregion


        #region 缩放
        public void ChangeZoomScale(Fix64 changeScale)
        {
            _scaleCtrl?.ChangeZoomScale(changeScale);
            OnUpdateZoom();
        }

        public void SetZoomScale(Fix64 scale)
        {
            _scaleCtrl?.SetZoomScale(scale);
            OnUpdateZoom();
        }

        private void OnUpdateZoom()
        {
            //更新寻路尺寸
            _pathTileSize = FightMapSetting.ViewSizeToTileSize(RangeRadias * ZoomScale);
            //更新寻路边界
            UpdatePathBound();
        }

        public Fix64 ZoomScale
        {
            get
            {
                if (_scaleCtrl != null)
                {
                    return _scaleCtrl.ZoomScale;
                }
                else
                {
                    return Fix64.One;
                }
            }
        }
        #endregion


        #region 尺寸
        public FixVector3 HitPos => new FixVector3(_logicPos.x, _logicPos.y + LogicLiveData.hitPos * ZoomScale, _logicPos.z);
        //宠物范围半径
        public Fix64 RangeRadias => _logicLiveData.rangeRadias;
        //所占寻路格子尺寸
        public int PathTileSize => _pathTileSize;

        private void UpdatePathBound()
        {
            if (LogicObjectType != LogicObjectType.UIModel)
            {
                var tileSize = Math.Max(1, _pathTileSize);
                int tileXMin = tileSize;
                _pathBoundXMin = BattleLogic.PathContext.GetLogicXByTile(tileXMin);
                int tileXMax = BattleLogic.PathContext.TileNumX - tileSize;
                _pathBoundXMax = BattleLogic.PathContext.GetLogicXByTile(tileXMax);
                int tileYMin = tileSize;
                _pathBoundZMin = BattleLogic.PathContext.GetLogicZByTile(tileYMin);
                int tileYMax = BattleLogic.PathContext.TileNumY - tileSize;
                _pathBoundZMax = BattleLogic.PathContext.GetLogicZByTile(tileYMax);
            }
        }
        #endregion


        #region AI
        public string CurAIStateName => _aiCtrl == null ? string.Empty : _aiCtrl.CurStateName;
        public bool IsAIEnable => _isAIEnable;
        protected bool _isAIEnable = true;
        public void EnableAI(bool isEnable)
        {
            _isAIEnable = isEnable;
            _aiCtrl?.Enable(isEnable);
            StopPath();
        }

        public void ChangeToWinState()
        {
            _aiCtrl?.ChangeToWinState();
        }
        #endregion




        #region 技能
        public virtual void AddSkill(int skillId, int skillLevel)
        {
            _skillCtrl?.AddSkill(skillId, skillLevel);
        }

        public virtual void RemoveSkill(int skillId)
        {
            _skillCtrl?.RemoveSkill(skillId);
        }

        public SkillReleaseData ChooseAvaiableSkill()
        {
            return _skillCtrl?.ChooseAvaiableSkill();
        }

        public SkillReleaseData ChooseAvaiableSkillWithTarget()
        {
            return _skillCtrl?.ChooseAvaiableSkillWithTarget();
        }

        public void UseSkill(SkillReleaseData data)
        {
            _skillCtrl?.UseSkill(data);
        }

        public void UseSkill(int skillId, LogicLiveObject target, bool isTargetNecessary)
        {
            _skillCtrl?.UseSkill(skillId, target, isTargetNecessary);
        }

        public void UseSkill(int skillId)
        {
            _skillCtrl?.UseSkill(skillId);
        }

        public virtual void UseSkill(SkillInfo skillInfo, bool ignorReplace)
        {
            _skillCtrl?.UseSkill(skillInfo, ignorReplace);
        }

        /// <summary>
        /// 首场虚拟战斗，强制使用必杀技
        /// </summary>
        public void UseUltimateSkill()
        {
            _skillCtrl?.UseUltimateSkill();
        }

        public virtual LogicSkill GetSkill(int skillId)
        {
            return _skillCtrl?.GetSkill(skillId);
        }

        public LogicSkill GetBornSkill()
        {
            return _skillCtrl != null ? _skillCtrl.BornSkill : null;
        }

        public LogicSkill GetUltimateSkill()
        {
            return _skillCtrl != null ? _skillCtrl.UltimateSkill : null;
        }

        public LogicSkill GetCurSkill()
        {
            return _skillCtrl != null ? _skillCtrl.CurSkill : null;
        }

        public List<PetSkillData> GetSkillList()
        {
            return _skillCtrl != null ? _skillCtrl.GetSkillList() : null;
        }

        public DictList<int, LogicSkill> GetSkillDic()
        {
            return _skillCtrl != null ? _skillCtrl.GetSkillDic() : null;
        }

        public List<int> GetActiveSkillList()
        {
            return _skillCtrl != null ? _skillCtrl.GetActiveSkillList() : null;
        }

        public virtual List<SkillEffectBase> GetSkillEffectList(int skillId)
        {
            return _skillCtrl.GetSkillEffectList(skillId);
        }

        public SkillEffectBase GetSkillEffect(int skillId, int index)
        {
            return _skillCtrl.GetSkillEffect(skillId, index);
        }

        public virtual SkillEffectBase GetSkillEffectWithRate(int skillId, int index)
        {
            return _skillCtrl.GetSkillEffectWithRate(skillId, index);
        }

        public bool HasSkill(int skillId)
        {
            if (_skillCtrl != null)
            {
                return _skillCtrl.HasSkill(skillId);
            }
            return false;
        }

        public void ChangeNormalSkillRange(Fix64 changeValue)
        {
            _skillCtrl?.ChangeNormalSkillRange(changeValue);
        }

        /// <summary>
        /// 单次减少某个技能的cd(负数为立马冷却）
        /// </summary>
        /// <param name="skillId"></param>
        /// <param name="reduceValue"></param>
        public void ReduceSkillCdTick(int skillId, Fix64 reduceValue)
        {
            _skillCtrl?.ReduceSkillCdTick(skillId, reduceValue);
        }

        public void ReduceUltimateSkillCdTick(Fix64 reduceValue)
        {
            _skillCtrl?.ReduceUltimateSkillCdTick(reduceValue);
        }

        public void PauseSkillCd()
        {
            _skillCtrl?.PauseSkillsCd();
        }

        public void ResumeSkillCd()
        {
            _skillCtrl?.ResumeSkillsCd();
        }

        public void AbortSkill(int skillId)
        {
            _skillCtrl?.AbortSkill(skillId);
        }

        public bool CanUseGeneralAttack
        {
            get
            {
                return IsBorn && !IsDead && !IsFakeDead && CanUseGeneralAttack_SpecialState();
            }
        }

        public bool CanUseSkill
        {
            get
            {
                return IsBorn && !IsDead && !IsFakeDead && CanUseSkill_SpecialState();
            }
        }

        public virtual void AddReplaceSkill(int oldSkillId, int newSkillId, Fix64 replaceRate)
        {
            _skillCtrl?.AddReplaceSkill(oldSkillId, newSkillId, replaceRate);
        }

        public virtual void RemoveReplaceSkill(int skillId)
        {
            _skillCtrl?.RemoveReplaceSkill(skillId);
        }

        public void AddMultiHit(int count, Fix64 addAttackSpeed)
        {
            _skillCtrl?.AddMultiHit(count, addAttackSpeed);
        }

        public void SetCounterHit(LogicLiveObject target, int skillId, Fix64 skillTimeScale)
        {
            _skillCtrl?.SetCounterHit(target, skillId, skillTimeScale);
        }

        public void AddSkillTrigger(int triggerConfigId, LogicLiveObject attacker)
        {
            _skillCtrl?.AddSkillTrigger(triggerConfigId, attacker);
        }

        public void RemoveSkillTrigger(int triggerConfigId)
        {
            _skillCtrl?.RemoveSkillTrigger(triggerConfigId);
        }

        public LogicLiveObject DuelTarget
        {
            get => _skillCtrl == null ? null : _skillCtrl.DuelTarget;
            set { if (_skillCtrl != null) _skillCtrl.DuelTarget = value; }
        }

        public LogicLiveObject GetFlutterTarget(int skillId, bool isIgnoreHitted)
        {
            return _skillCtrl.GetFlutterTarget(skillId, isIgnoreHitted);
        }

        public LogicLiveObject GetSkillTarget(int skillId)
        {
            return _skillCtrl.GetSkillTarget(skillId);
        }

        /// <summary>
        /// 释放技能时释放者坐标
        /// </summary>
        public FixVector3 CurSkillCastPos => _skillCtrl.CastPos;

        public bool IsSkillExecuting => _skillCtrl.IsSkillExecuting;
        #endregion


        #region 技能交互
        public void BeThrown(LogicLiveObject attacker, SkillThrowInfo throwInfo, int skillId, int skillLvl)
        {
            _skillInteractCtrl?.BeThrown(attacker, throwInfo, skillId, skillLvl);
        }

        public void KnockBack(LogicLiveObject attacker, SkillKnockBackInfo knockBackInfo)
        {
            _skillInteractCtrl?.KnockBack(attacker, knockBackInfo);
        }

        public void SkillMove(SkillMoveInfo moveInfo)
        {
            _skillInteractCtrl?.SkillMove(moveInfo);
        }

        public void BeSealed(SkillSealedInfo sealedInfo)
        {
            _skillInteractCtrl?.BeSealed(sealedInfo);
        }

        public void BeAttracted(SkillAttractedInfo attractedInfo)
        {
            _skillInteractCtrl?.BeAttracted(attractedInfo);
        }

        public void StopAttracted(LogicLiveObject attacker)
        {
            _skillInteractCtrl?.StopAttracted(attacker);
        }

        public void Flutter(SkillEventFlutter eventFlutter, int skillLvl)
        {
            _skillInteractCtrl?.Flutter(eventFlutter, skillLvl);
        }

        public void RushTarget(SkillEventRushTarget eventRushTarget, LogicLiveObject target, int skillLvl)
        {
            _skillInteractCtrl?.RushTarget(eventRushTarget, target, skillLvl);
        }

        internal void ToAndFroTarget(SkillEventToAndFroTarget eventToAndFroTarget)
        {
            _skillInteractCtrl?.ToAndFroTarget(eventToAndFroTarget);
        }
        #endregion



        #region 召唤
        public void Summon(int summonCfgId, LogicLiveObject target, FixVector3? pos, int buffId = 0)
        {
            _summonCtrl?.Summon(summonCfgId, target, pos, buffId);
        }

        public bool IsSummonMaxNum(int summonCfgId)
        {
            if (_summonCtrl != null)
            {
                return _summonCtrl.IsMaxNum(summonCfgId);
            }
            return true;
        }

        public List<LogicSummon> GetSummonList()
        {
            if (_summonCtrl != null)
            {
                return _summonCtrl.GetSummonList();
            }
            return null;
        }

        public void KillAllSummons()
        {
            _summonCtrl?.KillAllSummons();
        }
        #endregion


        #region 冲锋
        public void Rush(LogicSkill logicSkill, SkillEventFixRush eventFixRush)
        {
            _rushCtrl?.StartRush(logicSkill, eventFixRush);
        }
        #endregion




        #region 寻路
        public void RefreshSpeed()
        {
            _pathCtrl?.SetSpeed(Speed);
        }

        public bool PathTo(FixVector3 targetPos)
        {
            if (CanPath && _pathCtrl != null)
            {
                return _pathCtrl.PathTo(targetPos);
            }
            return false;
        }

        public void StopPath()
        {
            _pathCtrl?.StopPath();
        }

        public bool IsPathing => _pathCtrl == null ? false : _pathCtrl.IsPathing;

        public virtual bool CanPath
        {
            get
            {
                return IsBorn && !IsDead && !IsFakeDead && CanPath_SpecialState();
            }
        }

        public bool IsIgnorObstacle => _pathCtrl == null ? false : _pathCtrl.IsIgnorObstacle;

        /// <summary>
        /// 向目标点移动一小步
        /// </summary>
        /// <param name="targetPos"></param>
        /// <param name="moveStep"></param>
        /// <param name="isUpdateViewPos"></param>
        /// <param name="type"></param>
        /// <returns>是否达到目标点</returns>
        public bool MoveStep(FixVector3 targetPos, Fix64 moveStep, bool isUpdateViewPos, bool isSmoothViewPos, PosBoundType type)
        {
            FixVector3 distance = targetPos - LogicPos;
            Fix64 distanceSqr = FixVector3.SqrMagnitude(distance);
            FixVector3 dir = distance.GetNormalized();
            if (distanceSqr > moveStep * moveStep)
            {
                SetLogicPosCheckBound(LogicPos + dir * moveStep, isUpdateViewPos, type, isSmoothViewPos);
                return false;
            }
            else
            {
                SetLogicPosCheckBound(targetPos, isUpdateViewPos, type, isSmoothViewPos);
                return true;
            }
        }

        public void SetLogicPosCheckBound(FixVector3 targetPos, bool isUpdateViewPos, PosBoundType type, bool isSmoothViewPos = false)
        {
            if (LogicPos != targetPos)
            {
                switch (type)
                {
                    case PosBoundType.X:
                        targetPos.x = Fix64.Clamp(targetPos.x, _pathBoundXMin, _pathBoundXMax);
                        break;
                    case PosBoundType.Z:
                        targetPos.z = Fix64.Clamp(targetPos.z, _pathBoundZMin, _pathBoundZMax);
                        break;
                    case PosBoundType.All:
                        targetPos.x = Fix64.Clamp(targetPos.x, _pathBoundXMin, _pathBoundXMax);
                        targetPos.z = Fix64.Clamp(targetPos.z, _pathBoundZMin, _pathBoundZMax);
                        break;
                }
                if (isUpdateViewPos)
                {
                    if (isSmoothViewPos)
                    {
                        ChangePosSmooth(targetPos);
                    }
                    else
                    {
                        LogicPos = targetPos;
                    }
                }
                else
                {
                    SetLogicPosOnly(targetPos);
                }
            }
        }

        public FixVector3 GetNearPosWithTarget(LogicLiveObject target, Fix64 gap, int sign = 1)
        {
            int targetTileX = BattleLogic.PathContext.GetTileXByLogicX(target.LogicPosX);
            int targetTileY = BattleLogic.PathContext.GetTileYByLogicZ(target.LogicPosZ);
            int selfTileSize = PathTileSize;
            int targetTileSize = target.PathTileSize;
            int offsetTile = selfTileSize + targetTileSize;
            int newTileX = targetTileX + offsetTile * sign;
            newTileX = BattleLogic.PathContext.ClampTileX(newTileX, selfTileSize);
            int newTileY = BattleLogic.PathContext.ClampTileY(targetTileY, selfTileSize);
            var newLogicPos = BattleLogic.PathContext.GetLogicPosByTilePos(newTileX, newTileY);
            newLogicPos = new FixVector3(newLogicPos.x + gap * sign, Fix64.Zero, target.LogicPosZ);
            return newLogicPos;
        }
        #endregion



        #region 出生
        public bool IsBorn
        {
            get
            {
                if (_bornCtrl != null)
                {
                    return _bornCtrl.IsBorn;
                }
                return true;
            }
        }

        public void Reborn(int bornId)
        {
            _bornCtrl?.Reborn(bornId);
        }
        #endregion

        #region 死亡
        public bool IsDead
        {
            get
            {
                if (_deathCtrl != null)
                {
                    return _deathCtrl.IsDead;
                }
                return _isDead;
            }
        }

        public void Killed()
        {
            if (IsInfiniteHp)
                return;
            //return;
            if (!_isDead)
            {
                bool isRealDead = true;
                if (_deathCtrl != null)
                {
                    isRealDead = _deathCtrl.PreDeadHandle();
                }

                if (isRealDead)
                {
                    _isDead = true;
                    _deathCtrl?.InitDieCtrl(LogicLiveData.deathId);
                    KillByType();
                    _battleLogic.EventComponent.Dispatch(ETModel.EventId.LiveObjectDead, this);
                    EventCtrl.Dispatch(LogicEventId.Killed, this);
                    _buffCtrl?.ClearBuffsWhenDie();
                    _skillCtrl?.AbortCurSkill();
                }
            }
        }
        protected virtual void KillByType() { }


        public void FakeDead(FakeDeadData fakeDeadData)
        {
            _deathCtrl?.InitFakeDieCtrl(fakeDeadData);
        }
        public bool IsFakeDead
        {
            get
            {
                if (_deathCtrl != null)
                {
                    return _deathCtrl.IsFakeDead;
                }
                return false;
            }
        }

        //死亡预处理
        public void RegistPreDeadHandler(Func<bool> func)
        {
            _deathCtrl?.RegistPreDeadHandler(func);
        }

        public void UnRegistPreDeadHandler(Func<bool> func)
        {
            _deathCtrl.UnRegistPreDeadHandler(func);
        }
        #endregion


        #region Buff
        public bool AttachBuff(BuffData buffData, int count)
        {
            if (_buffCtrl == null)
                return false;

            bool isSucc = _buffCtrl.Attach(buffData, count);
            return isSucc;
        }


        public void RemoveBuffByConfigId(int buffConfigId)
        {
            _buffCtrl?.RemoveByConfigId(buffConfigId);
        }

        public void RemoveBuffByAttacker(LogicLiveObject attacker, int buffConfigId, int count = -1)
        {
            _buffCtrl?.RemoveByAttacker(attacker, buffConfigId, count);
        }

        //清除所有debuff
        public void ClearAllDebuffs()
        {
            _buffCtrl?.ClearAllDebuffs();
        }

        //清除所有增益buff
        public void ClearAllBenifitBuffs()
        {
            _buffCtrl?.ClearAllBenifitBuffs();
        }

        //清除所有控制型buff
        public void ClearAllControlBuffs()
        {
            _buffCtrl?.ClearAllControlBuffs();
        }

        public bool HasBuff(int buffConfigId)
        {
            if (_buffCtrl == null)
            {
                return false;
            }
            else
            {
                return _buffCtrl.HasBuff(buffConfigId);
            }
        }

        public bool HasBuffByBenefitType(int benefitType)
        {
            if (_buffCtrl == null)
            {
                return false;
            }
            else
            {
                return _buffCtrl.HasBuffByBenefitType(benefitType);
            }
        }

        public bool HasBuffByControlType(int controlType)
        {
            if (_buffCtrl == null)
            {
                return false;
            }
            else
            {
                return _buffCtrl.HasBuffByControlType(controlType);
            }
        }

        public BuffBase GetBuff(int buffCfgId)
        {
            return _buffCtrl.GetBuff(buffCfgId);
        }

        public List<BuffBase> GetAllBuffs()
        {
            return _buffCtrl.GetAllBuffs();
        }

        public void ChangeBuffLifeTime(int buffConfigId, Fix64 changeTime)
        {
            _buffCtrl?.ChangeBuffLifeTime(buffConfigId, changeTime);
        }

        public int GetBuffRealStackCount(int buffConfigId)
        {
            return _buffCtrl == null ? 0 : _buffCtrl.GetBuffRealStackCount(buffConfigId);
        }
        #endregion

        #region 光环
        public void AddHalo(int haloConfigId)
        {
            _haloCtrl?.AddHalo(haloConfigId);
        }

        public void RemoveHalo(int haloConfigId)
        {
            _haloCtrl?.RemoveHalo(haloConfigId);
        }

        public List<Halo_Base> GetAllHalos()
        {
            if (_haloCtrl != null)
            {
                return _haloCtrl.GetAllHalos();
            }
            return null;
        }
        #endregion

        #region 护盾
        public void AddShield(ShieldData shieldData)
        {
            _shieldCtrl?.AddShield(shieldData);
        }

        public void RemoveShield(int shieldConfigId)
        {
            _shieldCtrl?.RemoveShield(shieldConfigId);
        }

        public void RemoveAllShields()
        {
            _shieldCtrl?.RemoveAllShields();
        }

        public bool HasShield()
        {
            if (_shieldCtrl != null)
            {
                return _shieldCtrl.HasShield();
            }
            return false;
        }


        public List<LogicShield> GetAllShields()
        {
            if (_shieldCtrl != null)
            {
                return _shieldCtrl.AllShields;
            }
            return null;
        }
        #endregion

        #region 环绕子弹
        public void AddAroundBullet(int cfgId, int num)
        {
            if (!IsDead && _aroundBulletCtrl != null)
            {
                _aroundBulletCtrl.AddAroundBullet(cfgId, num);
            }
        }

        public void EmitAllAroundBullets(LogicLiveObject target)
        {
            _aroundBulletCtrl?.EmitAllBulletsToTarget(target);
        }

        public List<LogicBullet> GetAroundBullets()
        {
            return _aroundBulletCtrl.BulletList;
        }

        public PetSkillAroundBullet GetAroundBulletConfig()
        {
            return _aroundBulletCtrl.Config;
        }
        #endregion


        #region 属性
        public bool IsInfiniteHp { get => _charactor.IsInfiniteHp; set => _charactor.IsInfiniteHp = value; }
        public Fix64 CurHp => IsInfiniteHp ? _charactor.MaxHp : _charactor.CurHp;
        public Fix64 MaxHp => _charactor.MaxHp;
        /// <summary>
        /// 当前血量比例
        /// </summary>
        public Fix64 CurHpRate => CurHp / MaxHp;
        /// <summary>
        /// 当前血量百分比
        /// </summary>
        public Fix64 CurHpPersentRate => CurHp * PropertyUtil.PERSCENT_RATE / MaxHp;
        public Fix64 InitMaxHp => _charactor.InitMaxHp;
        public Fix64 AvaiableMaxHp => _charactor.AvaiableMaxHp;
        public Fix64 Speed => _charactor.Speed / PropertyUtil.PERSCENT_RATE * LogicConfigManager.Instance.GameConfig.basespeed;
        public Fix64 AttackSpeed => _charactor.AttackSpeed;


        public Fix64 GetAttribute(AttributeEnum attrId)
        {
            return _charactor.GetAttribute(attrId);
        }

        internal Fix64 GetAttributeValue(AttributeEnum attrId)
        {
            return _charactor.GetAttributeValue(attrId);
        }

        internal Dictionary<AttributeEnum, Fix64> GetBaseAttrDic()
        {
            return _charactor.GetBaseAttrDic();
        }

        public void ChangeAttribute(AttributeEnum attrId, Fix64 changeValue, AttrParamEnum paramEnum, ChangeMaxHpEnum changeHpEnum = ChangeMaxHpEnum.SameValue)
        {
            _charactor?.ChangeAttribute(attrId, changeValue, paramEnum, changeHpEnum);
        }

        public void SetAttribute(AttributeEnum attrId, Fix64 value)
        {
            _charactor?.SetAttribute(attrId, value);
        }

        public Fix64 GetCombineAttribute(AttributeEnum attrId)
        {
            return _charactor.GetCombineAttribute(attrId);
        }


        private void ChangeDisableMaxHp(Fix64 damage, bool isDmgMaxHp, LogicLiveObject attacker)
        {
            if (!IsInfiniteHp && LogicObjectType != LogicObjectType.Basement)
            {
                Fix64 dmgMaxHpRate = FightFormula.CaculateSublethalDamageRate(isDmgMaxHp, attacker, this);
                _charactor.ChangeDisableMaxHp(damage * dmgMaxHpRate);
            }
        }

        internal void Suck(Fix64 suckValue)
        {
            if (BattleLogic.IsFinish)
                return;
            if (suckValue <= Fix64.Zero)
                return;
            suckValue = _battleLogic.LogicObjectHandler.Handle(LogicObjectHandlerEnum.Suck, this, suckValue);
            Fix64 lackHp = AvaiableMaxHp - CurHp;
            if (suckValue > lackHp)
            {
                Fix64 overFlow = suckValue - lackHp;
                _battleLogic.LogicObjectHandler.Handle(LogicObjectHandlerEnum.SuckOverFlow, this, overFlow);
                suckValue = lackHp;
            }
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.StatisticCure, this, this, suckValue);
            ChangeCurHp(suckValue, FIGHT_HUD_TYPE.Cure, (int)suckValue, false);
        }

        internal void Damaged(Fix64 damage, FIGHT_HUD_TYPE hudType, LogicLiveObject attacker, bool isDmgMaxHp = false, bool isReboundDmg = false)
        {
            if (!CheckChangeHpAvaiable(damage))
                return;
            //免伤或隐身
            if (IsDamageFree || !IsVisible)
                return;
            if (LogicObjectType == LogicObjectType.Basement && damage >= Fix64.Ten)
            {
                damage = Fix64.One;
            }

            damage = _battleLogic.LogicObjectHandler.Handle(LogicObjectHandlerEnum.Damaged, this, damage);
            damage = _battleLogic.LogicObjectHandler.Handle(LogicObjectHandlerEnum.Damage, attacker, damage);

            //护盾吸收伤害
            damage = ShieldDmg(damage);
            //受到致命伤
            if (CurHp - damage <= Fix64.Zero)
            {
                damage = EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.SufferFatal, attacker, damage);
            }
            //反伤
            damage = ProcessRebound(attacker, damage, isReboundDmg);
            //吸血
            ProcessSuck(attacker, damage);

            if (damage <= Fix64.Zero)
                return;

            damage = EventCtrl.DispatchReturnEvent(ReturnEventId.BeDamagedPre_AfterProcess, attacker, damage);
            //致死伤害，减少最大血量
            ChangeDisableMaxHp(damage, isDmgMaxHp, attacker);
            DamagedDirectly(damage, hudType, attacker, false);
        }


        internal void DamagedDirectly(Fix64 damage, FIGHT_HUD_TYPE hudType, LogicLiveObject attacker, bool needCheck = true)
        {
            if (needCheck && !CheckChangeHpAvaiable(damage))
                return;
            var realDamage = Fix64.Min(damage, CurHp + Fix64.One);
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.StatisticDamage, attacker, this, realDamage);
            ChangeCurHp(-realDamage, hudType, -(int)damage, PetConfigUtil.IsRestraint(attacker.Race, Race));
            EventCtrl.Dispatch(LogicEventId.BeDamagedPost, attacker, damage);
            if (hudType == FIGHT_HUD_TYPE.Critical)
            {
                EventCtrl.Dispatch(LogicEventId.BeCritDamagedPost, attacker);
                attacker.EventCtrl.Dispatch(LogicEventId.CritDamagePost);
            }
            if (IsDead)
            {
                attacker.EventCtrl.Dispatch(LogicEventId.KillEnemy, this);
            }
        }

        internal void Cured(Fix64 cure, FIGHT_HUD_TYPE hudType, LogicLiveObject attacker)
        {
            if (!CheckChangeHpAvaiable(cure))
                return;
            if (LogicObjectType == LogicObjectType.Basement)
                return;
            //重伤无法回血
            if (HasSpecialState(FightSpecialStateEnum.SeriousInjury))
                return;
            cure = _battleLogic.LogicObjectHandler.Handle(LogicObjectHandlerEnum.Cured, this, cure);
            cure = EventCtrl.DispatchReturnEvent(ReturnEventId.BeCuredPre_AfterProcess, attacker, cure);
            CuredDirectly(cure, hudType, attacker, false);
        }

        internal void CuredDirectly(Fix64 cure, FIGHT_HUD_TYPE hudType, LogicLiveObject attacker, bool needCheck = true)
        {
            if (needCheck && !CheckChangeHpAvaiable(cure))
                return;

            cure = Fix64.Min(cure, AvaiableMaxHp - CurHp);
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.StatisticCure, attacker, this, cure);
            ChangeCurHp(cure, hudType, (int)cure, false);
        }

        private bool CheckChangeHpAvaiable(Fix64 value)
        {
            if (BattleLogic.IsFinish)
                return false;
            if (IsDead)
                return false;
            if (value <= Fix64.Zero)
                return false;
            if (LogicObjectType == LogicObjectType.Player)
                return false;
            return true;
        }

        private void ChangeCurHp(Fix64 changeHp, FIGHT_HUD_TYPE hudType, int intChangeHp, bool isRestraint)
        {
            if (changeHp == Fix64.Zero)
                return;
            CurHpChangePreProcess(changeHp);
            SetCurHp(CurHp + changeHp);
            CurHpChangeByType(changeHp);

            EventCtrl.Dispatch(LogicEventId.ChangeCurHp);
            if (intChangeHp != 0)
            {
                CastEvent(LogicObjectEvent.FightHudHp, hudType, intChangeHp, isRestraint);
            }
        }

        private Fix64 ShieldDmg(Fix64 damage)
        {
            if (_shieldCtrl != null)
            {
                damage = _shieldCtrl.ShieldDmg(damage);
            }
            return damage;
        }

        private Fix64 ProcessRebound(LogicLiveObject attacker, Fix64 damage, bool isReboundDmg)
        {
            if (isReboundDmg)
                return damage;
            Fix64 reboundRate = GetAttribute(AttributeEnum.Rebound);
            if (reboundRate > Fix64.Zero)
            {
                var rebound = damage * reboundRate / PropertyUtil.PERSCENT_RATE;
                damage -= rebound;
                attacker.Damaged(rebound, FIGHT_HUD_TYPE.NormalDmg, this, false, true);
            }
            return damage;
        }

        private void ProcessSuck(LogicLiveObject attacker, Fix64 damage)
        {
            if (LogicObjectType == LogicObjectType.Basement)//不能吸基地
                return;
            if (attacker.IsDead)
                return;
            Fix64 suckRate = attacker.GetAttribute(AttributeEnum.Suck);
            if (suckRate > Fix64.Zero)
            {
                var suckValue = damage * suckRate / PropertyUtil.PERSCENT_RATE;
                attacker.Suck(suckValue);
            }
        }

        public void SetCurHp(Fix64 curHp)
        {
            if (CurHp != curHp)
            {
                _charactor.SetCurHp(curHp);
                if (CurHp <= Fix64.Zero)
                {
                    Killed();
                }
            }
        }

        protected virtual void CurHpChangeByType(Fix64 changeHp) { }
        protected virtual void CurHpChangePreProcess(Fix64 changeHp) { }
        #endregion



        #region 特殊状态
        public void AddSpecialState(FightSpecialStateEnum stateEnum, int count = 1)
        {
            AddSpecialState((int)stateEnum, count);
        }

        public void AddSpecialState(int stateEnum, int count = 1)
        {
            bool oldHasState = HasSpecialState(stateEnum);
            bool oldCanMove = CanPath_SpecialState();
            bool oldIsPauseAnimation = IsPauseAnimation;
            bool oldIsPauseSkillCd = IsPauseSkillCd;

            _charactor.AddSpecialState(stateEnum, count);

            bool newHasState = HasSpecialState(stateEnum);
            bool newCanMove = CanPath_SpecialState();
            bool newIsPauseAnimation = IsPauseAnimation;
            bool newIsPauseSkillCd = IsPauseSkillCd;

            RefreshMove_SpecialState(oldCanMove, newCanMove);
            RefreshAnimation_SpecialState(oldIsPauseAnimation, newIsPauseAnimation);
            RefreshPauseSkillCd_SpecialState(oldIsPauseSkillCd, newIsPauseSkillCd);

            if (!CanUseGeneralAttack_SpecialState())
            {
                _skillCtrl.AbortGeneralAttack();
            }
            if (!CanUseSkill_SpecialState())
            {
                _skillCtrl.AbortSkill();
            }

            //if (oldHasState != newHasState)
            //{
            //    OnStateChange(stateEnum, true);
            //}
        }

        public void RemoveSpecialState(FightSpecialStateEnum stateEnum, int count = 1)
        {
            RemoveSpecialState((int)stateEnum, count);
        }

        internal void RemoveSpecialState(int stateEnum, int count = 1)
        {
            bool oldHasState = HasSpecialState(stateEnum);
            bool oldCanMove = CanPath_SpecialState();
            bool oldIsPauseAnimation = IsPauseAnimation;
            bool oldIsPauseSkillCd = IsPauseSkillCd;

            _charactor.RemoveSpecialState(stateEnum, count);

            bool newHasState = HasSpecialState(stateEnum);
            bool newCanMove = CanPath_SpecialState();
            bool newIsPauseAnimation = IsPauseAnimation;
            bool newIsPauseSkillCd = IsPauseSkillCd;

            RefreshMove_SpecialState(oldCanMove, newCanMove);
            RefreshAnimation_SpecialState(oldIsPauseAnimation, newIsPauseAnimation);
            RefreshPauseSkillCd_SpecialState(oldIsPauseSkillCd, newIsPauseSkillCd);

            //if (oldHasState != newHasState)
            //{
            //    OnStateChange(stateEnum, false);
            //}
        }

        //private void OnStateChange(int state, bool isAdd)
        //{
        //    FightSpecialStateEnum stateEnum = (FightSpecialStateEnum)state;
        //    if (isAdd)
        //    {
        //        switch (stateEnum)
        //        {
        //            case FightSpecialStateEnum.ControlFree:
        //                ClearAllControlBuffs();
        //                break;
        //        }
        //    }
        //}

        internal bool HasSpecialState(FightSpecialStateEnum stateEnum)
        {
            return HasSpecialState((int)stateEnum);
        }

        internal bool HasSpecialState(int stateEnum)
        {
            return _charactor.HasSpecialState(stateEnum);
        }

        //是否可移动
        private bool CanPath_SpecialState()
        {
            return _charactor.CanPath_SpecialState;
        }

        //是否可使用普攻
        private bool CanUseGeneralAttack_SpecialState()
        {
            return _charactor.CanUseNormalAttack_SpecialState;
        }

        //是否可使用技能
        private bool CanUseSkill_SpecialState()
        {
            return _charactor.CanUseSkill_SpecialState;
        }

        //是否可播放动作
        private bool IsPauseAnimation_SpecialState()
        {
            return _charactor.IsPauseAnimation_SpecialState;
        }

        //是否暂停技能cd
        private bool IsPauseSkillCd_SpecialState()
        {
            return _charactor.IsPauseSkillCd_SpecialState;
        }

        //是否异常状态
        public bool IsException => _charactor.IsException;

        private void RefreshMove_SpecialState(bool oldMove, bool newMove)
        {
            if (oldMove != newMove)
            {
                if (!newMove)
                {
                    StopPath();
                }
            }
        }

        private void RefreshAnimation_SpecialState(bool oldPause, bool newPause)
        {
            if (oldPause != newPause)
            {
                if (newPause)
                {
                    CastEvent(LogicObjectEvent.PauseAnimation);
                }
                else
                {
                    CastEvent(LogicObjectEvent.ResumeAnimation);
                }
            }
        }

        private void RefreshPauseSkillCd_SpecialState(bool oldPause, bool newPause)
        {
            if (oldPause != newPause)
            {
                if (newPause)
                {
                    PauseSkillCd();
                }
                else
                {
                    ResumeSkillCd();
                }
            }
        }
        #endregion


        #region 仇恨
        private LogicLiveObject _aggroTarget;
        public void AddAggroTarget(LogicLiveObject target)
        {
            _aggroTarget = target;
            StopPath();
        }
        public void RemoveAggroTarget(LogicLiveObject target)
        {
            if (target == null || _aggroTarget == null)
                return;
            if (target.Gid == _aggroTarget.Gid)
            {
                _aggroTarget = null;
            }
        }

        public LogicLiveObject GetAggroTarget()
        {
            if (_aggroTarget != null && _aggroTarget.IsSelectable)
            {
                return _aggroTarget;
            }
            return null;
        }
        #endregion


        public LogicLiveData LogicLiveData => _logicLiveData;

        public virtual int Level => 0;
        /// <summary>
        /// 种族
        /// </summary>
        public virtual int Race => 0;
        /// <summary>
        /// 品质
        /// </summary>
        public virtual int Rarity => 1;

        /// <summary>
        /// 是否可被选中
        /// </summary>
        public virtual bool IsSelectable => IsBorn && !IsDead && IsVisible && _charactor.CanSelect_SpecialState;

        /// <summary>
        /// 是否免疫伤害
        /// </summary>
        public bool IsDamageFree => !_charactor.CanBeDmged_SpecialState;

        /// <summary>
        /// 是否免控
        /// </summary>
        public bool IsControlFree => HasSpecialState(FightSpecialStateEnum.ControlFree);

        public bool IsPauseAnimation => IsPauseAnimation_SpecialState();
        private bool IsPauseSkillCd => IsPauseSkillCd_SpecialState();
    }
}
