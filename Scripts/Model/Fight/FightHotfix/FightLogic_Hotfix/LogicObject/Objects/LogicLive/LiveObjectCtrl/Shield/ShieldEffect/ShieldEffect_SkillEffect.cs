using System.Collections.Generic;

public class ShieldEffect_SkillEffect : ShieldEffect_Base
{
    private SkillEffectBase _skillEffect;
    private List<float> _skillEffectArgs;
    protected override void OnInit()
    {
        _skillEffectArgs = _args.GetRange(1, _args.Count - 1);
        _skillEffect = SkillEffectManager.Instance.Obtain(_skillEffectArgs);
    }
    protected override void OnDispose()
    {
        SkillEffectManager.Instance.Free(_skillEffect);
        _skillEffect = null;
    }

    protected override void OnDo()
    {
        _skillEffect.Do(_logicShield.Data.attacker, _logicShield.Owner, 1);
    }
}
