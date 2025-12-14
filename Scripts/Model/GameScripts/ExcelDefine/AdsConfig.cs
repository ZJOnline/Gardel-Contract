using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class AdsConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 普通广告奖励(RewardConfig表ID)  </summary>
        public int freeadsgiftreward;
        /// <summary> 转盘奖品列表(RewardConfig表ID)  </summary>
        public int wheelbonuslist;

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
