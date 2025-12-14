using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class ComputeBattleComponent : BattleComponentBase
{
    private ComputeProcessor _computeProcessor;
    protected override void OnInit()
    {
        _computeProcessor = new ComputeProcessor();
    }
    protected override void OnDispose()
    {
        _computeProcessor.Dispose();
        _computeProcessor = null;
    }


    public ComputeContext OnBeginHit(LogicLiveObject attacker, int skillId, int skillLvl)
    {
        if (_battleLogic.IsDispose)
            return null;
        ComputeContext context = new ComputeContext();
        LogicSkill logicSkill = attacker.GetSkill(skillId);
        context.attacker = attacker;
        context.logicSkill = logicSkill;
        return context;
    }

    public void OnHit(List<LogicLiveObject> defenderList, SkillHitBaseNode hitNode, ComputeContext context)
    {
        if (defenderList == null || defenderList.Count == 0)
            return;
        for (int i = 0, count = defenderList.Count; i < count; i++)
        {
            OnHit(defenderList[i], hitNode, context);
        }
    }

    public void OnHit(LogicLiveObject defender, SkillHitBaseNode hitNode, ComputeContext context)
    {
        if (_battleLogic.IsDispose)
            return;
        if (context.attacker == null || context.attacker.IsDispose || context.attacker.HasSpecialState(FightSpecialStateEnum.Blind))
            return;
        if (defender == null || defender.IsDispose)
            return;
        if (context.attacker.Gid != defender.Gid && !defender.IsSelectable)
            return;
        if (hitNode.nodeType == FightLogic_Hotfix.Scripts.Skill.SkillEvent.SKILL_HIT_NODE_TYPE.ActionNull)
            return;
        defender.CastEvent(LogicObjectEvent.SetDepthLayer, 0);
        if (!CheckAccuracy(context.attacker, defender))
        {
            defender.EventCtrl.Dispatch(LogicEventCtrl.LogicEventId.MissPost);
            return;
        }
        SkillHitInfo hitInfo = new SkillHitInfo();
        hitInfo.target = defender;
        List<SkillEffectInfo> skillEffectInfoList = new List<SkillEffectInfo>();
        SkillHitNodeProcessorUtil.Process(context.attacker, defender, hitNode, context.logicSkill, skillEffectInfoList);
        hitInfo.skillEffectInfoList = skillEffectInfoList;
        if (context.hitList == null)
        {
            context.hitList = new List<SkillHitInfo>();
        }
        context.hitList.Add(hitInfo);
        for (var i = 0; i < hitInfo.skillEffectInfoList.Count; i++)
        {
            context.AddHitCount(hitInfo.skillEffectInfoList[i].skillEffect);
        }
    }

    public void OnEndHit(ComputeContext context)
    {
        if (context == null)
            return;
        if (context.attacker == null)
            return;
        if (context.hitList == null || context.hitList.Count == 0)
        {
            return;
        }
        _computeProcessor.Process(context);
        context.Dispose();
    }

    private bool CheckAccuracy(LogicLiveObject attacker, LogicLiveObject defender)
    {
        if (defender.LogicObjectType == LogicObjectType.Basement)
            return true;
        if (attacker.LogicObjectType == LogicObjectType.Player)
            return true;
        if (attacker.Camp == defender.Camp)
            return true;
        if (attacker.GetAttribute(AttributeEnum.MustAccuracy) > defender.GetAttribute(AttributeEnum.AntiMustAccuracy))
            return true;

#if UNITY_EDITOR
        _battleLogic.EventComponent.Dispatch(ETModel.EventId.StatisticAttackTimes, attacker);
#endif

        //判断普通闪避
        Fix64 accuracyValue = attacker.GetAttribute(AttributeEnum.Accuracy);
        Fix64 missValue = defender.GetAttribute(AttributeEnum.Miss);
        Fix64 hitRate = FightFormula.GetAccuracyRate(accuracyValue, missValue);
        hitRate = defender.EventCtrl.DispatchReturnEvent(LogicEventCtrl.ReturnEventId.CheckAccuracyPre_Defender, attacker, hitRate);
        bool isHit = FightFormula.IsAccuracy(hitRate, _battleLogic.Random);
        if (!isHit)
        {
            defender.CastEvent(LogicObjectEvent.FightHud, FIGHT_HUD_TYPE.Miss);
            return false;
        }

        //判断战斗天平闪避
        missValue = defender.GetAttribute(AttributeEnum.BalanceMiss);
        hitRate = PropertyUtil.PERSCENT_RATE - missValue;
        isHit = _battleLogic.Random.IsInRate(hitRate);
        if (!isHit)
        {
            defender.CastEvent(LogicObjectEvent.FightHud, FIGHT_HUD_TYPE.Miss);
            return false;
        }
#if UNITY_EDITOR
        _battleLogic.EventComponent.Dispatch(ETModel.EventId.StatisticHitTimes, attacker);
#endif
        return true;
    }
}
