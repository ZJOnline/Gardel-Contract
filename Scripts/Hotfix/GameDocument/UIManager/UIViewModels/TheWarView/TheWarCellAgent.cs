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
    public class TheWarCellAgent
    {
        private UnityEngine.Vector2Int Pos;
        private List<Tilemap> m_tileMaps = new List<Tilemap>();
        private int m_staticTileMapCount;
        private OccTileView m_occController;
        public OccTileView OccController
        {
            get
            {
                if (m_occController == null && TheWarMapController.Instance != null)
                {
                    m_occController= GameDocument.Instance.TheWarManager.OccTileViewAgent.GetOccTileView();
                }
                return m_occController;
            }
        }
        private TheWarEnvironment m_env;
        private Vector3 m_controllerPos;

        public void Show()
        {
            EventManager.Regist(ETModel.EventId.OnRegionCellChanged, UpdateOccCellEffect);
        }
        public void Hide()
        {
            EventManager.UnRegist(ETModel.EventId.OnRegionCellChanged, UpdateOccCellEffect);
        }
        public void SetEnvironment(TheWarEnvironment env)
        {
            if (env == m_env) return;
            m_env = env;
        }
        /// <summary>
        /// 更新占地特效
        /// </summary>
        private void UpdateOccCellEffect()
        {
            if (TheWarMapController.Instance == null) return;
            if (m_tileMaps.Count + m_staticTileMapCount == 0)
            {
                RealseOccontrol();
                return;
            }

            var hostGroup = m_env.RegionSet.GetGroup(Pos);
            if (hostGroup == -1) RealseOccontrol();
            else
            {
                OccController.transform.position = m_controllerPos;
                if (m_env.GetLogicCell(Pos) is LogicCell_FootHold footHold)
                {
                    int state = 2;
                    if (footHold.OccupierPlayerId == m_env.PlayerInfoManager.SelfInfo.PlayerId) state = 0;
                    else if (hostGroup == m_env.PlayerInfoManager.SelfInfo.PlayerGroupId) state = 1;

                    OccTileView.HexDirectEnum flag = 0;
                    var nearCells = TheWarLogicCell.GetNearCellsWithOrder(Pos);
                    for (int i = 0; i < nearCells.Count; i++)
                    {
                        if (m_env.RegionSet.GetGroup(nearCells[i]) != hostGroup)//是否是同一个阵营
                            continue;
                        switch (i)
                        {
                            case 0: flag |= OccTileView.HexDirectEnum.UpLeft; break;
                            case 1: flag |= OccTileView.HexDirectEnum.UpRight; break;
                            case 2: flag |= OccTileView.HexDirectEnum.Right; break;
                            case 3: flag |= OccTileView.HexDirectEnum.DownRight; break;
                            case 4: flag |= OccTileView.HexDirectEnum.DownLeft; break;
                            case 5: flag |= OccTileView.HexDirectEnum.Left; break;
                        }
                    }

                    //var groupIndex = m_env.RegionSet.GetRegionIndexOfGroup(Pos);
                    OccController.SetEdge(flag, state);
                    if (state == 2) //敌方占领格子
                    {
                        string bgName = GameDocument.Instance.TheWarManager.GetGroupBg(hostGroup);
                        OccController.SetEnemyBg(bgName);
                    }
                }
            }
        }
        public void SetData(TheWarMapController controller, UnityEngine.Vector2Int pos)
        {
            //ClearData(controller);

            var cells = controller.GetCellInfo(pos);
            if (cells == null) return;


            m_controllerPos = controller.GetCellWorldPosition((UnityEngine.Vector3Int)pos);
            m_controllerPos.z = -99;

            m_staticTileMapCount = 0;
            for (int i = 0; i < cells.Count; i++)
            {
                var cellInfo = cells[i];
                if (!cellInfo.IsStatic)
                {
                    //WarTile tileObj = controller.CreateTileObject(cellInfo.Name);
                    var targetTilemap = controller.GetTilemapByIndex(cellInfo.TileMapIndex);
                    m_tileMaps.Add(targetTilemap);
                    //targetTilemap.SetTile((UnityEngine.Vector3Int)pos, tileObj);
                    //tileObj.HostTile = targetTilemap;
                    //tileObj.CurrentPos = (UnityEngine.Vector3Int)pos;
                }
                else
                {
                    m_staticTileMapCount++;
                }
            }
            if (!m_env.CheckIsSlaveCell(pos))
                m_env.GetLogicCell(pos)?.RefreshTile();
            Pos = pos;
            UpdateOccCellEffect();
        }

        /// <summary>
        /// 移除上一次SetData时在Tilemap上的绘制数据
        /// </summary>
        public void ClearData(TheWarMapController mapController)
        {
            var pos = (UnityEngine.Vector3Int)Pos;
            foreach (var tilemap in m_tileMaps)
            {
                if (tilemap == null || tilemap.gameObject == null) continue;

                var tile = tilemap.GetTile(pos) as WarTile;
                mapController.ReleaseTileObject(tile);
                //tilemap.SetTile(pos, null);
            }

            m_tileMaps.Clear();
            RealseOccontrol();
        }
        public void RealseOccontrol()
        {
            if (m_occController != null && m_occController.gameObject != null)
                GameDocument.Instance.TheWarManager.OccTileViewAgent.RealseOccTitle(m_occController);
            m_occController = null;
        }
    }
}
