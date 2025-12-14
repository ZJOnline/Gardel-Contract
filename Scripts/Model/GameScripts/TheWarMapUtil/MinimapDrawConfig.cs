using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public class MinimapDrawConfig
    {
        public string MapFileName { get; set; }
        public int MapName { get; set; }
        public float ShaderWidth { get; set; }
        public float ShaderHeight { get; set; }
        public TheWarMapDataRegion Region { get; internal set; }
        public Bounds RegionBounds { get; internal set; }
        public TheWarMapController Controller => TheWarMapController.Instance;

        public bool HitTest(Vector2Int cellPos)
        {
            if (Controller == null) return false;

            var worldPos = Controller.GetCellWorldPosition((Vector3Int)cellPos);
            return RegionBounds.Contains(worldPos);
        }

        public Vector2 GetShaderPos(Vector2Int cellPos)
        {
            if (Controller == null) return default;

            var worldPos = Controller.GetCellWorldPosition((Vector3Int)cellPos);
            return LocalDefiner.GetShaderPos((Vector2)worldPos, RegionBounds);
        }
    }
}
