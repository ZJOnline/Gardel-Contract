using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
/// <summary>
/// 给与XX累计值的（伤害、治疗）
/// </summary>
public class BuffTriggerFunc_UseStorageToOne : BuffTriggerFunc_Base
{
    private StorageValueType _storageType;
    private int _targetType;
    private int _affectType;//1伤害，2治疗
    private int _attackerType;//释放者身份

    protected override void OnInit()
    {
        _storageType = (StorageValueType)_args[1];
        _targetType = (int)_args[2];
        _affectType = (int)_args[3];
        if(_args.Count > 4)
        {
            _attackerType = (int)_args[4];
        }
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        LogicLiveObject attacker = _attackerType == 0 ? _buffBase.Owner : _buffTrigger.GetLiveObjectByType(_attackerType);
        Fix64 storageValue = _buffBase.StorageContext.UseTogetherValue(_storageType);
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return;
        if (storageValue > Fix64.Zero)
        {
            if(_affectType == 1)
            {
                target.Damaged(storageValue, FIGHT_HUD_TYPE.NormalDmg, attacker);
            }
            else
            {
                target.Cured(storageValue, FIGHT_HUD_TYPE.Cure, attacker);
            }
        }
    }
}
