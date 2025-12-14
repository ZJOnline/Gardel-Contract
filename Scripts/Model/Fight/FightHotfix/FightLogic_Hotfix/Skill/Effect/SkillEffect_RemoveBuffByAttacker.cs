using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.RemoveBuffByAttacker)]
public class SkillEffect_RemoveBuffByAttacker : SkillEffectBase
{
    private int _buffId;
    private int _removeCount;
    protected override void OnInit()
    {
        _buffId = (int)_args[2];
        _removeCount = (int)_args[3];
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.RemoveBuffByAttacker(attacker, _buffId, _removeCount);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
