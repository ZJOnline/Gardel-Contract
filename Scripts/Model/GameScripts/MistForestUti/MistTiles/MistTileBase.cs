using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;
using ETModel.Proto;

namespace GameClass
{
    [Serializable]
    [CreateAssetMenu(fileName = "New Mist Tile", menuName = "Tiles/Mist Tile")]
    public class MistTileBase : RuleTile
    {
#if UNITY_EDITOR
        public Color MinimapColor = Color.white;
        public Color DebugColor = Color.white;
        public static Sprite debugSprite;
        public static bool UseDebugColor;
#endif
        /// <summary>
        /// 格子类型，0表示没有类型，此时只有数组只有后3个值：x,y,地图阻挡id 
        /// </summary>
        public EnumGridType TileType;
        /// <summary>
        /// 阻挡图id
        /// </summary>
        public int BlockMapId;
        [SerializeField]
        /// <summary>
        /// 特殊格子属性
        /// </summary>
        public List<int> SpecailPropertyList;
        /// <summary>
        /// 格子阻挡范围（从左下角开始的一个范围）
        /// </summary>
        public Vector2Int BlockCellSize = Vector2Int.one;
        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            base.GetTileData(position, tilemap, ref tileData);
        }
        public override bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
        {
            if (MistBattleEnvironment.Instance != null)
                MistBattleEnvironment.Instance.RegistTile(position, this);
            return base.StartUp(position, tilemap, go);
        }
        public void SetDataByTile(Tile tile)
        {
            m_DefaultSprite = tile.sprite;
            name = tile.name;
        }
        public void SetTileData(Tile tile)
        {
            tile.sprite = m_DefaultSprite;
            tile.name = name;
        }
        public List<Vector3Int> GetBlockRange(Vector3Int pos)
        {
            if (BlockCellSize == Vector2Int.one)
            {
                return new List<Vector3Int>() { pos };
            }
            List<Vector3Int> list = new List<Vector3Int>();
            for (int x = 0; x < BlockCellSize.x; x++)
            {
                for (int y = 0; y < BlockCellSize.y; y++)
                {
                    list.Add(new Vector3Int(pos.x + x, pos.y + y, 1));
                }
            }
            return list;
        }

        private List<int> GetTileList(Vector3Int pos, Vector2Int mapSize)
        {
            List<int> list = new List<int>() { pos.x + (int)(mapSize.x * 0.5f), pos.y + (int)(mapSize.y * 0.5f), BlockMapId };
            if (TileType > 0)
            {
                list.Add((int)TileType);
                switch (TileType)
                {
                    case EnumGridType.EgtNormal:
                    case EnumGridType.EgtSpiderWeb:
                    case EnumGridType.EgtIce:
                        break;
                    case EnumGridType.EgtGrass:
                        if (SpecailPropertyList == null || SpecailPropertyList.Count == 0)
                        {
                            list.Add(0);//组
                        }
                        break;
                    case EnumGridType.EgtShop:
                        if (SpecailPropertyList == null || SpecailPropertyList.Count == 0) {
                            list.Add(0);//商店id
                            list.Add(0);//商店名字
                        }
                        break;
                    default:
                        break;
                }
                if (SpecailPropertyList!=null&& SpecailPropertyList.Count > 0)
                {
                    list.AddRange(SpecailPropertyList);
                }
            }
            return list;
        }

        /// <summary>
        /// 获得配置文件所需要的数据列表
        /// </summary>
        /// <returns></returns>
        public List<List<int>> GetCfgListData(Vector3Int pos, Matrix4x4 matrix4X4, Vector2Int mapSize)
        {
            List<List<int>> allList = new List<List<int>>();
            if (TileType == 0 && BlockMapId == 0)//即为没用的空格子，不需要导出配置
                return allList;
            allList.Add(GetTileList(pos, mapSize));
            if (BlockCellSize != Vector2Int.one)//没有旋转时才能使用range
            {
                if (matrix4X4 == Matrix4x4.identity)
                {
                    var list = GetBlockRange(pos);
                    for (int i = 1; i < list.Count; i++)
                    {
                        allList.Add(GetTileList(list[i], mapSize));
                    }
                }
                else
                {
                    Debug.LogWarning($"位置：{pos}的点{name}有缩放、偏移、旋转的情况");
                }
            }
            return allList;
        }
    }
}
