using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

[SkillEffect(SkillEffectType.ReduceSkillCdTickPersentByKind)]
public class SkillEffect_ReduceSkillCdTickPersentByKind : SkillEffectBase
{
    private Fix64 _reducePersent;
    private List<int> _skillKindList;
    private bool _isMatchAll;
    protected override void OnInit()
    {
        _reducePersent = (Fix64)_args[2];
        _skillKindList = _args.GetRange(3, _args.Count - 3).Select((value) => { return (int)value; }).ToList();
        _isMatchAll = _skillKindList.Contains(-1);
    }

    protected override void OnDispose()
    {
        _skillKindList.Clear();
        _skillKindList = null;
    }


    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        var skillDic = target.GetSkillDic();
        LogicSkill skill;
        for (int i = 0, skillDicCount = skillDic.Count; i < skillDicCount; i++)
        {
            skill = skillDic.GetValueByIndex(i);
            if (IsMatchKind(skill.SkillConfig.kind))
            {
                skill.ReduceCdTickByPersent(_reducePersent);
            }
        }
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }

    private bool IsMatchKind(int kind)
    {
        if (_isMatchAll)
            return true;
        return _skillKindList.Contains(kind);
    }
}
