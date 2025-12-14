using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiveUnitShieldCtrl : LiveUnitCtrlBase
{
    private Dictionary<int, Effect> _effectDic = new Dictionary<int, Effect>();
    public LiveUnitShieldCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnDispose()
    {
        foreach (var effect in _effectDic.Values)
        {
            effect.OnDispose();
        }
        _effectDic.Clear();
    }

    public void InitShieldCtrl()
    {
        var shields = _unitLive.LogicLiveObject.GetAllShields();
        if (shields != null)
        {
            for (var i = 0; i < shields.Count; i++)
            {
                AddShield(shields[i]);
            }
        }
    }

    public void AddShield(LogicShield logicShield)
    {
        int configId = logicShield.ShieldConfigId;
        if (!_effectDic.ContainsKey(configId))
        {
            Effect effect = EffectUtil.CreateBodyEffect(UnitLive.Gid, logicShield.ShieldConfig.fxid);
            _effectDic.Add(configId, effect);
        }
    }

    public void RemoveShield(LogicShield logicShield)
    {
        int configId = logicShield.ShieldConfigId;
        if (_effectDic.TryGetValue(configId, out Effect effect))
        {
            _effectDic.Remove(configId);
            effect.OnDispose();
        }
    }
}
