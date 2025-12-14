using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShopRefreshSpend : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 商店类型  </summary>
        public int shoptype;
        /// <summary> 商店刷新次数  </summary>
        public int refreshtimes;
        /// <summary> 刷新消耗  </summary>
        public List<int> spend;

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
