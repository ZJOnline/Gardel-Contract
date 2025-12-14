using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GameClass
{
    [Obsolete("貌似没用")]
    [CreateAssetMenu(fileName = "New Block Tile", menuName = "Tiles/Block Tile")]
    public class BlockTile : MistTileBase
    {
        [Header("尖刺图")]
        public Sprite BlockSprite;
        [Header("尖刺坑底图")]
        public Sprite BlockSpriteBase;

        public override bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
        {
            return base.StartUp(position, tilemap, go);
        }

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            base.GetTileData(position, tilemap, ref tileData);
            tileData.sprite = BlockSpriteBase;
        }
    }
}
