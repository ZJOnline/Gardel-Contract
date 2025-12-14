using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MineBaseConfig : HotfixConfigBase
    {
        /// <summary> 类型 * </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 等级  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 所需开采时间(秒)  </summary>
        private bool isInit_needexploittime;
        private int _needexploittime;
        public int needexploittime
        {
            get
            {
                if (!isInit_needexploittime) { isInit_needexploittime = true; _needexploittime = GetInt("needexploittime"); }
                return _needexploittime;
            }
        }

        /// <summary> 战斗胜利减少开采时间(秒)  </summary>
        private bool isInit_decexploittime;
        private int _decexploittime;
        public int decexploittime
        {
            get
            {
                if (!isInit_decexploittime) { isInit_decexploittime = true; _decexploittime = GetInt("decexploittime"); }
                return _decexploittime;
            }
        }

        /// <summary> 占矿受限矿区奖励列表  </summary>
        private bool isInit_dailyminerewardlist;
        private List<int> _dailyminerewardlist;
        public List<int> dailyminerewardlist
        {
            get
            {
                if (!isInit_dailyminerewardlist) { isInit_dailyminerewardlist = true; _dailyminerewardlist = GetIntList("dailyminerewardlist"); }
                return _dailyminerewardlist;
            }
        }

        /// <summary> 占矿奖励经验  </summary>
        private bool isInit_normalrewardlist;
        private List<List<int>> _normalrewardlist;
        public List<List<int>> normalrewardlist
        {
            get
            {
                if (!isInit_normalrewardlist) { isInit_normalrewardlist = true; _normalrewardlist = GetIntList2("normalrewardlist"); }
                return _normalrewardlist;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "type":
					return type;
				default:
					return null;
			}
		}
    }
}
