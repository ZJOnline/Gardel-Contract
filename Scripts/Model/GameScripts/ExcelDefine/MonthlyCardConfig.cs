using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MonthlyCardConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 立即获得的奖励  </summary>
        public List<List<int>> instantrewards;
        /// <summary> 每日获得奖励  </summary>
        public List<List<int>> everydayrewards;
        /// <summary> 总计获得魔石奖励  </summary>
        public int sumrewards;
        /// <summary> 价格魔晶  </summary>
        public List<int> price;
        /// <summary> 购买品项Id  </summary>
        public int rechargeproductid;
        /// <summary> 物品名称  </summary>
        public int name;
        /// <summary> 物品品质  </summary>
        public int quality;
        /// <summary> 资源名称  </summary>
        public string icon;
        /// <summary> 道具提示  </summary>
        public int tips;
        /// <summary> 物品描述  </summary>
        public int desc_tips;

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
