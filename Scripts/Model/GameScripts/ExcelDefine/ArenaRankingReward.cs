using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArenaRankingReward : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 段位  </summary>
        public int danid;
        /// <summary> 奖励起始排名  </summary>
        public int startranking;
        /// <summary> 奖励结束排名  </summary>
        public int endranking;
        /// <summary> 日结算奖励  </summary>
        public int dailyrewards;
        /// <summary> 周结算奖励  </summary>
        public int weeklyrewards;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
