using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShopSell : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 商店ID  </summary>
        public int shopid;
        /// <summary> 商品品质  </summary>
        public int rarity;
        /// <summary> 商品名  </summary>
        public int name;
        /// <summary> 商品  </summary>
        public List<int> cargo;
        /// <summary> 商品价格(现价)  </summary>
        public List<int> price;
        /// <summary> 商品展示原价  </summary>
        public List<int> originalprice;
        /// <summary> 图标名  </summary>
        public string iconname;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 购买上限  </summary>
        public int buylimit;
        /// <summary> 附送VIP经验  </summary>
        public int vipexp;
        /// <summary> 一次购买次数  </summary>
        public int maxbuyonetime;
        /// <summary> 标签  </summary>
        public int tag;
        /// <summary> 是否正在售卖中  </summary>
        public bool selling;
        /// <summary> 解锁条件  </summary>
        public int unlockcondtion;
        /// <summary> 未解锁提示  </summary>
        public List<int> locktip;
        /// <summary> 折扣类型  </summary>
        public int discounttype;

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
