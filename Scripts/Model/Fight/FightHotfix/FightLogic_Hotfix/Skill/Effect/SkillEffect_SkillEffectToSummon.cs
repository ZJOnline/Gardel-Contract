using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

[SkillEffect(SkillEffectType.SkillEffectToSummon)]
public class SkillEffect_SkillEffectToSummon : SkillEffectBase
{
    private SkillEffectBase _skillEffect;
    protected override void OnInit()
    {
        List<float> list = _args.GetRange(2, _args.Count - 2);
        _skillEffect = SkillEffectManager.Instance.Obtain(list);
    }

    protected override void OnDispose()
    {
        SkillEffectManager.Instance.Free(_skillEffect);
        _skillEffect = null;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        List<LogicSummon> summonList = target.GetSummonList();
        if (summonList != null)
        {
            for (var i = 0; i < summonList.Count; i++)
            {
                _skillEffect.Do(target, summonList[i], 1);
            }
        }
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
