using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

[SkillEffect(SkillEffectType.ChangeBuffLifeTime)]
public class SkillEffect_ChangeBuffLifeTime : SkillEffectBase
{
    private Fix64 _changeTime;
    private List<int> _buffIdList = new List<int>();
    protected override void OnInit()
    {
        _changeTime = (Fix64)_args[2];
        for (var i=3; i<_args.Count;i++)
        {
            _buffIdList.Add((int)_args[i]);
        }
    }

    protected override void OnDispose()
    {
        _buffIdList.Clear();
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        ChangeBuffLifeTime(target, count, true);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        ChangeBuffLifeTime(target, count, false);
    }

    private void ChangeBuffLifeTime(LogicLiveObject target, int count, bool isDo)
    {
        int sign = isDo ? 1 : -1;
        Fix64 totalChangeTime = _changeTime * count * sign;
        for (var i = 0; i < _buffIdList.Count; i++)
        {
            target.ChangeBuffLifeTime(_buffIdList[i], totalChangeTime);
        }
    }
}
