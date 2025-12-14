using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Recharge : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 充值金额  </summary>
        public int rechargeamount2;
        /// <summary> 充值金额  </summary>
        public int rechargeamount;
        /// <summary> 钻石数量  </summary>
        public int numberofdiamonds;
        /// <summary> 获得VIP经验  </summary>
        public int givevipexp;
        /// <summary> 资源名称  </summary>
        public string icon;
        /// <summary> RechargeProduct表产品Id  </summary>
        public int productid;
        /// <summary> 赠送钻石  </summary>
        public int giftdiamonds;
        /// <summary> 是否推荐  </summary>
        public bool recommend;
        /// <summary> 是否限购  </summary>
        public bool purchaselimit;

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
