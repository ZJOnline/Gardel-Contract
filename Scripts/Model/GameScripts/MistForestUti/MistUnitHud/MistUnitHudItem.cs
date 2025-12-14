using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MistUnitHudItem : MonoBehaviour
{
    public MistUnitHudItemAnchor AnchorType;
    public int Priority;

    protected Transform _trans;
    protected MistUnit _unit;
    protected bool _isDispose;

    protected virtual void OnDispose() { }
    protected virtual void OnReactive() { }

    protected virtual void Awake()
    {
        _trans = transform;
    }

    public void Reactive(MistUnit unit)
    {
        _isDispose = false;
        _unit = unit;
        OnReactive();
    }

    public void Dispose()
    {
        if(!_isDispose)
        {
            _isDispose = true;
            OnDispose();
            _unit = null;
        }
    }

    public void SetLocalPosition(Vector3 localPosition)
    {
        _trans.localPosition = localPosition;
    }

    public void SetSiblingIndex(int index)
    {
        _trans.SetSiblingIndex(index);
    }
}

public enum MistUnitHudItemAnchor
{
    Top,
    Bottom,
    Center,
}