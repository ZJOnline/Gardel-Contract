using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

namespace FightLogic_Hotfix.Scripts.Compute
{
    public class ComputeProcessor
    {
        private Dictionary<ComputeContext, DictList<SkillEffect_StorageToAOE, List<SkillResult>>> _storageToAOEDic =
            new Dictionary<ComputeContext, DictList<SkillEffect_StorageToAOE, List<SkillResult>>>();

        public void Dispose()
        {
            _storageToAOEDic.Clear();
            _storageToAOEDic = null;
        }

        public void Process(ComputeContext context)
        {
            ProcessHit(context);
            ProcessSettle(context);
        }

        private void ProcessHit(ComputeContext context)
        {
            List<SkillHitInfo> hitList = context.hitList;
            context.skillResult = new List<SkillResult>();
            for (int i = 0, hitCount = hitList.Count; i < hitCount; i++)
            {
                SkillHitInfo hitInfo = hitList[i];
                SkillResult result = new SkillResult();
                result.target = hitInfo.target;
                context.skillResult.Add(result);
                PreProcessTarget(context, result.target);
                for (int j = 0, abilityCount = hitInfo.skillEffectInfoList.Count; j < abilityCount; j++)
                {
                    SkillEffectInfo skillEffectInfo = hitInfo.skillEffectInfoList[j];
                    var effectCaster = skillEffectInfo.skillEffect.TargetType == 0 ? hitInfo.target : context.attacker;
                    effectCaster.CastEvent(LogicObjectEvent.HittedEffect, context.attacker.Gid, skillEffectInfo.bodyEffectInfo.effectInfo, skillEffectInfo.bodyEffectInfo.pointIndex, true, FaceDir.None);
                    Fix64 attackerAtk = context.attacker.GetAttribute(AttributeEnum.Attack);
                    switch (skillEffectInfo.skillEffect.EffectType)
                    {
                        case SkillEffectType.Damage:
                        case SkillEffectType.SuckDmg:
                        case SkillEffectType.DmgMaxHp:
                            SkillEffect_Damage skillEffectDmg = skillEffectInfo.skillEffect as SkillEffect_Damage;
                            DamageData dmgData = skillEffectDmg.GetDamageData(context.attacker, hitInfo.target, hitInfo.target, 1, null);
                            if (skillEffectInfo.skillEffect.TargetType == 0)
                            {
                                result.finalDamage += dmgData.damage;
                                result.Suck += dmgData.suck;
                                result.criticalEnum = dmgData.criticalEnum;
                                result.isDmgMaxHp = dmgData.isDmgMaxHp;
                                //普攻造成受击动作
                                if (context.logicSkill != null && context.logicSkill.IsGeneralAttackSkill)
                                {
                                    result.target.BeHitted(result.target.IsPathing ? HitDisturbType.PathDisturb : HitDisturbType.NoDisturb);
                                }
                            }
                            else
                            {
                                context.attacker.Damaged(dmgData.damage, BattleDataConverter.CriticalDmgToFightHudType(dmgData.criticalEnum), context.attacker);
                            }
                            break;
                        case SkillEffectType.Cure:
                            SkillEffect_Cure skillEffectCure = skillEffectInfo.skillEffect as SkillEffect_Cure;
                            CureData cureData = skillEffectCure.GetCureData(context.attacker, hitInfo.target, 1);
                            if (skillEffectInfo.skillEffect.TargetType == 0)
                            {
                                result.finalCure += cureData.cure;
                            }
                            else
                            {
                                context.attacker.Cured(cureData.cure, FIGHT_HUD_TYPE.Cure, context.attacker);
                            }
                            break;
                        case SkillEffectType.StorageToAOE:
                            SkillEffect_StorageToAOE skillEffectStorageToAOE = skillEffectInfo.skillEffect as SkillEffect_StorageToAOE;
                            AddStorageToAOE(skillEffectStorageToAOE, result, context);
                            break;
                        default:
                            skillEffectInfo.skillEffect.Do(context.attacker, hitInfo.target, skillEffectInfo.skillEffect.IsRecordHitCount ? context.GetHitCount(skillEffectInfo.skillEffect) : 1);
                            break;
                    }
                }
                PostProcessTarget(context, result.target);
            }
            //用储存值进行aoe
            ProcessStorageToAOE(context);
        }

        private void PreProcessTarget(ComputeContext context, LogicLiveObject defender)
        {
            PreProcessIgnorDefense(context.attacker, defender);
        }

        private void PostProcessTarget(ComputeContext context, LogicLiveObject defender)
        {
            PostProcessIgnorDefense(context.attacker, defender);
        }

