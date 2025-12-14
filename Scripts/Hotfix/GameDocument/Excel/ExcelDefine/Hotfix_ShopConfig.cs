using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShopConfig : HotfixConfigBase
    {
        /// <summary> 商店ID * </summary>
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

        /// <summary> 商店名字  </summary>
        private bool isInit_shopname;
        private int _shopname;
        public int shopname
        {
            get
            {
                if (!isInit_shopname) { isInit_shopname = true; _shopname = GetInt("shopname"); }
                return _shopname;
            }
        }

        /// <summary> 商店分组  </summary>
        private bool isInit_groupid;
        private List<int> _groupid;
        public List<int> groupid
        {
            get
            {
                if (!isInit_groupid) { isInit_groupid = true; _groupid = GetIntList("groupid"); }
                return _groupid;
            }
        }

        /// <summary> 商店介绍  </summary>
        private bool isInit_shopdesc;
        private int _shopdesc;
        public int shopdesc
        {
            get
            {
                if (!isInit_shopdesc) { isInit_shopdesc = true; _shopdesc = GetInt("shopdesc"); }
                return _shopdesc;
            }
        }

        /// <summary> 商店顺序  </summary>
        private bool isInit_shoporder;
        private int _shoporder;
        public int shoporder
        {
            get
            {
                if (!isInit_shoporder) { isInit_shoporder = true; _shoporder = GetInt("shoporder"); }
                return _shoporder;
            }
        }

        /// <summary> 商品来源  </summary>
        private bool isInit_shopresources;
        private int _shopresources;
        public int shopresources
        {
            get
            {
                if (!isInit_shopresources) { isInit_shopresources = true; _shopresources = GetInt("shopresources"); }
                return _shopresources;
            }
        }

        /// <summary> 自动刷新  </summary>
        private bool isInit_autorefresh;
        private int _autorefresh;
        public int autorefresh
        {
            get
            {
                if (!isInit_autorefresh) { isInit_autorefresh = true; _autorefresh = GetInt("autorefresh"); }
                return _autorefresh;
            }
        }

        /// <summary> 手动刷新  </summary>
        private bool isInit_manualrefresh;
        private int _manualrefresh;
        public int manualrefresh
        {
            get
            {
                if (!isInit_manualrefresh) { isInit_manualrefresh = true; _manualrefresh = GetInt("manualrefresh"); }
                return _manualrefresh;
            }
        }

        /// <summary> 手动刷新每日次数  </summary>
        private bool isInit_refhcountevyday;
        private int _refhcountevyday;
        public int refhcountevyday
        {
            get
            {
                if (!isInit_refhcountevyday) { isInit_refhcountevyday = true; _refhcountevyday = GetInt("refhcountevyday"); }
                return _refhcountevyday;
            }
        }

        /// <summary> 展示资源  </summary>
        private bool isInit_showres;
        private List<List<int>> _showres;
        public List<List<int>> showres
        {
            get
            {
                if (!isInit_showres) { isInit_showres = true; _showres = GetIntList2("showres"); }
                return _showres;
            }
        }

        /// <summary> 免费领取商品Id  </summary>
        private bool isInit_freegetids;
        private List<int> _freegetids;
        public List<int> freegetids
        {
            get
            {
                if (!isInit_freegetids) { isInit_freegetids = true; _freegetids = GetIntList("freegetids"); }
                return _freegetids;
            }
        }

        /// <summary> 商店等级区间  </summary>
        private bool isInit_lvlrange;
        private List<List<int>> _lvlrange;
        public List<List<int>> lvlrange
        {
            get
            {
                if (!isInit_lvlrange) { isInit_lvlrange = true; _lvlrange = GetIntList2("lvlrange"); }
                return _lvlrange;
            }
        }

        /// <summary> 提示  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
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
