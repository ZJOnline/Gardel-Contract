using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public struct CureData
{
    /// <summary>
    /// 治疗值
    /// </summary>
    public Fix64 cure;
    /// <summary>
    /// 是否暴击
    /// </summary>
    public CriticalEnum criticalEnum;
}


[SkillEffect(SkillEffectType.Cure)]
public class SkillEffect_Cure : SkillEffectBase
{
    private bool _mustCritical;
    private int _formulaType;
    private List<float> _formulaParams;
    protected override void OnInit()
    {
        _mustCritical = _args[2] == 1;
        _formulaType = (int)_args[3];
        _formulaParams = _args.GetRange(4, _args.Count - 4);
    }

    protected override void OnDispose()
    {
        _formulaParams.Clear();
        _formulaParams = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        DoCure(target, attacker, defender, count, true);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        DoCure(target, attacker, defender, count, false);
    }

    private void DoCure(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, bool isDo)
    {
        bool isCritical;
        CureData cureData = GetCureData(attacker, target, count);
        Fix64 cureValue = cureData.cure;
        if (isDo)
        {
            target.Cured(cureValue, FIGHT_HUD_TYPE.Cure, attacker);
        }
        else
        {
            if (cureData.criticalEnum != CriticalEnum.NoCritical)
            {
                target.Damaged(cureValue, FIGHT_HUD_TYPE.Critical, attacker);
            }
            else
            {
                target.Damaged(cureValue, FIGHT_HUD_TYPE.NormalDmg, attacker);
            }
        }
    }

    public CureData GetCureData(LogicLiveObject attacker, LogicLiveObject target, int count)
    {
        CureData data = new CureData();
        Fix64 cure = FightFormula.CaculateBaseCure(attacker, target, _formulaType, _formulaParams);
        //暴击
        //data.criticalEnum = GetCriticalEnum(attacker);
        //if (data.criticalEnum != CriticalEnum.NoCritical)
        //{
        //    var criticalPowerRate = attacker.GetAttribute(AttributeEnum.CriticalPower);
        //    cure = FightFormula.CaculateCriticalAdd(cure, criticalPowerRate);
        //}

        cure = ProcessCureAdd(cure, attacker, target);
        data.cure = cure * count;
        return data;
    }

    private CriticalEnum GetCriticalEnum(LogicLiveObject attacker)
    {
        if (_mustCritical)
            return CriticalEnum.NoCritical;
        Fix64 criticalRate = attacker.GetAttribute(AttributeEnum.Critical);
        bool isCritical = FightFormula.IsCritical(criticalRate, attacker.BattleLogic.Random);
        return isCritical ? CriticalEnum.Critical : CriticalEnum.NoCritical;
    }

    //治疗增加
    private Fix64 ProcessCureAdd(Fix64 cure, LogicLiveObject attacker, LogicLiveObject target)
    {
        Fix64 cureRate = attacker.GetAttribute(AttributeEnum.Cure);
        Fix64 curedRate = target.GetAttribute(AttributeEnum.Cured);
        return FightFormula.CaculateCureAdd(cure, cureRate, curedRate);
    }
}
