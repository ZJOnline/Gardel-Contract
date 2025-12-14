using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using GameClass.Effect;
using UnityEngine;

public class Effect
{
    private long _gid;
    private float _Tick;
    private bool _Executing;
    private GameObject _GameObject;
    private Transform _Transform;
    private Transform _EffectPoint;//特效释放点

    private EffectAssetWrap _EffectAssetWrap;
    private EffectStartData _EffectStartData;
    private UnitBase _host;
    private UnitBase _caster;

    private bool _timeScaleChanged;
    private bool _isVisible;
    private float _timeScale;
    private float _totalTimeScale;

    private bool _isFollowBoneScale;
    private Vector3 _originalScale;

    public bool Loaded { get { return _EffectAssetWrap != null; } }

    internal void OnReset(long gid)
    {
        if (_gid <= 0)
            _gid = gid;
    }

    public void OnStart(EffectStartData data)
    {
        _Executing = true;
        _isVisible = true;
        _EffectStartData = data;
        _timeScaleChanged = true;
        _totalTimeScale = 1;
        _Tick = data.playTime == 0 ? 0.5f : data.playTime;
        _originalScale = Vector3.one;
        // 加载资源
        OnEffectLoad();

        EffectManager.Instance.AddEffectToUpdateList(this);
    }


    private async void OnEffectLoad()
    {
        var effectName = GetEffectSkin(_EffectStartData.casterGid, _EffectStartData.effectName);
        if (string.IsNullOrEmpty(effectName))
            return;
        _host = UnitManager.Instance.GetUpdateUnit2(_EffectStartData.hostGid);
        EffectAssetWrap o = await EffectAssetManager.Instance.GetEffectAsset(effectName, _host);
        if (o == null)
        {
            return;
        }
        if (!_Executing || o.EffectName != effectName || (_EffectAssetWrap != null && _EffectAssetWrap.EffectName == o.EffectName))
        {
            EffectAssetManager.Instance.ReclaimEffectAsset(o);
            return;
        }
        RegisterCasterVisibleUpdate();

        _EffectAssetWrap = o;
        _GameObject = _EffectAssetWrap.GameObject;
        _Transform = _GameObject.transform;
        InitTimeSpace();
        InitTimeScale();
        InitEffectPoint();
        InitPos();
        InitRotation();
        InitScale();
        _GameObject.SetActive(_isVisible);

        _Transform.SetParent(EffectManager.EffectRoot);
        _EffectAssetWrap.Play();
        ShaderManager.Instance.RefreshShader(_GameObject);
    }

    private string GetEffectSkin(long casterGid, string effectName)
    {
        if (casterGid == 0)
            return effectName;
        _caster = UnitManager.Instance.GetUpdateUnit2(_EffectStartData.casterGid);
        if (_caster != null && _caster is UnitPet unitPet)
        {
            var effectSkinCfg = LogicConfigManager.Instance.FightEffectSkin_effectname[effectName];
            if (effectSkinCfg == null)
            {
                return effectName;
            }
            int effectSkinId = PetConfigUtil.GetSpineConfig(unitPet.LogicPet.SpineId).effectskinid;
            if (effectSkinId >= effectSkinCfg.postfix.Count)
            {
                return effectName;
            }
            else
            {
                int postFix = effectSkinCfg.postfix[effectSkinId];
                if (postFix == -1)
                {
                    return string.Empty;
                }
                else if (postFix == 0)
                {
                    return effectName;
                }
                else
                {
                    return $"{effectName}_{postFix}";
                }
            }
        }
        return effectName;
    }

    internal void OnUpdate(float deltaTime)
    {
        if (!_Executing)
        {
            return;
        }

        deltaTime = OnUpdateTimeScale(deltaTime);
        OnUpdatePosAndRotation();
        OnUpdateScale();
        if (_Tick > 0)
        {
            _Tick -= deltaTime;
            if (_Tick <= 0)
            {
                OnDispose();
            }
        }
    }

    private void InitTimeScale()
    {
        _timeScale = _EffectStartData.timeScale > 0 ? _EffectStartData.timeScale : 1.0f;
        if (_host != null || _timeScale != 1.0f)
        {
            _timeScaleChanged = true;
        }
    }

