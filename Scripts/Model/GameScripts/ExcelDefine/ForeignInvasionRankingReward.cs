using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ForeignInvasionRankingReward : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 开始名次  </summary>
        public int startranking;
        /// <summary> 结束名次  </summary>
        public int endranking;
        /// <summary> 奖励  </summary>
        public List<List<int>> rewards;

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
