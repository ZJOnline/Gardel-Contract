using ETModel.Proto;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Tilemaps;
using WarTileTriggers;

[Serializable]
public partial class WarTile : HexagonalRuleTile
{
#if UNITY_EDITOR
    public Color MinimapColor = Color.white;
    public Color DebugColor = Color.white;
    public static Sprite debugSprite;
    public static bool UseDebugColor;
#endif
    /// <summary> 静态格子(非逻辑对象) </summary>
    public bool StaticTile;
    /// <summary> 使用规则瓦片 </summary>
    public bool UseRuleTile;

    /// <summary> 预设精灵图索引 </summary>
    public int SpriteIndex;
    /// <summary> 预设精灵图 </summary>
    public List<Sprite> Sprites;

    public Tilemap HostTile { get; set; }
    public Vector3Int CurrentPos { get; set; }

    [NonSerialized]
    private string m_assetName;
    public string AssetName
    {
        get
        {
            if (string.IsNullOrEmpty(m_assetName)) m_assetName = name;
            return m_assetName;
        }
        set => m_assetName = value;
    }
    public PropertyDict thePropertyDict => _propertyDict;
    /// <summary> 格子名称 </summary>
    public int TileName;
    /// <summary> 格子描述 </summary>
    public int TileDes;

    [SerializeField]
    PropertyDict _propertyDict = new PropertyDict();
    [SerializeField]
    public TriggerManager TriggerManager = new TriggerManager();

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
#if UNITY_EDITOR
        if (UseDebugColor)
        {
            tileData.color = DebugColor;
            tileData.sprite = debugSprite;
        }
        else
        {
            SetSprite(position, tilemap, ref tileData);
        }
#else
        SetSprite(position, tilemap, ref tileData);
#endif
    }

    private void SetSprite(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        if (UseRuleTile)
        {
            base.GetTileData(position, tilemap, ref tileData);
        }
        else
        {
            if (SpriteIndex == -1)
            {
                tileData.sprite = null;
            }
            else
            {
                if (Sprites != null && Sprites.Count > 0)
                    tileData.sprite = Sprites[SpriteIndex];
                else
                    tileData.sprite = null;
            }
        }

    }

    public void Refresh()
    {
        if (HostTile == null) return;
        HostTile.RefreshTile(CurrentPos);
    }

    public Vector3 GetWorldPosition()
    {
        if (HostTile == null) return default;
        return HostTile.CellToWorld(CurrentPos);
    }


    public override bool RuleMatch(int neighbor, TileBase tile)
    {
        if (tile is WarTile warTile && m_Self is WarTile selfTile)
        {
            switch (neighbor)
            {
                case TilingRule.Neighbor.This: return warTile.AssetName == selfTile.AssetName;
                case TilingRule.Neighbor.NotThis: return warTile.AssetName != selfTile.AssetName;
            }
        }
        else
        {
            switch (neighbor)
            {
                case TilingRule.Neighbor.This: return tile == m_Self;
                case TilingRule.Neighbor.NotThis: return tile != m_Self;
            }
        }

        return true;
    }

    /// <summary>
    /// 以override的方式改写属性(参数中没有的属性保持原值)
    /// </summary>
    /// <param name="properties"></param>
    public void ModifyPropertyByDict(PropertyDict properties)
    {
        if (properties == null) return;

        foreach (var property in properties.Values)
        {
            _propertyDict[property.PropertyType] = property;
        }
    }

    public void ReplacePropertyByDict(PropertyDict properties)
    {
        _propertyDict.Clear();

        if (properties == null) return;

        foreach (var property in properties.Values)
        {
            _propertyDict[property.PropertyType] = property;
        }
    }

    public void SetValue(TheWarCellPropertyEnum propertyType, long value)
    {
        WarTileProperty target = default;
        PropertyDict targetDict = null;
        targetDict = _propertyDict;


        if (!targetDict.ContainsKey(propertyType))
        {
            target = new WarTileProperty(propertyType);
            targetDict.Add(propertyType, target);
        }
        else
        {
            target = targetDict[propertyType];
        }

        long newValue = value;
        target.SetValue(value);
        targetDict[propertyType] = target;
        TriggerManager.RaisePropertyChanged(propertyType, newValue);
    }

    private void SetValueInt(TheWarCellPropertyEnum propertyType, int value)
    {
        SetValue(propertyType, value);
    }
    private void SetValueBool(TheWarCellPropertyEnum propertyType, bool value)
    {
        SetValue(propertyType, value ? 1 : 0);
    }
    private void SetValueFloat(TheWarCellPropertyEnum propertyType, float value)
    {
        SetValue(propertyType, (int)(value * 1000));
    }
    private void SetValueLong(TheWarCellPropertyEnum propertyType, long value)
    {
        SetValue(propertyType, value);
    }
    private void SetValueVector2Int(TheWarCellPropertyEnum propertyType, Vector2Int value)
    {
        var rawValue = MergeInt(value.x, value.y);
        SetValue(propertyType, rawValue);
    }

    public long GetValue(TheWarCellPropertyEnum propertyType)
    {
        PropertyDict targetDict = null;
        if (targetDict == null) targetDict = _propertyDict;
        targetDict.TryGetValue(propertyType, out WarTileProperty target);
        return target.GetValue();
    }

    private int GetValueInt(TheWarCellPropertyEnum propertyType)
    {
        return GetValue(propertyType).ToInt();
    }
    private float GetValueFloat(TheWarCellPropertyEnum propertyType)
    {
        return GetValue(propertyType).ToFloat();
    }
    private bool GetValueBool(TheWarCellPropertyEnum propertyType)
    {
        return GetValue(propertyType).ToBool();
    }
    private long GetValueLong(TheWarCellPropertyEnum propertyType)
    {
        return GetValue(propertyType);
    }
    private Vector2Int GetValueVector2Int(TheWarCellPropertyEnum propertyType)
    {
        return GetValue(propertyType).ToVector2Int();
    }

    public TheWarCell ConvertToProto(Vector2Int pos, int layerIndex)
    {
        TheWarCell proto = new TheWarCell()
        {
            Name = AssetName,
            Pos = new Position { X = pos.x, Y = pos.y },
            TileMapIndex = layerIndex,
            IsStatic = StaticTile
        };

        return proto;
    }

    public TheWarPropertyMap GetPropertyMap()
    {
        TheWarPropertyMap res = new TheWarPropertyMap();
        foreach (var item in _propertyDict)
        {
            res.Keys.Add(item.Key);
            res.Values.Add(item.Value.RawValue);
        }

        return res;
    }
    public static int[] GetHighLow(long value)
    {
        int high = (int)(value >> 32);
        int low = (int)(value & 0x00000000ffffffffL);
        return new int[2] { high, low };
    }
    public static long MergeInt(int high, int low)
    {
        return ((long)high << 32) | (low & 0x00000000ffffffff);
    }

    [Serializable]
    public class PropertyDict : SerializableDictionary<TheWarCellPropertyEnum, WarTileProperty> { }
}

public static class WarTilePropUtil
{
    public static float ToFloat(this long value)
    {
        return value.NetLong2Float();
    }

    public static int ToInt(this long value)
    {
        return (int)value;
    }

    public static bool ToBool(this long value)
    {
        return value == 0 ? false : true;
    }

    public static Vector2Int ToVector2Int(this long value)
    {
        var xy = WarTile.GetHighLow(value);
        return new Vector2Int(xy[0], xy[1]);
    }
}

