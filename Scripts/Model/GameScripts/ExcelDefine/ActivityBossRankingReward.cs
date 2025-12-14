using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ActivityBossRankingReward : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 奖励起始排名  </summary>
        public int startranking;
        /// <summary> 奖励结束排名  </summary>
        public int endranking;
        /// <summary> 日结算奖励  </summary>
        public int dailyrewards;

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
