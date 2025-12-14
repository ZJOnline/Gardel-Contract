using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;
using static LogicEventCtrl;

namespace FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl.Skill
{
    public struct SkillReplaceData
    {
        public int oldSkillId;
        public int newSkillId;
        public Fix64 replaceRate;
    }

    public class LogicSkillCtrl : LiveObjectCtrlBase
    {
        private List<PetSkillData> _skillList = new List<PetSkillData>();
        private DictList<int, LogicSkill> _skillDic = new DictList<int, LogicSkill>();
        private List<int> _activeSkillList = new List<int>();//主动技能列表（按优先级排序）

        private Dictionary<int, SkillReplaceData> _replaceDic = new Dictionary<int, SkillReplaceData>();
        private Dictionary<int, SkillTrigger> _triggerDic = new Dictionary<int, SkillTrigger>();

        public FixVector3 CastPos { private set; get; } //释放技能时释放者坐标
        private LogicSkill _executeSkill;
        public LogicSkill GeneralAttackSkill { private set; get; }//普攻
        public LogicSkill BornSkill { private set; get; }//出场技
        public LogicSkill UltimateSkill { private set; get; }//必杀技

        private Fix64 _dmgedReduceSkillCdTime;//受击加怒气时间点
        private Fix64 _dmgedReduceSkillCdLeft;//一定时间内受击还能加的怒气值

        #region 连击
        private bool _isMultiHit;
        private int _multiHitCount;//连击次数
        private Fix64 _multiHitSpeed;//连击增加的攻速百分比
        #endregion

        #region 反击
        private bool _isCounterHit;
        private LogicLiveObject _counterHitTarget;//反击目标
        private int _counterHitSkillId;//反击技能id
        private Fix64 _counterHitSpeed;//反击速度(技能速度比例)
        #endregion

        #region 对决
        private LogicLiveObject _duelTarget;//对决目标
        #endregion

        public LogicSkillCtrl(LogicLiveObject logicObject) : base(logicObject)
        {

        }

        internal override void OnReset()
        {
            _dmgedReduceSkillCdTime = -Fix64.Hundred;
            AddListeners();
        }

        protected override void OnDispose()
        {
            RemoveListeners();
            _skillList.Clear();
            for (int i = 0, count = _skillDic.Count; i < count; i++)
            {
                _skillDic.GetValueByIndex(i).OnDispose(true);
            }
            _skillDic.Clear();
            _activeSkillList.Clear();
            _replaceDic.Clear();
            DisposeSkillTrigger();
            ClearMultiHit();
            ClearCounterHit();
            _duelTarget = null;
            _executeSkill = null;
            GeneralAttackSkill = null;
            BornSkill = null;
            UltimateSkill = null;
        }

        private void AddListeners()
        {
            LogicLiveObject.EventCtrl.Regist<LogicLiveObject>(LogicEventCtrl.LogicEventId.KillEnemy, OnEvent_KillEnemy);
            LogicLiveObject.EventCtrl.Regist<ComputeContext>(LogicEventCtrl.LogicEventId.SkillHitSettlePost, OnEvent_SkillHitSettlePost);
            LogicLiveObject.EventCtrl.RegistReturnEvent(ReturnEventId.BeSkillDamagedPre, OnEvent_BeSkillDamagedPre);
        }

        private void RemoveListeners()
        {
            LogicLiveObject.EventCtrl.UnRegist<LogicLiveObject>(LogicEventCtrl.LogicEventId.KillEnemy, OnEvent_KillEnemy);
            LogicLiveObject.EventCtrl.UnRegist<ComputeContext>(LogicEventCtrl.LogicEventId.SkillHitSettlePost, OnEvent_SkillHitSettlePost);
            LogicLiveObject.EventCtrl.UnRegistReturnEvent(ReturnEventId.BeSkillDamagedPre, OnEvent_BeSkillDamagedPre);
        }

        protected override void OnUpdate(Fix64 deltaTime)
        {
            for (int i = 0, count = _skillDic.Count; i < count; i++)
            {
                _skillDic.GetValueByIndex(i).OnUpdate(deltaTime);
            }
            TryMultiHit();
            TryCounterHit();
        }

