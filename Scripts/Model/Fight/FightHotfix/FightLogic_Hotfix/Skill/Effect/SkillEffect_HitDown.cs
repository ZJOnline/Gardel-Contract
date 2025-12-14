using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.HitDown)]
public class SkillEffect_HitDown : SkillEffectBase
{
    protected override void OnInit()
    {
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        if (target.IsControlFree)
            return;
        if(target.LogicObjectType != LogicObjectType.Basement)
        {
            BuffProcessor.AttachBuff(target, BuffId.HitDown, attacker);
            target.CastEvent(LogicObjectEvent.Animation, AnimationName.Down);
        }
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
