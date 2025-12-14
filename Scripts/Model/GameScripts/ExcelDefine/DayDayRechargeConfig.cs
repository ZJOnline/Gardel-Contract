using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DayDayRechargeConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 每日免费奖励(rewardId)  </summary>
        public List<int> freereward;
        /// <summary> 充值奖励(rewardId，豪华大奖放最后)  </summary>
        public List<int> rechargereward;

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
