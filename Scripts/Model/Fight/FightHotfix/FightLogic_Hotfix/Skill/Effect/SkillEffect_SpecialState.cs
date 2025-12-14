using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.SpecialState)]
public class SkillEffect_SpecialState : SkillEffectBase
{
    private int _stateEnum;
    protected override void OnInit()
    {
        _stateEnum = (int)_args[2];
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        target.AddSpecialState(_stateEnum, count);
        FightSpecialState stateCfg = LogicConfigManager.Instance.FightSpecialState_id[_stateEnum];
        if (stateCfg.isshowhud)
        {
            target.CastEvent(LogicObjectEvent.FightHudSpecialState, _stateEnum);
        }
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveSpecialState(_stateEnum, count);
    }

    protected override void OnDispose()
    {
        
    }

    
}
