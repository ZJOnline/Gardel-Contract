using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.ReduceSkillCdPersent)]
public class SkillEffect_ReduceSkillCdPersent : SkillEffectBase
{
    private int _skillType;
    private Fix64 _reducePercent;
    protected override void OnInit()
    {
        _skillType = (int)_args[2];
        _reducePercent = (Fix64)_args[3];
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        ReduceSkillCd(target, count, true);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        ReduceSkillCd(target, count, false);
    }

    private void ReduceSkillCd(LogicLiveObject target, int count, bool isReduce)
    {
        int sign = isReduce ? 1 : -1;
        var totalPersent = _reducePercent * count * sign;
        var skillDic = target.GetSkillDic();
        for (int i = 0, skillDicCount = skillDic.Count; i < skillDicCount; i++)
        {
            LogicSkill logicSkill = skillDic.GetValueByIndex(i);
            if (IsMatch(logicSkill))
            {
                logicSkill.ReduceCDPersent(totalPersent);
            }
        }
    }

    private bool IsMatch(LogicSkill logicSkill)
    {
        switch (_skillType)
        {
            case 1://终结技
                return logicSkill.IsUltimateSkill;
            case 2://非终结技
                return !logicSkill.IsUltimateSkill;
            default:
                return true;
        }
    }
}