        private void PreProcessIgnorDefense(LogicLiveObject attacker, LogicLiveObject defender)
        {
            Fix64 ignorDefense = attacker.GetAttribute(AttributeEnum.IgnorDefense);
            if (ignorDefense > Fix64.Zero)
            {
                defender.ChangeAttribute(AttributeEnum.Defensive, -ignorDefense, AttrParamEnum.ClampPersent);
            }
        }

        private void PostProcessIgnorDefense(LogicLiveObject attacker, LogicLiveObject defender)
        {
            Fix64 ignorDefense = attacker.GetAttribute(AttributeEnum.IgnorDefense);
            if (ignorDefense > Fix64.Zero)
            {
                defender.ChangeAttribute(AttributeEnum.Defensive, ignorDefense, AttrParamEnum.ClampPersent);
            }
        }

        private void AddStorageToAOE(SkillEffect_StorageToAOE skillEffectStorageToAOE, SkillResult result, ComputeContext context)
        {
            if (!_storageToAOEDic.TryGetValue(context, out DictList<SkillEffect_StorageToAOE, List<SkillResult>> dict))
            {
                dict = new DictList<SkillEffect_StorageToAOE, List<SkillResult>>();
                _storageToAOEDic.Add(context, dict);
            }
            if (!dict.TryGetValue(skillEffectStorageToAOE, out List<SkillResult> list))
            {
                list = new List<SkillResult>();
                dict.Add(skillEffectStorageToAOE, list);
            }
            list.Add(result);
        }

        //用储存值进行aoe
        private void ProcessStorageToAOE(ComputeContext context)
        {
            if (_storageToAOEDic.TryGetValue(context, out DictList<SkillEffect_StorageToAOE, List<SkillResult>> dict))
            {
                List<LogicLiveObject> targetList = new List<LogicLiveObject>();
                SkillEffect_StorageToAOE storageToAOE;
                List<SkillResult> list;
                for (int i = 0, count = dict.Count; i < count; i++)
                {
                    targetList.Clear();
                    storageToAOE = dict.GetKeyByIndex(i);
                    list = dict.GetValueByIndex(i);
                    for (var j = 0; j < list.Count; j++)
                    {
                        targetList.Add(list[j].target);
                    }
                    storageToAOE.DoStorageToAOE(context.attacker, targetList);
                }
                _storageToAOEDic.Remove(context);
            }
        }

        private void ProcessSettle(ComputeContext context)
        {
            SkillResult result;
            for (int i = 0, count = context.skillResult.Count; i < count; i++)
            {
                result = context.skillResult[i];
                //伤害
                if (result.finalDamage > Fix64.Zero)
                {
                    if (result.target.LogicObjectType == LogicObjectType.Basement)
                    {
                        result.target.Damaged(result.finalDamage, FIGHT_HUD_TYPE.NormalDmg, context.attacker);
                    }
                    else
                    {
                        //范围伤害增伤
                        if ((context.logicSkill.SkillConfig.flag & (int)SkillFlag.Range) > 0)
                        {
                            result.finalDamage *= (Fix64.Hundred + context.attacker.GetAttribute(AttributeEnum.RangeSkillAtkAddDmg)) / Fix64.Hundred;
                            result.finalDamage *= (Fix64.Hundred + result.target.GetAttribute(AttributeEnum.RangeSkillDefAddDmg)) / Fix64.Hundred;
                        }
                        result.finalDamage = result.target.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, context.attacker, result.finalDamage);
                        result.finalDamage = context.attacker.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.SkillDamagePre, result.target, result.finalDamage);
                        FIGHT_HUD_TYPE fightHudType = BattleDataConverter.CriticalDmgToFightHudType(result.criticalEnum);
                        result.target.Damaged(result.finalDamage, fightHudType, context.attacker, result.isDmgMaxHp);
                    }
                }
                //回血
                if (result.finalCure > Fix64.Zero)
                {
                    result.finalCure = result.target.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillCuredPre, context.attacker, result.finalCure);
                    result.finalCure = context.attacker.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.SkillCurePre, result.target, result.finalCure);
                    result.target.Cured(result.finalCure, FIGHT_HUD_TYPE.Cure, context.attacker);
                    result.target.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillCuredPost, context.attacker, result.finalCure);
                    context.attacker.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.SkillCurePost, result.target, result.finalCure);
                }
                //吸血
                if (result.Suck > Fix64.Zero)
                {
                    context.attacker.Suck(result.Suck);
                }

                if (result.target.IsDead && result.target.Camp != context.attacker.Camp)
                {
                    context.attacker.EventCtrl.Dispatch<LogicLiveObject>(LogicEventCtrl.LogicEventId.SkillKillEnemy, result.target);
                }
            }
            context.attacker.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.SkillHitSettlePost, context);
        }
    }
}
