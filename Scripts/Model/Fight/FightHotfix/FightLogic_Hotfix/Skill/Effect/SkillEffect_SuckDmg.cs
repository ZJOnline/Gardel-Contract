using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.SuckDmg)]
public class SkillEffect_SuckDmg : SkillEffect_Damage
{
    private Fix64 _suckRate;


    protected override void OnInit()
    {
        _suckRate = (Fix64)_args[2];
        _mustCritical = _args[3] == 1;
        _formulaType = (int)_args[4];
        _formulaParams = _args.GetRange(5, _args.Count - 5);
    }

    protected override DamageData DoDamage(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, bool isDo, SkillEffectParam param)
    {
        DamageData data = base.DoDamage(target, attacker, defender, count, isDo, param);
        if (isDo && defender.LogicObjectType != LogicObjectType.Basement)
        {
            Fix64 suck = CaculateSuck(data.damage);
            attacker.Suck(suck);
        }
        return data;
    }

    public override DamageData GetDamageData(LogicLiveObject attacker, LogicLiveObject defender, LogicLiveObject target, int count, SkillEffectParam param)
    {
        DamageData data = base.GetDamageData(attacker, defender, target, count, param);
        if (target.LogicObjectType != LogicObjectType.Basement)
        {
            data.suck = CaculateSuck(data.damage);
        }
        return data;
    }

    private Fix64 CaculateSuck(Fix64 damage)
    {
        return _suckRate * damage / PropertyUtil.PERSCENT_RATE;
    }
}
