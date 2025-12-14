using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public struct WarTileProperty
{
    public TheWarCellPropertyEnum PropertyType;
    public long RawValue;

    public WarTileProperty(TheWarCellPropertyEnum propertyType)
    {
        PropertyType = propertyType;
        RawValue = default;
    }

    public void SetValue(long value)
    {
        RawValue = value;
    }

    public long GetValue()
    {
        return RawValue;
    }
}
