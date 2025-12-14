using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingShop : ConfigBase
    {
        /// <summary> 商品ID * </summary>
        public int id;
        /// <summary> 包含道具(Item.xlsx道具ID)  </summary>
        public int itemid;
        /// <summary> 价格(类型,数量)  </summary>
        public List<List<int>> price;
        /// <summary> 限购次数  </summary>
        public int limit;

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
