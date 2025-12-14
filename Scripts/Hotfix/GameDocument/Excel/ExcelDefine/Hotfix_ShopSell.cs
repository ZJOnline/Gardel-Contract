using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShopSell : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 商店ID  </summary>
        private bool isInit_shopid;
        private int _shopid;
        public int shopid
        {
            get
            {
                if (!isInit_shopid) { isInit_shopid = true; _shopid = GetInt("shopid"); }
                return _shopid;
            }
        }

        /// <summary> 商品品质  </summary>
        private bool isInit_rarity;
        private int _rarity;
        public int rarity
        {
            get
            {
                if (!isInit_rarity) { isInit_rarity = true; _rarity = GetInt("rarity"); }
                return _rarity;
            }
        }

        /// <summary> 商品名  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 商品  </summary>
        private bool isInit_cargo;
        private List<int> _cargo;
        public List<int> cargo
        {
            get
            {
                if (!isInit_cargo) { isInit_cargo = true; _cargo = GetIntList("cargo"); }
                return _cargo;
            }
        }

        /// <summary> 商品价格(现价)  </summary>
        private bool isInit_price;
        private List<int> _price;
        public List<int> price
        {
            get
            {
                if (!isInit_price) { isInit_price = true; _price = GetIntList("price"); }
                return _price;
            }
        }

        /// <summary> 商品展示原价  </summary>
        private bool isInit_originalprice;
        private List<int> _originalprice;
        public List<int> originalprice
        {
            get
            {
                if (!isInit_originalprice) { isInit_originalprice = true; _originalprice = GetIntList("originalprice"); }
                return _originalprice;
            }
        }

        /// <summary> 图标名  </summary>
        private bool isInit_iconname;
        private string _iconname;
        public string iconname
        {
            get
            {
                if (!isInit_iconname) { isInit_iconname = true; _iconname = GetString("iconname"); }
                return _iconname;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
            }
        }

        /// <summary> 购买上限  </summary>
        private bool isInit_buylimit;
        private int _buylimit;
        public int buylimit
        {
            get
            {
                if (!isInit_buylimit) { isInit_buylimit = true; _buylimit = GetInt("buylimit"); }
                return _buylimit;
            }
        }

        /// <summary> 附送VIP经验  </summary>
        private bool isInit_vipexp;
        private int _vipexp;
        public int vipexp
        {
            get
            {
                if (!isInit_vipexp) { isInit_vipexp = true; _vipexp = GetInt("vipexp"); }
                return _vipexp;
            }
        }

        /// <summary> 一次购买次数  </summary>
        private bool isInit_maxbuyonetime;
        private int _maxbuyonetime;
        public int maxbuyonetime
        {
            get
            {
                if (!isInit_maxbuyonetime) { isInit_maxbuyonetime = true; _maxbuyonetime = GetInt("maxbuyonetime"); }
                return _maxbuyonetime;
            }
        }

        /// <summary> 标签  </summary>
        private bool isInit_tag;
        private int _tag;
        public int tag
        {
            get
            {
                if (!isInit_tag) { isInit_tag = true; _tag = GetInt("tag"); }
                return _tag;
            }
        }

        /// <summary> 是否正在售卖中  </summary>
        private bool isInit_selling;
        private bool _selling;
        public bool selling
        {
            get
            {
                if (!isInit_selling) { isInit_selling = true; _selling = GetBool("selling"); }
                return _selling;
            }
        }

        /// <summary> 解锁条件  </summary>
        private bool isInit_unlockcondtion;
        private int _unlockcondtion;
        public int unlockcondtion
        {
            get
            {
                if (!isInit_unlockcondtion) { isInit_unlockcondtion = true; _unlockcondtion = GetInt("unlockcondtion"); }
                return _unlockcondtion;
            }
        }

        /// <summary> 未解锁提示  </summary>
        private bool isInit_locktip;
        private List<int> _locktip;
        public List<int> locktip
        {
            get
            {
                if (!isInit_locktip) { isInit_locktip = true; _locktip = GetIntList("locktip"); }
                return _locktip;
            }
        }

        /// <summary> 折扣类型  </summary>
        private bool isInit_discounttype;
        private int _discounttype;
        public int discounttype
        {
            get
            {
                if (!isInit_discounttype) { isInit_discounttype = true; _discounttype = GetInt("discounttype"); }
                return _discounttype;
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
