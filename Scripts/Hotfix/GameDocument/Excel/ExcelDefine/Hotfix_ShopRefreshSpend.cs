using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShopRefreshSpend : HotfixConfigBase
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

        /// <summary> 商店类型  </summary>
        private bool isInit_shoptype;
        private int _shoptype;
        public int shoptype
        {
            get
            {
                if (!isInit_shoptype) { isInit_shoptype = true; _shoptype = GetInt("shoptype"); }
                return _shoptype;
            }
        }

        /// <summary> 商店刷新次数  </summary>
        private bool isInit_refreshtimes;
        private int _refreshtimes;
        public int refreshtimes
        {
            get
            {
                if (!isInit_refreshtimes) { isInit_refreshtimes = true; _refreshtimes = GetInt("refreshtimes"); }
                return _refreshtimes;
            }
        }

        /// <summary> 刷新消耗  </summary>
        private bool isInit_spend;
        private List<int> _spend;
        public List<int> spend
        {
            get
            {
                if (!isInit_spend) { isInit_spend = true; _spend = GetIntList("spend"); }
                return _spend;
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
