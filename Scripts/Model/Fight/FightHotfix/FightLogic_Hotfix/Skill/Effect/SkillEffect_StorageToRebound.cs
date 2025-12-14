using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.StorageToRebound)]
public class SkillEffect_StorageToRebound : SkillEffectBase
{
    private int _buffConfigId;
    private StorageValueType _storageType;
    private Fix64 _transferRate;//回复自身血量转化率
    protected override void OnInit()
    {
        _buffConfigId = (int)_args[2];
        _storageType = (StorageValueType)_args[3];
        _transferRate = (Fix64)_args[4];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        var buffBase = target.GetBuff(_buffConfigId);
        if (buffBase == null)
            return;
        var storageContext = buffBase.StorageContext;
        var dictList = storageContext.GetIndividualValues(_storageType);
        if(dictList != null)
        {
            Fix64 totalDamage = Fix64.Zero;
            for (var i = 0; i < dictList.Count; i++)
            {
                var liveObject = dictList.GetKeyByIndex(i);
                var value = dictList.GetValueByIndex(i);
                liveObject.Damaged(value, FIGHT_HUD_TYPE.NormalDmg, target);
                totalDamage += value;
            }
            if (_transferRate > Fix64.Zero)
            {
                target.Cured(totalDamage * _transferRate, FIGHT_HUD_TYPE.Cure, target);
            }
        }
    }



    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}