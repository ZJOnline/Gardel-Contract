using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Shield)]
public class SkillEffect_Shield : SkillEffectBase
{
    private int _shieldConfigId;
    protected override void OnInit()
    {
        _shieldConfigId = (int)_args[2];
    }

    protected override void OnDispose()
    {

    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        ShieldData shieldData = new ShieldData();
        shieldData.configId = _shieldConfigId;
        shieldData.attacker = attacker;
        target.AddShield(shieldData);
    }

    

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveShield(_shieldConfigId);
    }
}
