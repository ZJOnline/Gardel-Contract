using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PopupMission : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 任务类型  </summary>
        public int missiontype;
        /// <summary> productId  </summary>
        public int productid;
        /// <summary> 超值返利(显示)  </summary>
        public int rabate;
        /// <summary> 购买奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 限购次数  </summary>
        public int limitbuy;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 价格  </summary>
        public int price;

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
