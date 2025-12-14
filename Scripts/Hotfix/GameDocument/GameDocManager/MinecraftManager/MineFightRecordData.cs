using ETHotfix.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    public class MineFightRecordData
    {
        private MineFightRecordInfo m_rawData;
        private MineBaseConfig m_config;
        private DateTime m_recordTime;

        /// <summary> 指示该记录是否仅作为时间标签 </summary>
        public bool IsTimeSplitData => m_rawData == null;
        /// <summary> 记录时间 </summary>
        public DateTime RecordTime =>
            IsTimeSplitData ? m_recordTime : CommonTools.TimestampToServerZoneDateTime(m_rawData.BattleTimeStamp);
        /// <summary> 指示玩家是否为赢方 </summary>
        public bool IsWinner => m_rawData.IsWinner;
        /// <summary> 目标头像资源ID </summary>
        public int AvatorId => m_rawData.TargetAvatar;
        /// <summary> 目标头像框资源ID </summary>
        public int AvatorBorderId => m_rawData.TargetAvatarBorder;
        /// <summary> 头像框排名数据 </summary>
        public int AvatarRankIndex => m_rawData.TargetAvatarBorderRank;
        /// <summary> 目标名称 </summary>
        public string Name => m_rawData.TargetName;
        /// <summary> 目标VIP等级 </summary>
        public int VipLvl => m_rawData.TargetVipLvl;
        /// <summary> 目标等级 </summary>
        public int Level => m_rawData.TargetLevel;
        /// <summary> 矿脉名称 </summary>
        public string MineName => MineObject.GetMineName(m_config, m_rawData.MineIdx);
        /// <summary> 战斗胜利减少开采时间(秒)  </summary>
        public int TimeBonus => m_config.decexploittime;
        /// <summary> 指示玩家是否是防守方 </summary>
        public bool IsDefense => m_rawData.IsProtectMine;
        /// <summary> 称号 </summary>
        public int PlayerTitle => m_rawData.TargetTitleId;

        public MineFightRecordData(MineFightRecordInfo rawData)
        {
            Parse(rawData);
        }
        public MineFightRecordData(DateTime RecordTime)
        {
            m_recordTime = RecordTime;
        }

        public void Parse(MineFightRecordInfo rawData)
        {
            m_rawData = rawData;
            m_config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][rawData.MineType];
        }
    }
}
