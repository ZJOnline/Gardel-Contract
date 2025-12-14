using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.FightHud)]
public class SkillEffect_FightHud : SkillEffectBase
{
    private int _index;
    
    protected override void OnInit()
    {
        _index = (int)_args[2];
    }

    protected override void OnDispose()
    {
    }


    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.CastEvent(FightLogic_Hotfix.Scripts.Data.LogicObjectEvent.FightHudCommon, _index);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
