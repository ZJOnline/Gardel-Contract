using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[AttributeUsage(AttributeTargets.Property)]
public class TilePropertyAttribute : Attribute
{
    public static readonly Type BoolType = typeof(bool);
    public static readonly Type IntType = typeof(int);
    public static readonly Type FloatType = typeof(float);
    public static readonly Type LongType = typeof(long);
    public static readonly Type EnumType = typeof(Enum);
    public static readonly Type Vector2IntType = typeof(Vector2Int);

    public TheWarCellPropertyEnum PropType { get; private set; }
    public string Describ { get; private set; }
    public bool Editable { get; private set; }
    public TheWarCellTypeEnum HostType { get; private set; }
    public bool OnlyForNull { get; private set; }

    public TilePropertyAttribute(
        TheWarCellPropertyEnum propType = TheWarCellPropertyEnum.TwcpNull,
        string describ = "",
        TheWarCellTypeEnum hostType = TheWarCellTypeEnum.TwctNull,
        bool editable = true,
        bool onlyForNull = false
        )
    {
        PropType = propType;
        Describ = string.IsNullOrEmpty(describ) ? PropType.ToString() : describ;
        Editable = editable;
        HostType = hostType;
        OnlyForNull = onlyForNull;
    }
}
