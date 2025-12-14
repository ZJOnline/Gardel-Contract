using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Recharge : HotfixConfigBase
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

        /// <summary> 充值金额  </summary>
        private bool isInit_rechargeamount2;
        private int _rechargeamount2;
        public int rechargeamount2
        {
            get
            {
                if (!isInit_rechargeamount2) { isInit_rechargeamount2 = true; _rechargeamount2 = GetInt("rechargeamount2"); }
                return _rechargeamount2;
            }
        }

        /// <summary> 充值金额  </summary>
        private bool isInit_rechargeamount;
        private int _rechargeamount;
        public int rechargeamount
        {
            get
            {
                if (!isInit_rechargeamount) { isInit_rechargeamount = true; _rechargeamount = GetInt("rechargeamount"); }
                return _rechargeamount;
            }
        }

        /// <summary> 钻石数量  </summary>
        private bool isInit_numberofdiamonds;
        private int _numberofdiamonds;
        public int numberofdiamonds
        {
            get
            {
                if (!isInit_numberofdiamonds) { isInit_numberofdiamonds = true; _numberofdiamonds = GetInt("numberofdiamonds"); }
                return _numberofdiamonds;
            }
        }

        /// <summary> 获得VIP经验  </summary>
        private bool isInit_givevipexp;
        private int _givevipexp;
        public int givevipexp
        {
            get
            {
                if (!isInit_givevipexp) { isInit_givevipexp = true; _givevipexp = GetInt("givevipexp"); }
                return _givevipexp;
            }
        }

        /// <summary> 资源名称  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> RechargeProduct表产品Id  </summary>
        private bool isInit_productid;
        private int _productid;
        public int productid
        {
            get
            {
                if (!isInit_productid) { isInit_productid = true; _productid = GetInt("productid"); }
                return _productid;
            }
        }

        /// <summary> 赠送钻石  </summary>
        private bool isInit_giftdiamonds;
        private int _giftdiamonds;
        public int giftdiamonds
        {
            get
            {
                if (!isInit_giftdiamonds) { isInit_giftdiamonds = true; _giftdiamonds = GetInt("giftdiamonds"); }
                return _giftdiamonds;
            }
        }

        /// <summary> 是否推荐  </summary>
        private bool isInit_recommend;
        private bool _recommend;
        public bool recommend
        {
            get
            {
                if (!isInit_recommend) { isInit_recommend = true; _recommend = GetBool("recommend"); }
                return _recommend;
            }
        }

        /// <summary> 是否限购  </summary>
        private bool isInit_purchaselimit;
        private bool _purchaselimit;
        public bool purchaselimit
        {
            get
            {
                if (!isInit_purchaselimit) { isInit_purchaselimit = true; _purchaselimit = GetBool("purchaselimit"); }
                return _purchaselimit;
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
