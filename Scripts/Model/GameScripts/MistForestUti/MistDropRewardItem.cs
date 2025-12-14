using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GameCore.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MistDropRewardItem : MonoBehaviour
{
    public float TotalIdleTime = 1f;

    private SpriteRenderer _image;
    private GameObject _effect;
    private Transform _trans;
    private Action<MistDropRewardItem> _callBack;
    private bool _isTweening;
    private float _idleTime;

    private MistUnit _target;
    
    private void Awake()
    {
        _trans = transform;
    }

    void OnDisable()
    {
        DisposeImage();
        DisposeEffect();
    }

    void OnDestroy()
    {
        DestroyImage();
        _callBack = null;
    }

    private void Update()
    {
        if (_isTweening)
        {
            _idleTime -= Time.deltaTime;
            if(_idleTime < 0)
            {
                _trans.localPosition = Vector2.MoveTowards(_trans.localPosition, _target.UnityPosition, Time.deltaTime * 5);
                var dis = Vector2.Distance(_trans.localPosition, _target.UnityPosition);
                if (dis < 0.001f)
                {
                    _isTweening = false;
                    _callBack?.Invoke(this);
                }
            }
        }
    }

    public void SetData(int rewardId, int num, Vector2 unityPos, long playerUnitId, Action<MistDropRewardItem> callBack)
    {
        _target = MistBattleEnvironment.Instance.GetUnitById(playerUnitId);
        if(_target == null)
        {
            _callBack?.Invoke(this);
            return;
        }

        _isTweening = true;
        _idleTime = TotalIdleTime;
        _callBack = callBack;
        _trans.localPosition = unityPos;

        MistLootPackCarryConfig config = LogicConfigManager.Instance.GetExcelData<MistLootPackCarryConfig>()["id"][rewardId];
        SetImage(config.droprewardimg);
        SetEffect(config.droprewardeffect);
    }


    private void SetImage(string imageName)
    {
        if (string.IsNullOrEmpty(imageName))
        {
            DisposeImage();
            return;
        }

        if (_image == null)
        {
            var go = GameObjectUtil.AddChild(_trans.gameObject);
            _image = go.AddComponent<SpriteRenderer>();
        }
        else
        {
            _image.enabled = true;
        }
        MistBattleEnvironment.SetSpriteRender(_image, imageName);
    }

    private void DisposeImage()
    {
        if (_image != null)
        {
            _image.enabled = false;
        }
    }

    private void DestroyImage()
    {
        _image = null;
    }

    private void SetEffect(string effectName)
    {
        if (!string.IsNullOrEmpty(effectName))
        {
            _effect = CreateEffect(effectName);
        }
    }

    private void DisposeEffect()
    {
        if (_effect != null)
        {
            ReleaseEffect(_effect);
            _effect = null;
        }
    }

    private GameObject CreateEffect(string effectName)
    {
        var go = MistBattleEnvironment.MistEffectGetter.Invoke(effectName);
        var trans = go.transform;
        trans.SetParent(_trans);
        trans.localScale = Vector3.one;
        trans.localPosition = Vector3.zero;
        trans.localEulerAngles = Vector3.zero;
        return go;
    }

    private void ReleaseEffect(GameObject go)
    {
        if (MistBattleEnvironment.Instance != null)
        {
            MistBattleEnvironment.EffectReleaser(go);
        }
        else
        {
            Destroy(go);
        }
    }
}
