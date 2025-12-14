using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.DmgMaxHp)]
public class SkillEffect_DmgMaxHp : SkillEffect_Damage
{
    protected override DamageData DoDamage(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, bool isDo, SkillEffectParam param)
    {
        DamageData data = this.GetDamageData(attacker, defender, target, count, param);
        if (isDo)
        {
            target.Damaged(data.damage, BattleDataConverter.CriticalDmgToFightHudType(data.criticalEnum), attacker, true);
        }
        else
        {
            target.Cured(data.damage, FIGHT_HUD_TYPE.Cure, attacker);
        }
        return data;
    }

    public override DamageData GetDamageData(LogicLiveObject attacker, LogicLiveObject defender, LogicLiveObject target, int count, SkillEffectParam param = null)
    {
        DamageData data = base.GetDamageData(attacker, defender, target, count, param);
        data.isDmgMaxHp = true;
        return data;
    }


}
