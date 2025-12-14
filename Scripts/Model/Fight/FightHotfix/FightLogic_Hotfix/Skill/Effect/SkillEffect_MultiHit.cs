using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.MultiHit)]
public class SkillEffect_MultiHit : SkillEffectBase
{
    private int _multiCount;
    private Fix64 _multiSpeed;
    protected override void OnInit()
    {
        _multiCount = (int)_args[2];
        _multiSpeed = (Fix64)_args[3];
    }

    protected override void OnDispose()
    {

    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddMultiHit(_multiCount, _multiSpeed);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {

    }
}
