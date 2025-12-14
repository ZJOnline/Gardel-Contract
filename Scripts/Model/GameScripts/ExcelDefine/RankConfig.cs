using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RankConfig : ConfigBase
    {
        /// <summary> rankId(排行榜排序依据proto) * </summary>
        public int rankid;
        /// <summary> 排行榜类型(常时1,赛季2,其他3)  </summary>
        public int ranktype;
        /// <summary> 排行榜奖励表ID (分段奖励)  </summary>
        public List<int> rankreward_range;
        /// <summary> 排行榜奖励表ID (目标奖励)  </summary>
        public List<int> rankreward_target;
        /// <summary> 排行榜刷新时间间隔(秒)  </summary>
        public int rankrefreshtime;
        /// <summary> 排行榜名称  </summary>
        public int rankname;
        /// <summary> 排行榜分数表头，没有冒号  </summary>
        public int tableheadtext;
        /// <summary> 排行榜榜首和外部显示，有冒号  </summary>
        public int scoredes_prefix;
        /// <summary> 赛季排行榜赛季分组 0:无分组 1:迷雾森林 2:异界战场3:荣耀之路  </summary>
        public int seasongroup;
        /// <summary> 指示排行榜是否用于显示宠物数据  </summary>
        public bool rankforpet;
        /// <summary> 排行榜入口UI背景图  </summary>
        public string bgres;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "rankid":
					return rankid;
				default:
					return null;
			}
		}
    }
}
