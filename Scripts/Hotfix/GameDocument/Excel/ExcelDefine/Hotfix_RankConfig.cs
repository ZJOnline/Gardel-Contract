using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RankConfig : HotfixConfigBase
    {
        /// <summary> rankId(排行榜排序依据proto) * </summary>
        private bool isInit_rankid;
        private int _rankid;
        public int rankid
        {
            get
            {
                if (!isInit_rankid) { isInit_rankid = true; _rankid = GetInt("rankid"); }
                return _rankid;
            }
        }

        /// <summary> 排行榜类型(常时1,赛季2,其他3)  </summary>
        private bool isInit_ranktype;
        private int _ranktype;
        public int ranktype
        {
            get
            {
                if (!isInit_ranktype) { isInit_ranktype = true; _ranktype = GetInt("ranktype"); }
                return _ranktype;
            }
        }

        /// <summary> 排行榜奖励表ID (分段奖励)  </summary>
        private bool isInit_rankreward_range;
        private List<int> _rankreward_range;
        public List<int> rankreward_range
        {
            get
            {
                if (!isInit_rankreward_range) { isInit_rankreward_range = true; _rankreward_range = GetIntList("rankreward_range"); }
                return _rankreward_range;
            }
        }

        /// <summary> 排行榜奖励表ID (目标奖励)  </summary>
        private bool isInit_rankreward_target;
        private List<int> _rankreward_target;
        public List<int> rankreward_target
        {
            get
            {
                if (!isInit_rankreward_target) { isInit_rankreward_target = true; _rankreward_target = GetIntList("rankreward_target"); }
                return _rankreward_target;
            }
        }

        /// <summary> 排行榜刷新时间间隔(秒)  </summary>
        private bool isInit_rankrefreshtime;
        private int _rankrefreshtime;
        public int rankrefreshtime
        {
            get
            {
                if (!isInit_rankrefreshtime) { isInit_rankrefreshtime = true; _rankrefreshtime = GetInt("rankrefreshtime"); }
                return _rankrefreshtime;
            }
        }

        /// <summary> 排行榜名称  </summary>
        private bool isInit_rankname;
        private int _rankname;
        public int rankname
        {
            get
            {
                if (!isInit_rankname) { isInit_rankname = true; _rankname = GetInt("rankname"); }
                return _rankname;
            }
        }

        /// <summary> 排行榜分数表头，没有冒号  </summary>
        private bool isInit_tableheadtext;
        private int _tableheadtext;
        public int tableheadtext
        {
            get
            {
                if (!isInit_tableheadtext) { isInit_tableheadtext = true; _tableheadtext = GetInt("tableheadtext"); }
                return _tableheadtext;
            }
        }

        /// <summary> 排行榜榜首和外部显示，有冒号  </summary>
        private bool isInit_scoredes_prefix;
        private int _scoredes_prefix;
        public int scoredes_prefix
        {
            get
            {
                if (!isInit_scoredes_prefix) { isInit_scoredes_prefix = true; _scoredes_prefix = GetInt("scoredes_prefix"); }
                return _scoredes_prefix;
            }
        }

        /// <summary> 赛季排行榜赛季分组 0:无分组 1:迷雾森林 2:异界战场3:荣耀之路  </summary>
        private bool isInit_seasongroup;
        private int _seasongroup;
        public int seasongroup
        {
            get
            {
                if (!isInit_seasongroup) { isInit_seasongroup = true; _seasongroup = GetInt("seasongroup"); }
                return _seasongroup;
            }
        }

        /// <summary> 指示排行榜是否用于显示宠物数据  </summary>
        private bool isInit_rankforpet;
        private bool _rankforpet;
        public bool rankforpet
        {
            get
            {
                if (!isInit_rankforpet) { isInit_rankforpet = true; _rankforpet = GetBool("rankforpet"); }
                return _rankforpet;
            }
        }

        /// <summary> 排行榜入口UI背景图  </summary>
        private bool isInit_bgres;
        private string _bgres;
        public string bgres
        {
            get
            {
                if (!isInit_bgres) { isInit_bgres = true; _bgres = GetString("bgres"); }
                return _bgres;
            }
        }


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
