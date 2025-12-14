using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill
{
    public class LogicSkill
    {
        private bool _canUse;
        private LogicLiveObject _caster;
        private LiveObjectCtrlBase _skillCtrl;
        private PetSkillConfig _skillConfig;
        private PetSkillLevelConfig _skillLevelConfig;
        private SkillType _skillType;
        private SkillKindEnum _skillKind;
        private SkillInfo _skillInfo;
        private List<SkillProgress> _progressList;
        private SkillConBaseChecker _conditionChecker;

        private List<SkillEffectBase> _skillEffectList = new List<SkillEffectBase>();
        private List<SkillEffectBase> _initSkillEffect = new List<SkillEffectBase>();//初始自带技能效果

        private SKILL_STATE_TYPE? _skillStateType;
        private bool _executing = false;
        private bool _isCd = false;
        private bool _isPauseCd = false;
        private Fix64 _originalCd;//初始cd
        private Fix64 _cd;//缩减后的真实cd
        private Fix64 _cdTick;
        private Fix64 _cdPersent;
        private readonly Fix64 MinCdPersent;
        private Fix64 _timeScale = Fix64.One;
        private Fix64 _freezeTimeDuration;

        private FixVector3? _skillPos;

        //标记点
        private FixVector3 _markPos;
        private FaceDir _markFaceDir;

        //已经被扑过的目标
        private List<long> _flutterTargetList;

        public LogicSkill(LogicLiveObject liveObject, LiveObjectCtrlBase skillCtrl, PetSkillConfig petSkillConfig, PetSkillLevelConfig petSkillLevelConfig)
        {
            _canUse = true;
            _caster = liveObject;
            _skillCtrl = skillCtrl;
            _skillConfig = petSkillConfig;
            _skillLevelConfig = petSkillLevelConfig;
            _skillType = (SkillType)petSkillConfig.type;
            _skillKind = (SkillKindEnum)_skillConfig.kind;
            _progressList = new List<SkillProgress>();
            _originalCd = _cd = (Fix64)_skillLevelConfig.cd;
            _cdTick = (Fix64)_skillLevelConfig.initcd;
            _isCd = _cdTick > Fix64.Zero;
            _cdPersent = PropertyUtil.PERSCENT_RATE;
            MinCdPersent = (Fix64)LogicConfigManager.Instance.GameConfig.minskillcdpersent;
            AddSkillEffect(_skillLevelConfig);
            AddInitSkillEffect(_skillLevelConfig.initskilleffect);
            InitFreezeTime();
        }

        public void OnDispose(bool release)
        {
            if (_executing)
            {
                _executing = false;
                SetStateType(null);
                _skillPos = null;
                ClearFlutterTarget();
                CurTarget = null;
            }
            for (int i = 0; i < _progressList.Count; ++i)
            {
                _progressList[i].Dispose(release);
            }
            if (release)
            {
                DisposeSkillEffect();
                DisposeInitSkillEffect();
                _isCd = false;
                _isPauseCd = false;
                _caster = null;
                _skillCtrl = null;
                _skillConfig = null;
                _skillInfo = null;
                _progressList.Clear();
                if (_conditionChecker != null)
                {
                    _conditionChecker.Dispose();
                    _conditionChecker = null;
                }
            }
        }

        public void InitSkillInfo(SkillInfo skillInfo)
        {
            _skillInfo = skillInfo;
            InitProgress(skillInfo);
            InitConditions(skillInfo);
        }

        private void InitProgress(SkillInfo skillInfo)
        {
            if (_progressList.Count > 0)
            {
                for (int i = 0; i < _progressList.Count; i++)
                {
                    _progressList[i].Dispose(true);
                }
                _progressList.Clear();
            }

            if (skillInfo != null)
            {
                for (int i = 0; i < skillInfo.skillEvents.Count; ++i)
                {
                    SkillEventBase skillEvent = skillInfo.skillEvents[i];
                    SkillProgress sp = SkillProgressPool.Instance.GetSkillProgress();
                    sp.InitSkillEvent(this, skillEvent, Fix64.Zero);
                    _progressList.Add(sp);
                }
            }
        }

        private void InitConditions(SkillInfo skillInfo)
        {
            _conditionChecker = SkillConBaseChecker.InstanceChecker(this, skillInfo.skillCondition, null);
            if (_skillType == SkillType.Passive)
            {
                _conditionChecker = SkillConBaseChecker.InstanceChecker(this, skillInfo.skillCondition, OnConditionTrigger);
            }
            else
            {
                _conditionChecker = SkillConBaseChecker.InstanceChecker(this, skillInfo.skillCondition, null);
            }
        }

        #region 技能命中效果
        private void AddSkillEffect(PetSkillLevelConfig skillLvlConfig)
        {
            _skillEffectList = SkillEffectManager.Instance.ObtainList(skillLvlConfig.abilitylist);
        }

        private void DisposeSkillEffect()
        {
            SkillEffectManager.Instance.FreeList(_skillEffectList);
            _skillEffectList.Clear();
        }

        public List<SkillEffectBase> GetSkillEffectList()
        {
            return _skillEffectList;
        }

        public SkillEffectBase GetSkillEffect(int skillId, int index)
        {
            List<SkillEffectBase> list = GetSkillEffectList();
            if (list != null && index < list.Count)
            {
                return list[index];
            }
            return null;
        }

        public SkillEffectBase GetSkillEffectWithRate(int skillId, int index)
        {
            int rate = GetSkillEffectRate(skillId, index);
            bool isInRate = _caster.BattleLogic.Random.IsInRate((Fix64)rate);
            if (isInRate)
            {
                SkillEffectBase skillEffect = GetSkillEffect(skillId, index);
                return skillEffect;
            }
            else
            {
                return null;
            }
        }

        private int GetSkillEffectRate(int skillId, int index)
        {
            if (_skillLevelConfig.abilityrate == null || index >= _skillLevelConfig.abilityrate.Count)
            {
                return 100;
            }
            else
            {
                int rate = _skillLevelConfig.abilityrate[index];
                return rate <= 0 ? 100 : rate;
            }
        }
        #endregion


        #region 初始自带技能效果
        private void AddInitSkillEffect(List<List<float>> argsList)
        {
            SkillEffectBase skillEffect;
            for (var i = 0; i < argsList.Count; i++)
            {
                skillEffect = SkillEffectManager.Instance.Obtain(argsList[i]);
                _initSkillEffect.Add(skillEffect);
            }
        }

        private void DisposeInitSkillEffect()
        {
            SkillEffectManager.Instance.FreeList(_initSkillEffect);
            _initSkillEffect.Clear();
        }

        public void DoInitSkillEffect()
        {
            for (var i = 0; i < _initSkillEffect.Count; i++)
            {
                _initSkillEffect[i].Do(_caster, _caster, 1);
            }
        }
        #endregion

        #region 技能时停
        private void InitFreezeTime()
        {
            var battleType = Caster.BattleLogic.BattleType;
            bool isFreezeTimeOpen = false;
            if (battleType == C_BattleTypeEnum.PVP)
            {
                isFreezeTimeOpen = LogicConfigManager.Instance.GameConfig.pvpskillfrozentimeswitch;
            }
            else if (battleType == C_BattleTypeEnum.PVE)
            {
                isFreezeTimeOpen = Caster.Camp == Caster.BattleLogic.SelfCamp;
            }
            if (isFreezeTimeOpen)
            {
                _freezeTimeDuration = _skillLevelConfig.freezetimeduration;
            }
            else
            {
                _freezeTimeDuration = Fix64.Zero;
            }
        }

        private void SkillFreezeTime()
        {
            if (_freezeTimeDuration > Fix64.Zero)
            {
                Caster.BattleLogic.TimeComponent.SetSkillFreeze(Caster, _freezeTimeDuration);
            }
        }

        #endregion

        private void OnConditionTrigger()
        {
            if (CanUse)
            {
                UseSkill();
            }
        }

        public void OnUpdate(Fix64 deltaTime)
        {
            UpdateCd(deltaTime);
            UpdateExecute(deltaTime);
        }

        private void UpdateCd(Fix64 deltaTime)
        {
            if (_isCd && !_isPauseCd)
            {
                _cdTick -= deltaTime;
                if (_cdTick <= Fix64.Zero)
                {
                    _cdTick = Fix64.Zero;
                    _isCd = false;
                }
            }
        }

        private void UpdateExecute(Fix64 deltaTime)
        {
            if (!_executing)
            {
                return;
            }
            Fix64 realDeltaTime = deltaTime * TimeScale;
            for (int i = 0, count = _progressList.Count; i < count; i++)
            {
                _progressList[i].OnUpdate(realDeltaTime);
            }

            if (_skillStateType.HasValue)
            {
                if (_skillStateType == SKILL_STATE_TYPE.End)
                {
                    OnDispose(false);
                }
            }
        }

        private bool CheckCondition()
        {
            if (_conditionChecker == null)
            {
                return true;
            }
            else
            {
                return _conditionChecker.IsMatch();
            }
        }


        public void UseSkill(bool startCd = true)
        {
            _executing = true;
            SkillFreezeTime();
            if (startCd)
            {
                StartCD();
            }
            OnUpdate(Fix64.Zero);
        }

        public void UseSkill(FixVector3 pos)
        {
            _executing = true;
            _skillPos = pos;
            OnUpdate(Fix64.Zero);
        }

        public void StartCD()
        {
            if (_skillLevelConfig.cd > 0)
            {
                _isCd = true;
                _cdTick = _cd;
            }
        }

        public void PauseCD()
        {
            _isPauseCd = true;
        }

        public void ResumeCD()
        {
            _isPauseCd = false;
        }

        /// <summary>
        /// 停止技能
        /// </summary>
        public void Stop()
        {
            OnDispose(false);
        }




        public void SetStateType(SKILL_STATE_TYPE? stateType)
        {
            _skillStateType = stateType;
        }

        public void ChangeSkillRange(Fix64 changeValue)
        {
            if (_skillInfo != null)
            {
                _skillInfo.ChangeSkillRange(changeValue);
            }
        }

        /// <summary>
        /// 单次减少cd值(负数为立马冷却）
        /// </summary>
        /// <param name="reduceValue"></param>
        public void ReduceCdTick(Fix64 reduceValue)
        {
            if (reduceValue < Fix64.Zero)
            {
                _cdTick = Fix64.Zero;
            }
            else
            {
                _cdTick -= reduceValue;
            }
        }

        /// <summary>
        /// 单次减少cd值(负数为增加cd，不超过最大cd）
        /// </summary>
        /// <param name="reduceValue"></param>
        public void ReduceCdTick2(Fix64 reduceValue)
        {
            _cdTick -= reduceValue;
            _cdTick = Fix64.Clamp(_cdTick, Fix64.Zero, _cd);
            _isCd = _cdTick > Fix64.Zero;
        }

        /// <summary>
        /// 单次减少cd百分比
        /// </summary>
        public void ReduceCdTickByPersent(Fix64 reducePersent)
        {
            _cdTick -= reducePersent / PropertyUtil.PERSCENT_RATE * _originalCd;
        }

        /// <summary>
        /// 永久减少cd百分比
        /// </summary>
        /// <param name="reducePersent"></param>
        public void ReduceCDPersent(Fix64 reducePersent)
        {
            var oldRealCdPersent = Fix64.Max(MinCdPersent, _cdPersent);
            _cdPersent -= reducePersent;
            var newRealCdPersent = Fix64.Max(MinCdPersent, _cdPersent);
            _cd = _originalCd * newRealCdPersent / PropertyUtil.PERSCENT_RATE;
            _cdTick *= (newRealCdPersent / oldRealCdPersent);
        }

        public void MarkPos()
        {
            _markPos = Caster.LogicPos;
            _markFaceDir = Caster.Forward;
        }

        public void ReturnToMarkPos()
        {
            Caster.LogicPos = _markPos;
            Caster.FaceTo(_markFaceDir);
        }


        #region 虎扑
        public LogicLiveObject GetFlutterTarget(bool isIgnoreHitted)
        {
            if (isIgnoreHitted)
            {
                return GetFlutterTargetWithIgnore();
            }
            else
            {
                return GetFlutterTargetWithoutIgnore();
            }
        }

        private LogicLiveObject GetFlutterTargetWithIgnore()
        {
            if (_flutterTargetList == null)
            {
                _flutterTargetList = new List<long>();
                if (CurTarget != null)
                {
                    _flutterTargetList.Add(CurTarget.Gid);
                    return CurTarget;
                }
            }
            List<LogicLiveObject> targets = Caster.BattleLogic.LogicObjectManager.SeekSkillTargets(Caster, _skillInfo, true, 0);
            if (targets == null || targets.Count == 0)
            {
                return null;
            }
            else
            {
                LogicLiveObject target = null;
                for (var i = 0; i < targets.Count; i++)
                {
                    target = targets[i];
                    if (!_flutterTargetList.Contains(target.Gid))
                    {
                        _flutterTargetList.Add(target.Gid);
                        return target;
                    }
                }
                _flutterTargetList.Clear();
                target = targets[0];
                _flutterTargetList.Add(target.Gid);
                return target;
            }
        }

        public LogicLiveObject GetFlutterTargetWithoutIgnore()
        {
            LogicLiveObject target = Caster.BattleLogic.LogicObjectManager.SeekSkillTarget(Caster, _skillInfo, true);
            return target;
        }

        private void ClearFlutterTarget()
        {
            if (_flutterTargetList != null)
            {
                _flutterTargetList.Clear();
                _flutterTargetList = null;
            }
        }
        #endregion

        public LogicLiveObject CurTarget { get; set; }
        public PetSkillConfig SkillConfig => _skillConfig;
        public PetSkillLevelConfig SkillLvlConfig => _skillLevelConfig;
        public int SkillId => _skillConfig.skillid;
        public int SkillLv => _skillLevelConfig.level;
        public SkillKindEnum SkillKind => _skillKind;
        public SkillInfo SkillInfo => _skillInfo;
        public LogicLiveObject Caster => _caster;
        public bool IsGeneralAttackSkill => _skillKind == SkillKindEnum.GeneralAttack;
        public bool IsUltimateSkill => _skillKind == SkillKindEnum.Ultimate;
        public bool IsExecuting => _executing;
        public bool IsCD => _isCd;
        public Fix64 CD => _cd;
        public Fix64 CDTick => _cdTick;
        public FixVector3? SkillPos => _skillPos;

        public Fix64 TimeScale
        {
            set { _timeScale = value; }
            get
            {
                if (IsGeneralAttackSkill)
                {
                    return Caster.AttackSpeed;
                }
                else
                {
                    return _timeScale;
                }
            }
        }

        public bool CanUse
        {
            get
            {
                if (!_canUse)
                    return false;
                if (_executing || _isCd || _skillInfo == null)
                    return false;
                if (!CheckCondition())
                    return false;
                if (IsGeneralAttackSkill)
                {
                    if (!_skillCtrl.LogicLiveObject.CanUseGeneralAttack)
                        return false;
                }
                else
                {
                    if (!_skillCtrl.LogicLiveObject.CanUseSkill)
                        return false;
                }
                if (IsUltimateSkill)
                {
                    int battleSubType = _skillCtrl.LogicLiveObject.BattleLogic.BattleSubType;
                    if (BattleDataConverter.IsVirtualFight(battleSubType))//虚拟战斗不能自动释放必杀技
                    {
                        return false;
                    }
                }
                return true;
            }
            set
            {
                _canUse = value;
            }
        }
    }
}
