using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingMap : HotfixConfigBase
    {
        /// <summary> 地图编号 * </summary>
        private bool isInit_mapid;
        private int _mapid;
        public int mapid
        {
            get
            {
                if (!isInit_mapid) { isInit_mapid = true; _mapid = GetInt("mapid"); }
                return _mapid;
            }
        }

        /// <summary> 解锁条件主线关卡  </summary>
        private bool isInit_unlock;
        private int _unlock;
        public int unlock
        {
            get
            {
                if (!isInit_unlock) { isInit_unlock = true; _unlock = GetInt("unlock"); }
                return _unlock;
            }
        }

        /// <summary> 解锁时长(分钟数)  </summary>
        private bool isInit_opentime;
        private int _opentime;
        public int opentime
        {
            get
            {
                if (!isInit_opentime) { isInit_opentime = true; _opentime = GetInt("opentime"); }
                return _opentime;
            }
        }

        /// <summary> 排行榜上榜星数  </summary>
        private bool isInit_star;
        private int _star;
        public int star
        {
            get
            {
                if (!isInit_star) { isInit_star = true; _star = GetInt("star"); }
                return _star;
            }
        }

        /// <summary> 排行榜奖励(RankRewardRangeConfig表的ID)  </summary>
        private bool isInit_rankaward;
        private List<int> _rankaward;
        public List<int> rankaward
        {
            get
            {
                if (!isInit_rankaward) { isInit_rankaward = true; _rankaward = GetIntList("rankaward"); }
                return _rankaward;
            }
        }

        /// <summary> 积分任务列表  </summary>
        private bool isInit_scoretasklist;
        private List<int> _scoretasklist;
        public List<int> scoretasklist
        {
            get
            {
                if (!isInit_scoretasklist) { isInit_scoretasklist = true; _scoretasklist = GetIntList("scoretasklist"); }
                return _scoretasklist;
            }
        }

        /// <summary> 评分  </summary>
        private bool isInit_reportcard;
        private List<int> _reportcard;
        public List<int> reportcard
        {
            get
            {
                if (!isInit_reportcard) { isInit_reportcard = true; _reportcard = GetIntList("reportcard"); }
                return _reportcard;
            }
        }

        /// <summary> 评级字母  </summary>
        private bool isInit_reportchars;
        private string _reportchars;
        public string reportchars
        {
            get
            {
                if (!isInit_reportchars) { isInit_reportchars = true; _reportchars = GetString("reportchars"); }
                return _reportchars;
            }
        }

        /// <summary> 上榜玩家超越数据  </summary>
        private bool isInit_rankplayerbeyonddata;
        private List<List<int>> _rankplayerbeyonddata;
        public List<List<int>> rankplayerbeyonddata
        {
            get
            {
                if (!isInit_rankplayerbeyonddata) { isInit_rankplayerbeyonddata = true; _rankplayerbeyonddata = GetIntList2("rankplayerbeyonddata"); }
                return _rankplayerbeyonddata;
            }
        }

        /// <summary> 未上榜玩家一二阶段超越数据  </summary>
        private bool isInit_unrankplayerbeyonddata1;
        private List<int> _unrankplayerbeyonddata1;
        public List<int> unrankplayerbeyonddata1
        {
            get
            {
                if (!isInit_unrankplayerbeyonddata1) { isInit_unrankplayerbeyonddata1 = true; _unrankplayerbeyonddata1 = GetIntList("unrankplayerbeyonddata1"); }
                return _unrankplayerbeyonddata1;
            }
        }

        /// <summary> 未上榜已完成二阶段玩家  </summary>
        private bool isInit_unrankplayerbeyonddata2;
        private List<int> _unrankplayerbeyonddata2;
        public List<int> unrankplayerbeyonddata2
        {
            get
            {
                if (!isInit_unrankplayerbeyonddata2) { isInit_unrankplayerbeyonddata2 = true; _unrankplayerbeyonddata2 = GetIntList("unrankplayerbeyonddata2"); }
                return _unrankplayerbeyonddata2;
            }
        }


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
