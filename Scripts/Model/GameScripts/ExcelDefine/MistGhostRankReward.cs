using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistGhostRankReward : ConfigBase
    {
        /// <summary> 名次 * </summary>
        public int rank;
        /// <summary> 奖励id  </summary>
        public int rewardid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "rank":
					return rank;
				default:
					return null;
			}
		}
    }
}
