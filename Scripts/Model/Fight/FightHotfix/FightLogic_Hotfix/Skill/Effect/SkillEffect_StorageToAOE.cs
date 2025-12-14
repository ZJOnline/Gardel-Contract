using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public enum StorageAOEType
{
    Damage = 1,
    Cure = 2,
}

[SkillEffect(SkillEffectType.StorageToAOE)]
public class SkillEffect_StorageToAOE : SkillEffectBase
{
    private int _buffConfigId;
    private StorageValueType _storageType;
    private StorageAOEType _affectType;
    private int _calType;
    private int _baseValueFormulaType;
    private List<float> _baseValueFormulaParams;

    protected override void OnInit()
    {
        _buffConfigId = (int)_args[2];
        _storageType = (StorageValueType)_args[3];
        _affectType = (StorageAOEType)_args[4];
        _calType = (int)_args[5];
        _baseValueFormulaType = (int)_args[6];
        _baseValueFormulaParams = _args.GetRange(7, _args.Count - 7);
    }

    protected override void OnDispose()
    {

    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        //do nothing
    }



    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }



    public void DoStorageToAOE(LogicLiveObject attacker, List<LogicLiveObject> targetList)
    {
        var buffBase = attacker.GetBuff(_buffConfigId);
        if (buffBase == null)
            return;
        var storageContext = buffBase.StorageContext;
        var storageValue = storageContext.UseTogetherValue(_storageType);
        int count = targetList.Count;
        Fix64 value = storageValue;
        if (_calType == 1)
        {
            value /= count;
        }

        Fix64 baseValue = Fix64.Zero;
        for (var i = 0; i < count; i++)
        {
            if (_affectType == StorageAOEType.Damage)
            {
                baseValue = FightFormula.CaculateBaseDmg(attacker, targetList[i], _baseValueFormulaType, _baseValueFormulaParams);
                targetList[i].Damaged(value + baseValue, FIGHT_HUD_TYPE.NormalDmg, attacker);
            }
            else
            {
                baseValue = FightFormula.CaculateBaseCure(attacker, targetList[i], _baseValueFormulaType, _baseValueFormulaParams);
                targetList[i].Cured(value + baseValue, FIGHT_HUD_TYPE.Cure, attacker);
            }
        }
    }
}
