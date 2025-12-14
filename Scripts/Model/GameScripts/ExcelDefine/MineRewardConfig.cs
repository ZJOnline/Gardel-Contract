using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MineRewardConfig : ConfigBase
    {
        /// <summary> 矿奖励类型 * </summary>
        public int minerewardtype;
        /// <summary> 奖励类型  </summary>
        public int rewartype;
        /// <summary> 奖励id  </summary>
        public int rewardid;
        /// <summary> 每日上限  </summary>
        public int dailyrrewarlimit;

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
