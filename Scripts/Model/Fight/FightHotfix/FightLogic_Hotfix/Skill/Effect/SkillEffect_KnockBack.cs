using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.KnockBack)]
public class SkillEffect_KnockBack : SkillEffectBase
{
    private SkillKnockBackInfo _knockBackInfo;
    protected override void OnInit()
    {
        _knockBackInfo = new SkillKnockBackInfo();
        _knockBackInfo.velocity = (Fix64)_args[2];
        _knockBackInfo.duration = (Fix64)_args[3];
    }
    protected override void OnDispose()
    {
        _knockBackInfo = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        if (target.LogicObjectType != LogicObjectType.Basement)
        {
            target.KnockBack(attacker, _knockBackInfo);
        }
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
