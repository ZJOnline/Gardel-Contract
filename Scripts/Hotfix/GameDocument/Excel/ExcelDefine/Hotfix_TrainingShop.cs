using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingShop : HotfixConfigBase
    {
        /// <summary> 商品ID * </summary>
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

        /// <summary> 包含道具(Item.xlsx道具ID)  </summary>
        private bool isInit_itemid;
        private int _itemid;
        public int itemid
        {
            get
            {
                if (!isInit_itemid) { isInit_itemid = true; _itemid = GetInt("itemid"); }
                return _itemid;
            }
        }

        /// <summary> 价格(类型,数量)  </summary>
        private bool isInit_price;
        private List<List<int>> _price;
        public List<List<int>> price
        {
            get
            {
                if (!isInit_price) { isInit_price = true; _price = GetIntList2("price"); }
                return _price;
            }
        }

        /// <summary> 限购次数  </summary>
        private bool isInit_limit;
        private int _limit;
        public int limit
        {
            get
            {
                if (!isInit_limit) { isInit_limit = true; _limit = GetInt("limit"); }
                return _limit;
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