    private void InitEffectPoint()
    {
        if (_EffectStartData.followPoint)
        {
            _EffectPoint = _EffectStartData.followPoint;
        }
        else if (_EffectStartData.modelEffectPointIndex >= -2)
        {
            if (_host is UnitLive unitLive)
            {
                _EffectPoint = unitLive.GetEffectPoint(_EffectStartData.modelEffectPointIndex);
                if (_EffectPoint != null)
                {
                    _isFollowBoneScale = unitLive.IsPointFollowBoneScale(_EffectStartData.modelEffectPointIndex);
                }
            }
        }
    }

    private void InitPos()
    {
        if (_EffectPoint != null)
        {
            _Transform.position = _EffectPoint.position;
        }
        else if (_EffectStartData.initPosition.HasValue)
        {
            _Transform.position = _EffectStartData.initPosition.Value;
        }
    }

    private void InitRotation()
    {
        if (_EffectPoint != null && _EffectStartData.isFollowRotation)
        {
            _Transform.rotation = _EffectPoint.rotation;
        }
        else if (_EffectStartData.initEulerAngles.HasValue)
        {
            _Transform.eulerAngles = _EffectStartData.initEulerAngles.Value;
        }
    }

    private void InitScale()
    {
        if (_EffectPoint != null && _EffectStartData.hostGid > 0)
        {
            if (_host != null)
            {
                if (_host is UnitPet unitPet)
                {
                    if (unitPet.LogicPet != null)
                    {
                        var spineConfig = PetConfigUtil.GetSpineConfig(unitPet.LogicPet.SpineId);
                        switch (_EffectAssetWrap.Proxy.scaleType)
                        {
                            case EffectScaleType.None:
                                _originalScale = Vector3.one;
                                break;
                            case EffectScaleType.ModelScale:
                                _originalScale = spineConfig.scenescale == 0 ? Vector3.one : Vector3.one * spineConfig.scenescale;
                                break;
                            case EffectScaleType.ModelSize:
                                _originalScale = spineConfig.effectscale == 0 ? Vector3.one : Vector3.one * spineConfig.effectscale;
                                break;
                        }
                        _originalScale *= (float)unitPet.LogicPet.ZoomScale;
                    }
                }
                else if (_host is UnitUIModel unitUIModel)
                {
                    if (unitUIModel.LogicUIModel != null)
                    {
                        var spineConfig = PetConfigUtil.GetSpineConfig(unitUIModel.LogicUIModel.SpineId);
                        switch (_EffectAssetWrap.Proxy.scaleType)
                        {
                            case EffectScaleType.None:
                                _originalScale = Vector3.one;
                                break;
                            case EffectScaleType.ModelScale:
                                _originalScale = spineConfig.scenescale == 0 ? Vector3.one : Vector3.one * spineConfig.scenescale;
                                break;
                            case EffectScaleType.ModelSize:
                                _originalScale = spineConfig.effectscale == 0 ? Vector3.one : Vector3.one * spineConfig.effectscale;
                                break;
                        }
                        _originalScale *= spineConfig.uiscale / spineConfig.scenescale;
                    }
                }
                _Transform.localScale = _originalScale;
                OnUpdateScale();
            }
        }
    }

    private void OnUpdatePosAndRotation()
    {
        if (_GameObject == null)
            return;
        if (_EffectPoint == null)
            return;
        if (_EffectStartData.isFollowPosition && _EffectStartData.isFollowRotation)
        {
            _Transform.SetPositionAndRotation(_EffectPoint.position, _EffectPoint.rotation);
        }
        else if (_EffectStartData.isFollowPosition)
        {
            _Transform.position = _EffectPoint.position;
        }
    }

    private void OnUpdateScale()
    {
        if (_GameObject == null)
            return;
        if (_EffectPoint == null)
            return;
        if (!_isFollowBoneScale)
            return;
        _Transform.localScale = new Vector3(_originalScale.x * _EffectPoint.localScale.x, _originalScale.y * _EffectPoint.localScale.y);
    }

    private void RegisterCasterVisibleUpdate()
    {
        if (_host != null && _EffectStartData.isFollowVisible)
        {
            _host.OnUpdateVisible += OnUpdateCasterVisible;
        }
    }

    private void UnRegisterCasterVisibleUpdate()
    {
        if (_host != null && _EffectStartData.isFollowVisible)
        {
            _host.OnUpdateVisible -= OnUpdateCasterVisible;
        }
    }

