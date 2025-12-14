using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.NormalSkillRange)]
public class SkillEffect_NormalSkillRange : SkillEffectBase
{
    private Fix64 _changeRange;
    protected override void OnInit()
    {
        _changeRange = (Fix64)_args[2];
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        ChangeRange(target, count, true);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        ChangeRange(target, count, false);
    }

    protected override void OnDispose()
    {

    }

    private void ChangeRange(LogicLiveObject target, int count, bool isDo)
    {
        int sign = isDo ? 1 : -1;
        Fix64 changeValue = _changeRange * count * sign;
        target.ChangeNormalSkillRange(changeValue);
    }
}
