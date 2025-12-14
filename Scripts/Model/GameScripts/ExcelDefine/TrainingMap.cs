using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingMap : ConfigBase
    {
        /// <summary> 地图编号 * </summary>
        public int mapid;
        /// <summary> 解锁条件主线关卡  </summary>
        public int unlock;
        /// <summary> 解锁时长(分钟数)  </summary>
        public int opentime;
        /// <summary> 排行榜上榜星数  </summary>
        public int star;
        /// <summary> 排行榜奖励(RankRewardRangeConfig表的ID)  </summary>
        public List<int> rankaward;
        /// <summary> 积分任务列表  </summary>
        public List<int> scoretasklist;
        /// <summary> 评分  </summary>
        public List<int> reportcard;
        /// <summary> 评级字母  </summary>
        public string reportchars;
        /// <summary> 上榜玩家超越数据  </summary>
        public List<List<int>> rankplayerbeyonddata;
        /// <summary> 未上榜玩家一二阶段超越数据  </summary>
        public List<int> unrankplayerbeyonddata1;
        /// <summary> 未上榜已完成二阶段玩家  </summary>
        public List<int> unrankplayerbeyonddata2;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapid":
					return mapid;
				default:
					return null;
			}
		}
    }
}
