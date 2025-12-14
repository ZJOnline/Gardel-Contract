using DigitalRuby.LightningBolt;
using GameClass;
using GameCore.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MistLineEffect
{
    private Transform _parent;
    private GameObject _effect;
    private LightningBoltScript[] _chainArr;

    public MistLineEffect(Transform parent)
    {
        _parent = parent;
    }

    public void SetEffectName(string effectName)
    {
        ReleaseEffect();
        _effect = MistBattleEnvironment.MistEffectGetter(effectName);
        GameObjectUtil.AttachChild(_parent.gameObject, _effect);
        _chainArr = _effect.GetComponentsInChildren<LightningBoltScript>();
    }

    public void Dispose()
    {
        ReleaseEffect();
    }

    public void Update(Vector3 startPos, Vector3 endPos)
    {
        LightningBoltScript lightning;
        for (var i = 0; i < _chainArr.Length; i++)
        {
            lightning = _chainArr[i];
            lightning.StartPosition = startPos;
            lightning.EndPosition = endPos;
        }
    }

    public void SetActive(bool isActive)
    {
        _parent.gameObject.SetActive(isActive);
    }

    private void ReleaseEffect()
    {
        if (_effect != null)
        {
            MistBattleEnvironment.EffectReleaser(_effect);
            _effect = null;
        }
        _chainArr = null;
    }
}
