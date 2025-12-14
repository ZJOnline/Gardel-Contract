using ETHotfix.Proto;
using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public class TheWarRecordData
    {
        private WarGridRecordData m_rawData;
        private DateTime m_recordTime;

        /// <summary> 指示该记录是否仅作为时间标签 </summary>
        public bool IsTimeSplitData => m_rawData == null;
        /// <summary> 记录时间 </summary>
        public DateTime RecordTime =>
            IsTimeSplitData ? m_recordTime : CommonTools.TimestampToServerZoneDateTime(m_rawData.TimeStamp);
        /// <summary> 指示玩家是否为赢方 </summary>
        public bool IsWinner => m_rawData.OccupyGrid;
        public TheWarPlayerInfo TargetPlayerInfo => GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetPlayerInfo(TargetPlayerId);
        public long TargetPlayerId { get; private set; }
        /// <summary> 目标头像资源ID </summary>
        public int AvatorId => TargetPlayerInfo.Avatar;
        /// <summary> 目标头像框资源ID </summary>
        public int AvatorBorderId => TargetPlayerInfo.AvatarBorder;
        /// <summary> 头像框排名数据 </summary>
        public int AvatarRankIndex => TargetPlayerInfo.AvatarBorderRank;
        /// <summary> 目标名称 </summary>
        public string Name => TargetPlayerInfo.PlayerName;
        /// <summary> 目标VIP等级 </summary>
        public int VipLvl => TargetPlayerInfo.VIPLevel;
        /// <summary> 目标等级 </summary>
        public int Level => TargetPlayerInfo.PlayerLevel;
        /// <summary> 指示玩家是否是防守方 </summary>
        public bool IsDefense => !m_rawData.OccupyGrid;
        public bool HasTargetPlayer => TargetPlayerId != 0;
        public int CellName
        {
            get
            {
                var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(CellPos);
                return cell != null ? cell.TileNameLocal : default;
            }
        }
        public Vector2Int CellPos => new Vector2Int(m_rawData.Pos.X, m_rawData.Pos.Y);

        public TheWarRecordData(WarGridRecordData rawData)
        {
            Parse(rawData);
        }
        public TheWarRecordData(DateTime RecordTime)
        {
            m_recordTime = RecordTime;
        }

        public void Parse(WarGridRecordData rawData)
        {
            m_rawData = rawData;
            if (!rawData.TargetPlayerId.IsNullOrEmpty())
                TargetPlayerId = long.Parse(rawData.TargetPlayerId);
        }
    }
}
