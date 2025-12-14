using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistIntegralReward : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int index;
        /// <summary> 奖励达成积分  </summary>
        public int rewardintegral;
        /// <summary> 奖励id  </summary>
        public int rewardid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "index":
					return index;
				default:
					return null;
			}
		}
    }
}
