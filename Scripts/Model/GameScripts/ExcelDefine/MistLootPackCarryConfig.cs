using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistLootPackCarryConfig : ConfigBase
    {
        /// <summary> ID * </summary>
        public int id;
        /// <summary> 奖励类型  </summary>
        public int rewardtype;
        /// <summary> 奖励id（item）  </summary>
        public int rewardid;
        /// <summary> 每日获得上限(精炼石填-1,读PlayerLevel表的值,无限制填0)  </summary>
        public List<List<int>> carrylimit;
        /// <summary> 点金所需点金石数量  </summary>
        public List<int> needalchemynum;
        /// <summary> 仅迷雾森林用  </summary>
        public bool onlyuseinmist;
        /// <summary> 掉落特效  </summary>
        public string droprewardeffect;
        /// <summary> 掉落图片  </summary>
        public string droprewardimg;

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
