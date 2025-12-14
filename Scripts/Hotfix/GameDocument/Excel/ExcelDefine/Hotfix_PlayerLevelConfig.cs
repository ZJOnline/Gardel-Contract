using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PlayerLevelConfig : HotfixConfigBase
    {
        /// <summary> 等级 * </summary>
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

        /// <summary> 经验  </summary>
        private bool isInit_experience;
        private int _experience;
        public int experience
        {
            get
            {
                if (!isInit_experience) { isInit_experience = true; _experience = GetInt("experience"); }
                return _experience;
            }
        }

        /// <summary> 迷雾森林每日奖励道具限制数量  </summary>
        private bool isInit_mistdailyrewardlimit;
        private List<List<int>> _mistdailyrewardlimit;
        public List<List<int>> mistdailyrewardlimit
        {
            get
            {
                if (!isInit_mistdailyrewardlimit) { isInit_mistdailyrewardlimit = true; _mistdailyrewardlimit = GetIntList2("mistdailyrewardlimit"); }
                return _mistdailyrewardlimit;
            }
        }

        /// <summary> 迷雾森林每次Pve战斗奖励道具id  </summary>
        private bool isInit_mistbattlerewarditemid;
        private int _mistbattlerewarditemid;
        public int mistbattlerewarditemid
        {
            get
            {
                if (!isInit_mistbattlerewarditemid) { isInit_mistbattlerewarditemid = true; _mistbattlerewarditemid = GetInt("mistbattlerewarditemid"); }
                return _mistbattlerewarditemid;
            }
        }

        /// <summary> 巅峰之路竞猜消耗  </summary>
        private bool isInit_gloryroadquizconsume;
        private List<int> _gloryroadquizconsume;
        public List<int> gloryroadquizconsume
        {
            get
            {
                if (!isInit_gloryroadquizconsume) { isInit_gloryroadquizconsume = true; _gloryroadquizconsume = GetIntList("gloryroadquizconsume"); }
                return _gloryroadquizconsume;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "level":
					return level;
				default:
					return null;
			}
		}
    }
}
