using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    /// <summary> 迷雾森林地图上面的信息 </summary>
    public class MistWordMapInfoManager
    {
        Dictionary<int, MapInfo> mapInfoDic = new Dictionary<int, MapInfo>();
        public List<MapInfo> MapInfoList { get => mapInfoDic.Values.ToList(); }

        public void Init()
        {
            foreach (MistWordMapInfoConfig conf in GameDocument.Instance.ExcelLoader.GetExcelData<MistWordMapInfoConfig>())
            {
                MapInfo info = new MapInfo(conf);
                mapInfoDic.Add(conf.mapid, info);
            }
        }

        public MapInfo GetMapInfo(int mapId)
        {
            mapInfoDic.TryGetValue(mapId, out MapInfo mapInfo);
            return mapInfo;
        }

        public MapInfo GetEnterMapInfo()
        {
            var mapInfo = GetMapInfo(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId);
            if (mapInfo != null)
            {
                return mapInfo;
            }
            return null;
        }
    }

    public class MapInfo
    {
        public string Res { get { return m_conf != null ? m_conf.res : string.Empty; } }
        public int MapId { get { return m_conf != null ? m_conf.mapid : 0; } }
        public int Name { get { return m_WorldMapconf != null ? m_WorldMapconf.mapname : 0; } }

        private MistWordMapInfoConfig m_conf;
        private MistWorldMapConfig m_WorldMapconf;
        public List<InfoMission> MapUnLockMissions { get; private set; } = new List<InfoMission>();
        public List<InfoMission> MapTargetMissions { get; private set; } = new List<InfoMission>();

        public List<List<int>> ShowReward { get { return m_conf != null ? m_conf.showreward : new List<List<int>>(); } }
        public List<List<int>> Sweepconsume { get { return m_conf != null ? m_conf.sweepconsume : new List<List<int>>(); } }

        public MapInfo(MistWordMapInfoConfig infoConfig)
        {
            if (infoConfig != null)
            {
                m_WorldMapconf = GameDocument.Instance.ExcelLoader.GetExcelData<MistWorldMapConfig>()["mapid"][infoConfig.mapid];
                m_conf = infoConfig;

                foreach (var item in m_conf.unlockcondition)
                {
                    var missionConf = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][item];
                    if (missionConf == null) continue;
                    MapUnLockMissions.Add(new InfoMission(missionConf));
                }

                foreach (var item in m_conf.targetmission)
                {
                    var missionConf = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][item];
                    if (missionConf == null) continue;
                    MapTargetMissions.Add(new InfoMission(missionConf));
                }
            }
        }

        public void TargetUpate(RepeatedField<TargetMission> repeated)
        {
            foreach (var item in repeated)
            {
                var mission = MapTargetMissions.FirstOrDefault(s => s.MisisonId == item.CfgId);
                if (mission != null)
                {
                    mission.Updata(item.Status, item.Progress);
                }
            }
        }
    }


    public class InfoMission
    {
        public int MisisonId => m_conf.id;
        protected int m_step;
        public int Step
        {
            get
            {
                if (m_step >= MaxStep) return MaxStep;
                else
                    return m_step;
            }
        }
        public int MaxStep => m_conf.targetcount;
        public int Describ => m_conf.missiondesc;
        public bool IsFinished { get; }
        public List<RewardView> RewardList { get; } = new List<RewardView>();

        protected Mission m_conf;

        public MissionStatusEnum MissionStatus;
        public TargetTypeEnum MissionTargetType { get; private set; }
        public InfoMission(Mission missionConf)
        {
            m_conf = missionConf;
            MissionTargetType = (TargetTypeEnum)missionConf.missiontype;
            foreach (var rewardData in m_conf.finishreward)
            {
                RewardList.Add(new RewardView(rewardData));
            }
            MissionStatus = MissionStatusEnum.MseUnFinished;
        }
        public void Updata(MissionStatusEnum statusEnum, int setp)
        {
            m_step = setp;
            MissionStatus = statusEnum;
        }
    }
}

