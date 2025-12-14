using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistShop : HotfixConfigBase
    {
        /// <summary> 商店id * </summary>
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

        /// <summary> 商店名称  </summary>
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

        /// <summary> 商品列表  </summary>
        private bool isInit_goodslist;
        private List<List<int>> _goodslist;
        public List<List<int>> goodslist
        {
            get
            {
                if (!isInit_goodslist) { isInit_goodslist = true; _goodslist = GetIntList2("goodslist"); }
                return _goodslist;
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
