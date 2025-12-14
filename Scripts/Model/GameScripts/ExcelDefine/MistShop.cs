using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistShop : ConfigBase
    {
        /// <summary> 商店id * </summary>
        public int id;
        /// <summary> 商店名称  </summary>
        public int name;
        /// <summary> 商品列表  </summary>
        public List<List<int>> goodslist;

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
