using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract partial class UnitBase : I3DPos
{
    public event Action<bool> OnUpdateVisible;
    private bool _isDispose;
    protected bool _isVisible;
    private Vector3 _position3D = Vector3.zero;
    private FixVector3 _viewLogicPos;

    private int _layerDepth;

    protected UnitTimeScaleCtrl _timeScaleCtrl;
    protected UnitMoveCtrl _moveCtrl;
    protected UnitRotateCtrl _rotateCtrl;


    protected abstract void OnSetData(LogicObjectBase logicObject);
    public UnitBase(UnitType unitType)
    {
        UnitType = unitType;
        GameObject = new GameObject();
        Object.DontDestroyOnLoad(GameObject);
        Transform = GameObject.transform;

        _timeScaleCtrl = new UnitTimeScaleCtrl(this);
    }


    public void SetKind(UnitKind kind)
    {
        UnitKind = kind;
    }

    public void SetData(LogicObjectBase logicObject)
    {
        LogicObject = logicObject;
        LogicObject.EvtObjectEvent = ProcessLogicEvent;

#if UNITY_EDITOR
        Transform.name = $"{this.GetType()}({LogicObject.Gid})";
#endif

        OnReset();

        UpdateVisible();
        RefreshPosition();
        RefreshForward();
        OnSetData(logicObject);
    }

    protected virtual void OnReset()
    {
        _isDispose = false;
        _layerDepth = 0;
        UnitManager.Instance.AddUnitToUpdateList(this);
        _moveCtrl?.OnReset();
        _rotateCtrl?.OnReset();
    }

    public void Dispose()
    {
        if (!_isDispose)
        {
            _isDispose = true;
            OnDispose();
            UnitManager.Instance.AddUnitToRecycleList(this);

            _moveCtrl?.OnDispose();
            _rotateCtrl?.OnDispose();
            _timeScaleCtrl.OnDispose();

            DisposeEvent();
            LogicObject = null;
        }
    }

    public void DisposeEvent()
    {
        LogicObject.EvtObjectEvent = null;
    }

    protected virtual void OnDispose() { }

    public void Update(float deltaTime)
    {
        deltaTime *= _timeScaleCtrl.TimeScale;
        OnUpdate(deltaTime);
    }

    protected virtual void OnUpdate(float deltaTime)
    {
        _moveCtrl?.OnUpdate(deltaTime);
        _rotateCtrl?.OnUpdate(deltaTime);
    }

    protected virtual void UpdateVisible()
    {
        _isVisible = LogicObject.IsVisible;
        GameObject.SetActive(_isVisible);
        OnUpdateVisible?.Invoke(_isVisible);
    }


    public bool IsMoving()
    {
        if (_moveCtrl != null)
        {
            return _moveCtrl.IsMoving;
        }
        return false;
    }

    private void RefreshForward()
    {
        _rotateCtrl?.FaceTo(LogicObject.Forward);
    }

    protected void SetScale(float scale)
    {
        Transform.localScale = scale * Vector3.one;
    }


    #region 坐标
    public Vector3 Position
    {
        get { return Transform.position; }
    }

    public void SetPosition3D(FixVector3 logicPos)
    {
        _position3D.x = (float)logicPos.x;
        _position3D.y = (float)logicPos.y;
        _position3D.z = (float)logicPos.z;
        SetPosition3D(_position3D);
    }

    public void SetPosition3D(Vector3 pos)
    {
        _position3D = pos;
        Transform.position = new Vector3(_position3D.x, _position3D.y + _position3D.z / FightMapSetting.XZ_RATIO, 0);
    }

    public void AddPosition3D(Vector3 addPos)
    {
        SetPosition3D(_position3D + addPos);
    }

    public void RefreshPosition()
    {
        SetPosition3D(LogicObject.LogicPos);
    }

    public void ChangePosSmooth(Fix64 speed)
    {
        _moveCtrl?.ChangePosSmooth(speed);
    }

    public Vector3 Position3D => _position3D;
    #endregion


    #region 层级
    public int GetDepth()
    {
        return DepthConst.GetDepth3DPos(Position3D) + GetDepthOffset() + GetLayerBaseDepth();
    }

    private int GetDepthOffset()
    {
        switch (UnitType)
        {
            case UnitType.Bullet:
                return 50;
            case UnitType.UIModel:
                return -(int)Position.z;
            default:
                return 0;
        }
    }

    public void SetDepthLayer(int layerIndex)
    {
        _layerDepth = layerIndex * DepthConst.DepthPerLayer;
    }

    public int GetLayerBaseDepth()
    {
        return _layerDepth;
    }
    #endregion


    #region 时间缩放
    public UnitTimeScaleCtrl TimeScaleCtrl => _timeScaleCtrl;

    #endregion

    public long Gid => LogicObject == null ? 0 : LogicObject.Gid;
    public GameObject GameObject { get; private set; }
    public Transform Transform { get; private set; }
    public UnitKind UnitKind { get; private set; }
    public UnitType UnitType { get; private set; }
    public LogicObjectBase LogicObject { get; private set; }
    public CampEnum Camp => LogicObject.Camp;
}
