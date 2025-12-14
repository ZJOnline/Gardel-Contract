using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RewardConfig : ConfigBase
    {
        /// <summary> 奖励id * </summary>
        public int rewardid;
        /// <summary> 展示奖励  </summary>
        public List<List<int>> showreward;
        /// <summary> 随机奖励  </summary>
        public List<List<int>> randomreward;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "rewardid":
					return rewardid;
				default:
					return null;
			}
		}
    }
}
