using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LiveUnitCtrlBase : UnitCtrlBase
{
    protected UnitLive _unitLive;

    public LiveUnitCtrlBase(UnitBase unit) : base(unit)
    {
        _unitLive = unit as UnitLive;
    }

    public UnitLive UnitLive => _unitLive;
}