    private void OnUpdateCasterVisible(bool isVisible)
    {
        if (_host != null && _EffectStartData.isFollowVisible)
        {
            SetVisible(isVisible);
        }
    }

    public void OnDispose()
    {
        if (_Executing)
        {
            _Executing = false;
            SetVisible(true);
            if (_EffectAssetWrap != null)
            {
                EffectAssetManager.Instance.ReclaimEffectAsset(_EffectAssetWrap);
                _EffectAssetWrap = null;
            }
            UnRegisterCasterVisibleUpdate();
            DisposeTimeSpace();
            EffectManager.Instance.AddEffectToRecycleList(this);
            _gid = -1;
            _Tick = 0;
            _GameObject = null;
            _Transform = null;
            _EffectPoint = null;
            _EffectStartData = default(EffectStartData);
            _timeScale = 1.0f;
            _host = null;
            _caster = null;
        }
    }


    public void Replay()
    {
        if (!_Executing)
            return;

        if (_EffectAssetWrap != null)
        {
            _EffectAssetWrap.Stop();
            _EffectAssetWrap.Play();
            //_EffectAssetWrap.Play(true);
            ResetTimer();
        }
    }



    #region 时间缩放相关

    public float TimeScale
    {
        get { return _timeScale; }
        set
        {
            if (_timeScale != value)
            {
                _timeScale = Mathf.Max(0f, value);
                InvalidTimeScale();
            }
        }
    }

    private void InvalidTimeScale()
    {
        _timeScaleChanged = true;
    }

    private void OnTimeScaleChange(float @new, float @old)
    {
        InvalidTimeScale();
    }

    private float OnUpdateTimeScale(float dt)
    {
        if (_timeScaleChanged && _EffectAssetWrap != null)
        {
            _totalTimeScale = _timeScale * GetTimeSpaceScale();
            _timeScaleChanged = false;
            _EffectAssetWrap.SetEffectSpeed(_totalTimeScale);
        }
        
        dt *= _totalTimeScale;
        return dt;
    }

    private float GetTimeSpaceScale()
    {
        switch (_EffectStartData.timeSpaceType)
        {
            case EffectTimeSpaceType.FollowHost:
                if (_host != null)
                    return _host.TimeScaleCtrl.TimeScale;
                break;
            case EffectTimeSpaceType.FollowCaster:
                if (_caster != null)
                    return _caster.TimeScaleCtrl.TimeScale;
                break;
        }
        return 1;
    }
    private void InitTimeSpace()
    {
        switch (_EffectStartData.timeSpaceType)
        {
            case EffectTimeSpaceType.FollowHost:
                if (_host != null)
                    _host.TimeScaleCtrl.TimeScaleChange += OnTimeScaleChange;
                return;
            case EffectTimeSpaceType.FollowCaster:
                if (_caster != null)
                    _caster.TimeScaleCtrl.TimeScaleChange += OnTimeScaleChange;
                return;
        }
    }

    private void DisposeTimeSpace()
    {
        switch (_EffectStartData.timeSpaceType)
        {
            case EffectTimeSpaceType.FollowHost:
                if (_host != null)
                    _host.TimeScaleCtrl.TimeScaleChange -= OnTimeScaleChange;
                return;
            case EffectTimeSpaceType.FollowCaster:
                if (_caster != null)
                    _caster.TimeScaleCtrl.TimeScaleChange -= OnTimeScaleChange;
                return;
        }
    }

    #endregion

    #region Setter & Properties
    public void SetVisible(bool isShow)
    {
        _isVisible = isShow;
        if (_GameObject)
        {
            _GameObject.SetActive(isShow);
        }
    }

    public void ResetTimer()
    {
        _Tick = _EffectStartData.playTime;
    }



    internal bool isFinish
    {
        get { return _Executing == false; }
        set
        {
            if (_Executing)
            {
                _Tick = 0;
            }
        }
    }

    public long gid => _gid;
    public GameObject Go => _GameObject;
    public Vector3 Position => _Transform.position;
    public Vector3 Forward => _Transform.forward;
    public float Lifetime => _EffectStartData.playTime;
    public float SurplusLifetime { get { return _Tick; } set { _Tick = value; } }
    public bool IsVisible => _isVisible;
    #endregion
}
