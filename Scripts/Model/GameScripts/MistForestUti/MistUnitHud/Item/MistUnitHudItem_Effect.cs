using GameClass;
using UnityEngine;

public class MistUnitHudItem_Effect : MistUnitHudItem
{
    private GameObject _effectGo;
    private string _effectName;

    protected override void OnDispose()
    {
        RemoveEffect();
    }

    public void SetEffect(string effectName)
    {
        if (string.IsNullOrEmpty(effectName))
            return;
        if (effectName == _effectName)
            return;
        RemoveEffect();
        _effectName = effectName;
        _effectGo = MistBattleEnvironment.UIEffectGetter(effectName, _trans);
    }

    private void RemoveEffect()
    {
        if (_effectGo != null)
        {
            MistBattleEnvironment.UIEffectReleaser(_effectGo);
            _effectGo = null;
            _effectName = null;
        }
    }
}
