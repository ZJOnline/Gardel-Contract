using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.Seal)]
public class SkillEffect_Seal : SkillEffectBase
{
    private SkillSealedInfo _sealedInfo;
    protected override void OnInit()
    {
        _sealedInfo = new SkillSealedInfo();
        _sealedInfo.sealDuration = (Fix64)_args[2];
        _sealedInfo.appearFxId = (int)_args[3];
        _sealedInfo.appearOffsetX = (Fix64)_args[4];
    }

    protected override void OnDispose()
    {
        _sealedInfo = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        _sealedInfo.attacker = attacker;
        target.BeSealed(_sealedInfo);
    }


    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
