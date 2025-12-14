using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.DmgAverage)]
public class SkillEffect_DmgAverage : SkillEffect_Damage
{
    private Fix64 _range;
    private Fix64 _minDmgRate;

    protected override void OnInit()
    {
        _range = (Fix64)_args[2];
        _minDmgRate = (Fix64)_args[3];
        _mustCritical = _args[4] == 1;
        _formulaType = (int)_args[5];
        _formulaParams = _args.GetRange(6, _args.Count - 6);
    }
    protected override DamageData DoDamage(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, bool isDo, SkillEffectParam param)
    {
        DamageData data = base.GetDamageData(attacker, defender, target, count, param);
        var list = target.BattleLogic.LogicObjectManager.GetLiveListInCircle(target.LogicPos, _range, target.Gid, target.Camp, TARGET_CAMP_TYPE.FriendAndSelf, true);
        int liveObjectCount = list.Count;
        if (liveObjectCount == 0)
            return data;
        Fix64 dmgRate = Fix64.Max(_minDmgRate, Fix64.One / liveObjectCount);
        Fix64 averageDmg = data.damage * dmgRate;
        for (var i = 0; i < list.Count; i++)
        {
            var liveObject = list[i];
            if (isDo)
            {
                liveObject.Damaged(averageDmg, BattleDataConverter.CriticalDmgToFightHudType(data.criticalEnum), attacker);
            }
            else
            {
                liveObject.Cured(averageDmg, FIGHT_HUD_TYPE.Cure, attacker);
            }
        }
        return data;
    }
}
