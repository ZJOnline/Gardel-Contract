using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RechargeProduct : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 苹果后台配置的产品Id  </summary>
        public string iosproductid;
        /// <summary> 谷歌后台配置的产品Id  </summary>
        public string googleproductid;
        /// <summary> 环游者渠道的的产品Id  </summary>
        public string hyzproductid;
        /// <summary> 微信支付宝金额  </summary>
        public int rmb;
        /// <summary> 充值积分(累充进度,首充,充值活动)  </summary>
        public int rechargescore;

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
