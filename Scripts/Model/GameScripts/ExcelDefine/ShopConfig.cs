using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShopConfig : ConfigBase
    {
        /// <summary> 商店ID * </summary>
        public int id;
        /// <summary> 商店名字  </summary>
        public int shopname;
        /// <summary> 商店分组  </summary>
        public List<int> groupid;
        /// <summary> 商店介绍  </summary>
        public int shopdesc;
        /// <summary> 商店顺序  </summary>
        public int shoporder;
        /// <summary> 商品来源  </summary>
        public int shopresources;
        /// <summary> 自动刷新  </summary>
        public int autorefresh;
        /// <summary> 手动刷新  </summary>
        public int manualrefresh;
        /// <summary> 手动刷新每日次数  </summary>
        public int refhcountevyday;
        /// <summary> 展示资源  </summary>
        public List<List<int>> showres;
        /// <summary> 免费领取商品Id  </summary>
        public List<int> freegetids;
        /// <summary> 商店等级区间  </summary>
        public List<List<int>> lvlrange;
        /// <summary> 提示  </summary>
        public int tip;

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
