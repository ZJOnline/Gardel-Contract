using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

[SkillEffect(SkillEffectType.ReserveBullet)]
public class SkillEffect_ReserveBullet : SkillEffectBase
{
    List<float> _dataList;
    protected override void OnInit()
    {
        _dataList = _args.GetRange(2, _args.Count - 2);
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param = null)
    {
        target.ExtDataCenter.GetData<ReserveBulletData>().SetData(_dataList);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
    }
}
