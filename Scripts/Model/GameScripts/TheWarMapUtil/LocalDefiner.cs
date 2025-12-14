using System;
using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using GameClass;

public class LocalDefiner : MonoBehaviour
{
    public Vector2 LocalSize;
    public Vector2 Center;
    public int NameId;

    public Bounds localBounds => new Bounds(Center, LocalSize);

    /// <summary> 获取指定位置tile在区域中的位置（以左下角作为坐标原点,取值范围在0-1） </summary>
    /// <param name="cellPos"></param>
    /// <param name="tile"></param>
    /// <returns></returns>
    public Vector2 GetLocalPos(Vector2Int cellPos, Tilemap tile)
    {
        var worldPos = (Vector2)tile.CellToWorld((Vector3Int)cellPos);
        return GetShaderPos(worldPos, localBounds);
    }

    public static Vector2 GetShaderPos(Vector2 worldPos, Bounds localBound)
    {
        var localPos = worldPos - (Vector2)localBound.min;
        localPos = new Vector2(localPos.x / localBound.size.x, localPos.y / localBound.size.y);
        return localPos;
    }

#if UNITY_EDITOR
    [Header("按住Alt键,选中想要调试的tilemap组件,可以染色")]
    public float DebugRadius = 0.5f;
    // [Header("地图类型(处理坐标偏移)")]
    [EnumLabelPlus("地图类型")]
    public MapType CurrentMapType = MapType.TheWarMap;
    public enum MapType
    {
        [EnumLabelPlus("远征地图")]
        TheWarMap,
        [EnumLabelPlus("迷雾深林地图")]
        MistMap,
    }
    private void OnDrawGizmos()
    {
        var width = LocalSize.x;
        var height = LocalSize.y;
        Vector3[] corners = new Vector3[4]
        {
            Center+new Vector2(width/2,height/2),
            Center+new Vector2(width/2,-height/2),
            Center+new Vector2(-width/2,-height/2),
            Center+new Vector2(-width/2,height/2)
        };

        var temp = Gizmos.color;
        Gizmos.color = UnityEditor.Selection.activeObject == gameObject ? Color.cyan : Color.gray;
        Gizmos.DrawLine(corners[0], corners[1]);
        Gizmos.DrawLine(corners[1], corners[2]);
        Gizmos.DrawLine(corners[2], corners[3]);
        Gizmos.DrawLine(corners[3], corners[0]);
        Gizmos.color = temp;

        if (UnityEditor.Selection.activeObject is GameObject go && Event.current.alt)
        {
            var tilemap = go.GetComponent<Tilemap>();

            if (tilemap != null)
            {
                for (int x = tilemap.cellBounds.min.x; x < tilemap.cellBounds.max.x; x++)
                {
                    for (int y = tilemap.cellBounds.min.y; y < tilemap.cellBounds.max.y; y++)
                    {
                        //建立世界坐标到格子信息的映射
                        var tilePos = new Vector2Int(x, y);

                        var worldpos = tilemap.CellToWorld((Vector3Int)tilePos);
                        if (CurrentMapType != LocalDefiner.MapType.TheWarMap)
                        {
                            worldpos += new Vector3(0.5f, 0.5f, 0);
                        }
                        var tileBase = tilemap.GetTile((Vector3Int)tilePos);
                        if (tileBase is WarTile warTile)
                        {
                            var tempColor = Gizmos.color;
                            Gizmos.color = warTile.DebugColor;
                            Gizmos.DrawSphere(worldpos, DebugRadius);
                            Gizmos.color = tempColor;
                        }
                        else if (tileBase is MistTileBase mistTile)
                        {
                            var tempColor = Gizmos.color;
                            Gizmos.color = mistTile.DebugColor;
                            Gizmos.DrawSphere(worldpos, DebugRadius);
                            Gizmos.color = tempColor;
                        }
                        else
                        {
                            if (tileBase != null)
                            {
                                var tempColor = Gizmos.color;
                                Gizmos.color = Color.white;
                                Gizmos.DrawSphere(worldpos, DebugRadius);
                                Gizmos.color = tempColor;
                            }
                        }
                    }
                }
            }
        }
    }
#endif
}
