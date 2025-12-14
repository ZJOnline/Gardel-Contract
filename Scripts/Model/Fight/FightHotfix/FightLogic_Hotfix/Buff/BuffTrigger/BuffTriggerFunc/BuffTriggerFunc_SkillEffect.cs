using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public class BuffTriggerFunc_SkillEffect : BuffTriggerFunc_Base
{
    private SkillEffectBase _skillEffect;
    private bool _hasHitFx;
    private int _attackerType;
    private int _defenderType;

    protected override void OnInit()
    {
        _hasHitFx = (int)_args[1] == 1;
        _attackerType = (int)_args[2];
        _defenderType = (int)_args[3];
        List<float> list = _args.GetRange(4, _args.Count - 4);
        _skillEffect = SkillEffectManager.Instance.Obtain(list);
    }

    protected override void OnDispose()
    {
        SkillEffectManager.Instance.Free(_skillEffect);
        _skillEffect = null;
    }

    protected override void OnDo()
    {
        var attacker = _buffTrigger.GetLiveObjectByType(_attackerType);
        if (attacker == null)
            return;
        var defender = _buffTrigger.GetLiveObjectByType(_defenderType);
        if (defender == null)
            return;
        if (_skillEffect == null)
        {
#if !FightLogic
            Log.Error("策划大大，buff触发效果配置错误，参数为：" + _args.ListToString());
#endif
        }
        else
        {
            _skillEffect.Do(attacker, defender, 1);
            LogicLiveObject target = _skillEffect.GetTarget(attacker, defender);
            if (_hasHitFx && target != null)
            {
                target.CastEvent(LogicObjectEvent.BodyEffect, _buffTrigger.Config.hitfxid);
            }
        }
    }


}
