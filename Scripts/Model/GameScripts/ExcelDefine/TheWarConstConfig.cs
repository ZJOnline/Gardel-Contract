using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarConstConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 活动预结算时间(分钟)  </summary>
        public int preendtime;
        /// <summary> 重新携带宠物冷却时间  </summary>
        public int rechargepettime;
        /// <summary> 收挂机资源冷却时间(分钟)  </summary>
        public int cooldown_of_claimafkreward;
        /// <summary> 野怪格子战斗星级恢复体力值  </summary>
        public List<List<int>> mosterfightstarrecoverenergy;
        /// <summary> 玩家格子战斗星级恢复体力值  </summary>
        public List<List<int>> playerfightstarrecoverenergy;
        /// <summary> 买活材料消耗(异界晶核)  </summary>
        public List<List<int>> buybackcost;
        /// <summary> 购买体力消耗  </summary>
        public List<List<int>> buystamiacost;
        /// <summary> 购买回复体力值  </summary>
        public int bustamiavalue;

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
