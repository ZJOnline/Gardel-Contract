using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UnitCtrlBase
{
    protected UnitBase _unit;
    public UnitCtrlBase(UnitBase unit)
    {
        _unit = unit;
    }

    public virtual void OnReset() { }
    public abstract void OnDispose();
    public virtual void OnUpdate(float deltaTime) { }

    public UnitBase Unit => _unit;
}
