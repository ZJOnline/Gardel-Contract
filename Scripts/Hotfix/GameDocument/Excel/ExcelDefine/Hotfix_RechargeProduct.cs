using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RechargeProduct : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 苹果后台配置的产品Id  </summary>
        private bool isInit_iosproductid;
        private string _iosproductid;
        public string iosproductid
        {
            get
            {
                if (!isInit_iosproductid) { isInit_iosproductid = true; _iosproductid = GetString("iosproductid"); }
                return _iosproductid;
            }
        }

        /// <summary> 谷歌后台配置的产品Id  </summary>
        private bool isInit_googleproductid;
        private string _googleproductid;
        public string googleproductid
        {
            get
            {
                if (!isInit_googleproductid) { isInit_googleproductid = true; _googleproductid = GetString("googleproductid"); }
                return _googleproductid;
            }
        }

        /// <summary> 环游者渠道的的产品Id  </summary>
        private bool isInit_hyzproductid;
        private string _hyzproductid;
        public string hyzproductid
        {
            get
            {
                if (!isInit_hyzproductid) { isInit_hyzproductid = true; _hyzproductid = GetString("hyzproductid"); }
                return _hyzproductid;
            }
        }

        /// <summary> 微信支付宝金额  </summary>
        private bool isInit_rmb;
        private int _rmb;
        public int rmb
        {
            get
            {
                if (!isInit_rmb) { isInit_rmb = true; _rmb = GetInt("rmb"); }
                return _rmb;
            }
        }

        /// <summary> 充值积分(累充进度,首充,充值活动)  </summary>
        private bool isInit_rechargescore;
        private int _rechargescore;
        public int rechargescore
        {
            get
            {
                if (!isInit_rechargescore) { isInit_rechargescore = true; _rechargescore = GetInt("rechargescore"); }
                return _rechargescore;
            }
        }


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
