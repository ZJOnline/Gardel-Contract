using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace ETHotfix
{
    public class TileMapAgent
    {
        public Tilemap Tilemap;
        public List<Vector3Int> PosList = new List<Vector3Int>();
        public List<TileBase> TileList = new List<TileBase>();

        public TileMapAgent(Tilemap map)
        {
            Tilemap = map;
        }
        public void ClearData()
        {
            PosList.Clear();
            TileList.Clear();
        }
        public void AddTile(Vector3Int pos, TileBase tile)
        {
            PosList.Add(pos);
            TileList.Add(tile);
        }
        public void SetTile()
        {
            if (PosList.Count == 0 || TileList.Count == 0)
            {
                return;
            }
            Tilemap.SetTiles(PosList.ToArray(), TileList.ToArray());
        }
    }
}