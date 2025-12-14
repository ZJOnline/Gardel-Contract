using ETHotfix;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class MistBattleInitInfo
    {
        public List<UnitMetadata> MistUnitList;
        public long LocalPlayerId;
        public int TeamId;
        public MistTeamInfo MyTeamInfo;
        public List<MistBriefTeamInfo> TeamListInfo;
        public int ShowBossTime;
        public int BossKeyState;
        public bool BossTimePaused;
        public int[] MistItemSlotInfo;
        public int MapId;
        public List<CellObject> CellInfo;
        public Vector2Int MapSize;
        public string TilemapPrefabName { get; internal set; }
        public List<Vector2Int> SafeRegion { get; internal set; }
        public bool VirtualServer { get; set; }
        public Dictionary<int, int> BoxCountData { get; set; }

        public MistBattleInitInfo(MistForestRoomInfo roomInfo, string localPlayerId)
        {
            MistUnitList = roomInfo.InitMetaData.ToList();
            long.TryParse(localPlayerId, out LocalPlayerId);
            MyTeamInfo = roomInfo.TeamInfo;
            if (roomInfo.BriefTeamList!=null)
            {
                TeamListInfo = roomInfo.BriefTeamList.ToList();
            }
            else
            {
                TeamListInfo = new List<MistBriefTeamInfo>();
            }
       
            ShowBossTime = roomInfo.ShowBossTime;
            BossKeyState = roomInfo.BossKeyState;
            BossTimePaused = roomInfo.WaitBossBattleStatePause;
            MapId = roomInfo.MapId;
            MistItemSlotInfo = new int[4];

            foreach (var itemInfo in roomInfo.MistForestItem)
            {
                MistItemSlotInfo[itemInfo.Index] = itemInfo.ItemCfgId;
            }

            var worldmapConfig = MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistWorldMapConfig>()["mapid"][roomInfo.MapId];
            var mapconfig = MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistMapConfig>()["mapid"][roomInfo.MapId];
            if (mapconfig == null) {
                Debug.LogError($"策划大大，MistMapConfig里未找到{roomInfo.MapId}的配置，请先添加并生成对应配置");
            }
            //生成格子数据
            CellInfo = mapconfig.mapblock.Select(cellConfig => CellObject.Parse(cellConfig)).ToList();
            CellInfo.AddRange(mapconfig.mapblock1.Select(cellConfig => CellObject.Parse(cellConfig)));
            CellInfo.AddRange(mapconfig.mapblock2.Select(cellConfig => CellObject.Parse(cellConfig)));
            //获取地图大小
            MapSize = new Vector2Int { x = worldmapConfig.mapsize[0], y = worldmapConfig.mapsize[1] };
            //读取瓦片地图资源名称
            TilemapPrefabName = worldmapConfig.maptileprefab;
            //读取安全区域
            SafeRegion = new List<Vector2Int>
            {
                 new Vector2Int(worldmapConfig.saferegion[0],worldmapConfig.saferegion[1]),
                 new Vector2Int(worldmapConfig.saferegion[2],worldmapConfig.saferegion[3])
            };

            //生成宝箱数量
            BoxCountData = new Dictionary<int, int>();
            if (roomInfo.BoxCountData != null)
            {
                for (int i = 0; i < roomInfo.BoxCountData.Quality.Count; i++)
                {
                    var boxId = roomInfo.BoxCountData.Quality[i];
                    var count = roomInfo.BoxCountData.Count[i];

                    BoxCountData[boxId] = count;
                }
            }
        }

    }
}
