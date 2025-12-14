using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MineRewardConfig : HotfixConfigBase
    {
        /// <summary> 矿奖励类型 * </summary>
        private bool isInit_minerewardtype;
        private int _minerewardtype;
        public int minerewardtype
        {
            get
            {
                if (!isInit_minerewardtype) { isInit_minerewardtype = true; _minerewardtype = GetInt("minerewardtype"); }
                return _minerewardtype;
            }
        }

        /// <summary> 奖励类型  </summary>
        private bool isInit_rewartype;
        private int _rewartype;
        public int rewartype
        {
            get
            {
                if (!isInit_rewartype) { isInit_rewartype = true; _rewartype = GetInt("rewartype"); }
                return _rewartype;
            }
        }

        /// <summary> 奖励id  </summary>
        private bool isInit_rewardid;
        private int _rewardid;
        public int rewardid
        {
            get
            {
                if (!isInit_rewardid) { isInit_rewardid = true; _rewardid = GetInt("rewardid"); }
                return _rewardid;
            }
        }

        /// <summary> 每日上限  </summary>
        private bool isInit_dailyrrewarlimit;
        private int _dailyrrewarlimit;
        public int dailyrrewarlimit
        {
            get
            {
                if (!isInit_dailyrrewarlimit) { isInit_dailyrrewarlimit = true; _dailyrrewarlimit = GetInt("dailyrrewarlimit"); }
                return _dailyrrewarlimit;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "minerewardtype":
					return minerewardtype;
				default:
					return null;
			}
		}
    }
}