        internal void InitSkillCtrl(List<PetSkillData> skillList)
        {
            for (var i = 0; i < skillList.Count; i++)
            {
                OnAddSkill(skillList[i]);
            }
            OrderActiveSkillList();
            DoInitSkillEffect();
        }

        internal void AddSkill(int skillId, int skillLevel)
        {
            if (_skillDic.ContainsKey(skillId))
                return;
            PetSkillData skillData = new PetSkillData()
            {
                skillId = skillId,
                skillLevel = skillLevel,
            };
            OnAddSkill(skillData);
            OrderActiveSkillList();

            LogicSkill logicSkill = GetSkill(skillData.skillId);
            logicSkill.DoInitSkillEffect();
        }

        internal void RemoveSkill(int skillId)
        {
            if (_skillDic.TryGetValue(skillId, out LogicSkill logicSkill))
            {
                if (_executeSkill != null && _executeSkill.SkillId == logicSkill.SkillId)
                {
                    _executeSkill.Stop();
                    _executeSkill = null;
                }
                logicSkill.OnDispose(true);
                foreach (var skillData in _skillList)
                {
                    if (skillData.skillId == skillId)
                    {
                        _skillList.Remove(skillData);
                        break;
                    }
                }
                _activeSkillList.Remove(skillId);
                _skillDic.Remove(skillId);
            }
        }

        private void OnAddSkill(PetSkillData skillData)
        {
            if (_skillDic.ContainsKey(skillData.skillId))
                return;
            _skillList.Add(skillData);
            PetSkillConfig skillConfig = PetConfigUtil.GetSkillConfig(skillData.skillId);
            PetSkillLevelConfig skillLvlConfig = PetConfigUtil.GetSkillLevelConfig(skillData.skillId, skillData.skillLevel);
            AddLogicSkill(skillConfig, skillLvlConfig, skillData);
            switch ((SkillType)skillConfig.type)
            {
                case SkillType.Active:
                    _activeSkillList.Add(skillData.skillId);
                    break;
            }
        }

        private void AddLogicSkill(PetSkillConfig petSkillConfig, PetSkillLevelConfig petSkillLevelConfig, PetSkillData skillData)
        {
            int skillId = petSkillConfig.skillid;
            LogicSkill logicSkill = new LogicSkill(LogicLiveObject, this, petSkillConfig, petSkillLevelConfig);
            _skillDic.Add(skillId, logicSkill);
            if (petSkillConfig.hasskillinfo == 1)
            {
                SkillInfo skillInfo = PetConfigUtil.GetPetSkillInfo(skillId);
                if (skillInfo != null)
                {
                    logicSkill.InitSkillInfo(skillInfo);
                }
            }
            switch (logicSkill.SkillKind)
            {
                case SkillKindEnum.None:
                    break;
                case SkillKindEnum.GeneralAttack:
                    GeneralAttackSkill = logicSkill;
                    break;
                case SkillKindEnum.Born:
                    BornSkill = logicSkill;
                    break;
                case SkillKindEnum.Ultimate:
                    UltimateSkill = logicSkill;
                    break;
            }
        }

        //主动技能排序
        private void OrderActiveSkillList()
        {
            _activeSkillList = _activeSkillList.OrderBy(petSkillId => PetConfigUtil.GetSkillConfig(petSkillId).priority).ToList();
        }

        private void DoInitSkillEffect()
        {
            for (int i = 0, count = _skillDic.Count; i < count; i++)
            {
                var logicSkill = _skillDic.GetValueByIndex(i);
                logicSkill.DoInitSkillEffect();
            }
        }


        #region 替换技能
        public void AddReplaceSkill(int oldSkillId, int newSkillId, Fix64 replaceRate)
        {
            var newSkill = GetSkill(newSkillId);
            if (newSkill != null)
            {
                _replaceDic[oldSkillId] = new SkillReplaceData
                {
                    oldSkillId = oldSkillId,
                    newSkillId = newSkillId,
                    replaceRate = replaceRate,
                };
            }
        }

        public void RemoveReplaceSkill(int skillId)
        {
            if (_replaceDic.ContainsKey(skillId))
            {
                _replaceDic.Remove(skillId);
            }
        }
        #endregion


