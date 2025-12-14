using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class WishWellConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 开始时间(第几天)  </summary>
        public int startday;
        /// <summary> 领取时间(第几天)  </summary>
        public int claimday;
        /// <summary> 可选奖励(RewardId)  </summary>
        public int rewardoptions;
        /// <summary> 补领价格  </summary>
        public List<int> makeupprice;
        /// <summary> 补签价格  </summary>
        public List<int> replenishsignprice;
        /// <summary> 愿望描述  </summary>
        public int describ;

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
