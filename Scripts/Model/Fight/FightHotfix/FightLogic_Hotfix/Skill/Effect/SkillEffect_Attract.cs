using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Attract)]
public class SkillEffect_Attract : SkillEffectBase
{
    private SkillAttractedInfo _attractedInfo;
    protected override void OnInit()
    {
        _attractedInfo = new SkillAttractedInfo();
        _attractedInfo.velocity = _args[2];
        _attractedInfo.gap = _args[3];
    }
    protected override void OnDispose()
    {
        _attractedInfo = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        _attractedInfo.attacker = attacker;
        target.BeAttracted(_attractedInfo);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.StopAttracted(attacker);
    }
}