        #region 触发效果
        public void AddSkillTrigger(int triggerConfigId, LogicLiveObject attacker)
        {
            if (!_triggerDic.ContainsKey(triggerConfigId))
            {
                SkillTrigger trigger = new SkillTrigger(triggerConfigId, LogicLiveObject, attacker);
                _triggerDic.Add(triggerConfigId, trigger);
            }
        }

        public void RemoveSkillTrigger(int triggerConfigId)
        {
            if (_triggerDic.TryGetValue(triggerConfigId, out SkillTrigger trigger))
            {
                trigger.Dispose();
                _triggerDic.Remove(triggerConfigId);
            }
        }

        public void DisposeSkillTrigger()
        {
            foreach (var trigger in _triggerDic.Values)
            {
                trigger.Dispose();
            }
            _triggerDic.Clear();
        }
        #endregion


        #region 连击
        public void AddMultiHit(int count, Fix64 addAttackSpeed)
        {
            _multiHitCount = count;
            if (_multiHitSpeed == Fix64.Zero)
            {
                _multiHitSpeed = addAttackSpeed;
            }
        }

        private void ClearMultiHit()
        {
            if (_isMultiHit)
            {
                LogicLiveObject.ChangeAttribute(AttributeEnum.AttackSpeed, -_multiHitSpeed, AttrParamEnum.ClampPersent);
                _multiHitSpeed = Fix64.Zero;
                _isMultiHit = false;
            }
        }

        private void TryMultiHit()
        {
            if (_multiHitSpeed > Fix64.Zero)
            {
                if (_executeSkill == null || !_executeSkill.IsExecuting)
                {
                    if (_multiHitCount > 0)
                    {
                        DoMultiHit();
                    }
                    else if (_multiHitCount == 0)
                    {
                        ClearMultiHit();
                    }
                }
            }
        }

        private void DoMultiHit()
        {
            if (!_isMultiHit)
            {
                LogicLiveObject.ChangeAttribute(AttributeEnum.AttackSpeed, _multiHitSpeed, AttrParamEnum.ClampPersent);
            }
            _isMultiHit = true;
            _multiHitCount--;
            UseSkill(GeneralAttackSkill);
        }
        #endregion


