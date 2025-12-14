using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

[SkillEffect(SkillEffectType.ReduceSkillCdTick)]
public class SkillEffect_ReduceSkillCdTick : SkillEffectBase
{
    private Dictionary<int, Fix64> _reduceCdDic = new Dictionary<int, Fix64>();
    protected override void OnInit()
    {
        for (var i = 2; i < _args.Count; i += 2)
        {
            _reduceCdDic.Add((int)_args[i], (Fix64)_args[i + 1]);
        }
    }
    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        foreach (var kv in _reduceCdDic)
        {
            target.ReduceSkillCdTick(kv.Key, kv.Value);
        }
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }

    protected override void OnDispose()
    {
        _reduceCdDic.Clear();
    }
}
