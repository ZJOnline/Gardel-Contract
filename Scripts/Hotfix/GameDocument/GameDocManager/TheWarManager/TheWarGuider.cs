using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 管理远征引导行为
    /// </summary>
    public static class TheWarGuider
    {
        public static void FocusPlayerSpawnNear()
        {
            var env = GameDocument.Instance.TheWarManager.Environment;

            List<Vector2Int> focusCells = new List<Vector2Int>();
            foreach (var cellObj in env.GetLogicCell(env.SelfInfo.SpawnPos).BorderCells)
                focusCells.Add(cellObj.Position);

            TheWarMapController.Instance.CellSelectEffect.gameObject.SetActiveEx(true);
            TheWarMapController.Instance.CellSelectEffect.SetSelectCell(focusCells, CellSelectEffect.TemplateTypeEnum.BlinkPlusItem_NoEdge);
        }

        public static void MoveCameraToCellSmooth(Vector2Int targetCell)
        {
            Vector2 sourcePosition = TheWarMapController.Instance.VCConfiner.VirtualCamera.transform.position;
            Vector2 position = TheWarMapController.Instance.GetCellWorldPosition((Vector3Int)targetCell);
            ILDotween.To(() => sourcePosition,
                (value) =>
                {
                    sourcePosition = value;
                    TheWarMapController.Instance.MoveCameraToPosition(value, false);
                }, position, 1f);
        }

        public static void MoveCameraToSpawn()
        {
            var spawnPos = GameDocument.Instance.TheWarManager.Environment.SelfInfo.SpawnPos;
            MoveCameraToCellSmooth(spawnPos);
        }
    }
}
