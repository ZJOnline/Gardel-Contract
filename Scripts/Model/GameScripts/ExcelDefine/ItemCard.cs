using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ItemCard : ConfigBase
    {
        /// <summary> 礼包ID * </summary>
        public int id;
        /// <summary> 购买品项Id  </summary>
        public int rechargeproductid;
        /// <summary> 购买奖励  </summary>
        public int buyreward;
        /// <summary> 奖励  </summary>
        public int reward;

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
