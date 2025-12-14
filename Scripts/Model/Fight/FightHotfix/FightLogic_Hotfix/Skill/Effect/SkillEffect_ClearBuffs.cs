using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

[SkillEffect(SkillEffectType.ClearBuffs)]
public class SkillEffect_ClearBuffs : SkillEffectBase
{
    private List<int> _buffList;
    protected override void OnInit()
    {
        _buffList = new List<int>();
        for (var i = 2; i < _args.Count; i++)
        {
            _buffList.Add((int)_args[i]);
        }
    }

    protected override void OnDispose()
    {
        _buffList = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        for (var i = 0; i < _buffList.Count; i++)
        {
            target.RemoveBuffByConfigId(_buffList[i]);
        }
    }



    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
