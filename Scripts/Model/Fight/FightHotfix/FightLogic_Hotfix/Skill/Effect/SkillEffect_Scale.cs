using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.Scale)]
public class SkillEffect_Scale : SkillEffectBase
{
    private Fix64 _scale;
    private Fix64 _recoverScale;
    protected override void OnInit()
    {
        _scale = (Fix64)_args[2];
        _recoverScale = 1 / _scale;
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.ChangeZoomScale(Fix64.Pow(_scale, count));
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.ChangeZoomScale(Fix64.Pow(_recoverScale, count));
    }
}
