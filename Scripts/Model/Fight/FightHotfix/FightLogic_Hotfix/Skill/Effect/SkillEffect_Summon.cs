using FightLogic_Hotfix.Scripts.LogicObject;

[SkillEffect(SkillEffectType.Summon)]
public class SkillEffect_Summon : SkillEffectBase
{
    private int _summonCfgId;
    private int _summonNum;
    private int _buffId;
    protected override void OnInit()
    {
        _summonCfgId = (int)_args[2];
        _summonNum = (int)_args[3];
        if(_args.Count > 4)
        {
            _buffId = (int)_args[4];
        }
    }


    protected override void OnDispose()
    {
        _buffId = 0;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        for (var i = 0; i < _summonNum; i++)
        {
            target.Summon(_summonCfgId, defender, null, _buffId);
        }
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {

    }
}