        #region 反击
        public void SetCounterHit(LogicLiveObject target, int skillId, Fix64 skillTimeScale)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill != null)
            {
                _isCounterHit = true;
                _counterHitTarget = target;
                _counterHitSkillId = skillId;
                logicSkill.TimeScale = skillTimeScale;
            }
        }

        private void ClearCounterHit()
        {
            if (_isCounterHit)
            {
                LogicSkill logicSkill = GetSkill(_counterHitSkillId);
                if (logicSkill != null)
                {
                    logicSkill.TimeScale = Fix64.One;
                }
                _counterHitTarget = null;
                _isCounterHit = false;
            }
        }

        private void TryCounterHit()
        {
            if (_isCounterHit)
            {
                if (_executeSkill == null || !_executeSkill.IsExecuting)
                {
                    if (_counterHitTarget != null)
                    {
                        DoCounterHit();
                    }
                    else
                    {
                        ClearCounterHit();
                    }
                }
            }
        }

        private void DoCounterHit()
        {
            LogicSkill logicSkill = GetSkill(_counterHitSkillId);
            bool isInRange = LogicObjectUtil.IsTargetInRange(LogicLiveObject, _counterHitTarget, (Fix64)logicSkill.SkillInfo.skillRange);
            if (isInRange)
            {
                SkillReleaseData data = new SkillReleaseData();
                data.logicSkill = GetSkill(_counterHitSkillId);
                data.target = _counterHitTarget;
                UseSkill(data);
            }
            _counterHitTarget = null;
        }


        #endregion


        /// <summary>
        /// 选择优先级最高的可释放技能
        /// </summary>
        /// <returns></returns>
        internal SkillReleaseData ChooseAvaiableSkill()
        {
            for (var i = 0; i < _activeSkillList.Count; i++)
            {
                int skillId = _activeSkillList[i];
                LogicSkill logicSkill = GetSkill(skillId);
                if (logicSkill != null && logicSkill.CanUse)
                {
                    LogicLiveObject target = LogicLiveObject.BattleLogic.LogicObjectManager.SeekSkillTarget(LogicLiveObject, logicSkill.SkillInfo, false);
                    if (target != null)
                    {
                        SkillReleaseData data = new SkillReleaseData();
                        data.logicSkill = logicSkill;
                        data.target = target;
                        return data;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 选择优先级最高的可释放技能，并且该技能范围内有目标
        /// </summary>
        /// <returns></returns>
        internal SkillReleaseData ChooseAvaiableSkillWithTarget()
        {
            for (var i = 0; i < _activeSkillList.Count; i++)
            {
                int skillId = _activeSkillList[i];
                LogicSkill logicSkill = GetSkill(skillId);
                if (logicSkill != null && logicSkill.CanUse)
                {
                    LogicLiveObject target = LogicLiveObject.BattleLogic.LogicObjectManager.SeekSkillTarget(LogicLiveObject, logicSkill.SkillInfo, true);
                    if (target != null)
                    {
                        SkillReleaseData data = new SkillReleaseData();
                        data.logicSkill = logicSkill;
                        data.target = target;
                        return data;
                    }
                }
            }
            return null;
        }

        //中断当前技能
        internal void AbortCurSkill()
        {
            if (_executeSkill != null)
            {
                _executeSkill.Stop();
            }
        }

        //中断普攻
        internal void AbortGeneralAttack()
        {
            if (_executeSkill != null && _executeSkill.IsGeneralAttackSkill)
            {
                _executeSkill.Stop();
            }
        }

        //中断非普攻技能
        internal void AbortSkill()
        {
            if (_executeSkill != null && !_executeSkill.IsGeneralAttackSkill)
            {
                _executeSkill.Stop();
            }
        }

        internal void AbortSkill(int skillId)
        {
            if (_executeSkill != null && _executeSkill.SkillId == skillId)
            {
                _executeSkill.Stop();
            }
        }

        internal void ChangeNormalSkillRange(Fix64 changeValue)
        {
            GeneralAttackSkill.ChangeSkillRange(changeValue);
        }

        internal void ReduceSkillCdTick(int skillId, Fix64 reduceValue)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill != null)
            {
                logicSkill.ReduceCdTick(reduceValue);
            }
        }

        public void ReduceUltimateSkillCdTick(Fix64 reduceValue)
        {
            reduceValue *= ((Fix64.Hundred + LogicLiveObject.GetAttribute(AttributeEnum.UltimateSkillCdRate)) / Fix64.Hundred);
            UltimateSkill?.ReduceCdTick(reduceValue);
        }

        internal void PauseSkillsCd()
        {
            for (int i = 0, count = _skillDic.Count; i < count; i++)
            {
                LogicSkill skill = _skillDic.GetValueByIndex(i);
                skill.PauseCD();
            }
        }

        internal void ResumeSkillsCd()
        {
            for (int i = 0, count = _skillDic.Count; i < count; i++)
            {
                LogicSkill skill = _skillDic.GetValueByIndex(i);
                skill.ResumeCD();
            }
        }

        internal void UseSkill(SkillReleaseData data)
        {
            UseSkillAction(data.logicSkill, data.target);
        }

        internal void UseSkill(int skillId, LogicLiveObject target, bool isTargetNecessary)
        {
            var skill = GetSkill(skillId);
            UseSkillAction(skill, target, false, isTargetNecessary);
        }

        internal void UseSkill(int skillId)
        {
            var skill = GetSkill(skillId);
            UseSkillAction(skill);
        }

        internal void UseSkill(SkillInfo skillInfo, bool ignorReplace)
        {
            var skill = GetSkill(skillInfo.skillId, skillInfo);
            UseSkillAction(skill, null, ignorReplace);
        }

        private void UseSkill(LogicSkill skill)
        {
            UseSkillAction(skill);
        }

        public void UseUltimateSkill()
        {
            UseSkillAction(UltimateSkill, null, false, true);
        }

        private void UseSkillAction(LogicSkill skill, LogicLiveObject target = null, bool ignorReplace = false, bool isTargetNecessary = false)
        {
            if (skill == null)
                return;
            LogicSkill realSkill = ReplaceSkill(skill, ignorReplace, out bool isSuccReplace);
            if (realSkill == null || realSkill.SkillInfo == null)
                return;

            CastPos = LogicLiveObject.LogicPos;
            var curTarget = target ?? LogicLiveObject.BattleLogic.LogicObjectManager.SeekSkillTarget(LogicLiveObject, realSkill.SkillInfo, true);
            if (isTargetNecessary && curTarget == null)
                return;

            realSkill.CurTarget = curTarget;

            if ((SkillType)realSkill.SkillConfig.type == SkillType.Active)
            {
                if (curTarget != null)
                {
                    LogicLiveObject.FaceTo(curTarget);
                    curTarget.CastEvent(LogicObjectEvent.SetDepthLayer, 0);
                }
                if (_executeSkill != null)
                {
                    _executeSkill.Stop();
                }
                _executeSkill = realSkill;
            }

            OnUseRealSkillAction(isSuccReplace, skill, realSkill);
            ProcessUseSkillByKind(skill);
            DispatchCastSkillEvent(skill);
        }

        private void DispatchCastSkillEvent(LogicSkill skill)
        {
            LogicLiveObject.EventCtrl.Dispatch(LogicEventId.UseSkillPost);
            if (LogicLiveObject is LogicPet logicPet)
            {
                if (LogicLiveObject.BattleLogic.BattleType != C_BattleTypeEnum.PVP)
                {
                    LogicLiveObject.BattleLogic.EventComponent.Dispatch(ETModel.EventId.PetCastSkill, skill.SkillId, LogicLiveObject.Camp == LogicLiveObject.BattleLogic.SelfCamp);
                }
                LogicLiveObject.BattleLogic.EventComponent.Dispatch(ETModel.EventId.PetCastSkill_NewBee, logicPet.PetIndex, skill.SkillKind);
            }
        }

        private void OnUseRealSkillAction(bool isSuccReplace, LogicSkill skill, LogicSkill realSkill)
        {
            if (isSuccReplace)
            {
                skill.StartCD();
                realSkill.UseSkill(false);
            }
            else
            {
                realSkill.UseSkill();
            }
        }

        private void ProcessUseSkillByKind(LogicSkill skill)
        {
            SkillKindEnum kind = skill.SkillKind;
            switch (kind)
            {
                case SkillKindEnum.Born:
                    skill.CanUse = false;
                    LogicLiveObject.CastEvent(LogicObjectEvent.FightHud, FIGHT_HUD_TYPE.Born);
                    break;
                case SkillKindEnum.Ultimate:
                    LogicLiveObject.CastEvent(LogicObjectEvent.FightHud, FIGHT_HUD_TYPE.UltimateSkill);
                    if (LogicLiveObject.Camp == LogicLiveObject.BattleLogic.EnemyCamp)
                    {
                        LogicLiveObject.BattleLogic.EventComponent.Dispatch(ETModel.EventId.EnemyCastUltimateSkill);
                    }
                    break;
            }
        }

        private LogicSkill ReplaceSkill(LogicSkill skill, bool ignorReplace, out bool isSuccReplace)
        {
            LogicSkill realSkill;
            if (ignorReplace)
            {
                realSkill = skill;
                isSuccReplace = false;
            }
            else
            {
                realSkill = CheckRealSkill(skill, out isSuccReplace);
            }
            return realSkill;
        }

        /// <summary>
        /// 技能替换
        /// </summary>
        /// <param name="skill"></param>
        /// <returns></returns>
        private LogicSkill CheckRealSkill(LogicSkill skill, out bool isSuccReplace)
        {
            isSuccReplace = false;
            if (_replaceDic.ContainsKey(skill.SkillId))
            {
                SkillReplaceData data = _replaceDic[skill.SkillId];
                if (LogicLiveObject.BattleLogic.Random.IsInRate(data.replaceRate))
                {
                    int realSkillId = data.newSkillId;
                    LogicSkill realSkill = GetSkill(realSkillId);
                    if (realSkill != null)
                    {
                        isSuccReplace = true;
                        return realSkill;
                    }
                }
            }
            return skill;
        }

        public LogicSkill GetSkill(int skillId, SkillInfo skillInfo = null)
        {
            if (_skillDic.TryGetValue(skillId, out LogicSkill logicSkill))
            {
                if (skillInfo != null)
                {
                    logicSkill.InitSkillInfo(skillInfo);
                }
            }
            else
            {
                //Log.Error("没有或尚未解锁技能：" + skillId);
            }
            return logicSkill;
        }

        public List<PetSkillData> GetSkillList()
        {
            return _skillList;
        }

        public DictList<int, LogicSkill> GetSkillDic()
        {
            return _skillDic;
        }

        public List<int> GetActiveSkillList()
        {
            return _activeSkillList;
        }

        public List<SkillEffectBase> GetSkillEffectList(int skillId)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill != null)
            {
                return logicSkill.GetSkillEffectList();
            }
            return null;
        }

        public SkillEffectBase GetSkillEffect(int skillId, int index)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill != null)
            {
                return logicSkill.GetSkillEffect(skillId, index);
            }
            return null;
        }

        public SkillEffectBase GetSkillEffectWithRate(int skillId, int index)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill != null)
            {
                return logicSkill.GetSkillEffectWithRate(skillId, index);
            }
            return null;
        }


        public bool HasSkill(int skillId)
        {
            return _skillDic.ContainsKey(skillId);
        }


        public LogicLiveObject DuelTarget
        {
            get
            {
                if (_duelTarget != null)
                {
                    if (_duelTarget.IsDispose || _duelTarget.IsDead)
                    {
                        _duelTarget = null;
                    }
                }
                return _duelTarget;
            }
            set => _duelTarget = value;
        }

        public LogicLiveObject GetFlutterTarget(int skillId, bool isIgnoreHitted)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill == null)
                return null;
            else
            {
                return logicSkill.GetFlutterTarget(isIgnoreHitted);
            }
        }

        public LogicLiveObject GetSkillTarget(int skillId)
        {
            LogicSkill logicSkill = GetSkill(skillId);
            if (logicSkill != null)
            {
                return logicSkill.CurTarget;
            }
            return null;
        }

        #region Event
        //击杀加怒气
        private void OnEvent_KillEnemy(LogicLiveObject enemy)
        {
            ReduceUltimateSkillCdTick(LogicConfigManager.Instance.GameConfig.killreduceskillcd);
        }

        //命中加怒气
        private void OnEvent_SkillHitSettlePost(ComputeContext context)
        {
            var reduceCd = context.logicSkill.SkillLvlConfig.reduceultimateskillcd;
            if (reduceCd != Fix64.Zero)
            {
                var list = context.skillResult.Select((result) => result.target).Distinct().ToList();
                context.attacker.ReduceUltimateSkillCdTick(reduceCd * list.Count);
            }
        }

        //受技能伤害前加怒气
        private Fix64 OnEvent_BeSkillDamagedPre(LogicLiveObject attacker, Fix64 damage)
        {
            if (LogicLiveObject is LogicPet logicPet)
            {
                if (logicPet.BattleLogic.BattleTime - _dmgedReduceSkillCdTime > LogicConfigManager.Instance.GameConfig.reduceskillcdperhitedduration)
                {
                    _dmgedReduceSkillCdTime = logicPet.BattleLogic.BattleTime;
                    _dmgedReduceSkillCdLeft = logicPet.PetConfig.reduceskillcdperhitedlmt;
                }

                if (_dmgedReduceSkillCdLeft <= Fix64.Zero)
                    return damage;

                var reduceCd = logicPet.PetConfig.reduceskillcdperhited * (Fix64.Hundred + logicPet.GetAttribute(AttributeEnum.ReduceSkillCdPerHitedRate)) / Fix64.Hundred;
                var realReduceCd = Fix64.Min(_dmgedReduceSkillCdLeft, reduceCd);
                _dmgedReduceSkillCdLeft -= realReduceCd;
                ReduceUltimateSkillCdTick(realReduceCd);
            }
            return damage;
        }
        #endregion

        public LogicSkill CurSkill => _executeSkill;
        public bool IsSkillExecuting => _executeSkill != null && _executeSkill.IsExecuting;
    }
}
