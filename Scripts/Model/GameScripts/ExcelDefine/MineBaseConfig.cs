using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MineBaseConfig : ConfigBase
    {
        /// <summary> 类型 * </summary>
        public int type;
        /// <summary> 等级  </summary>
        public int quality;
        /// <summary> 品质  </summary>
        public int level;
        /// <summary> 所需开采时间(秒)  </summary>
        public int needexploittime;
        /// <summary> 战斗胜利减少开采时间(秒)  </summary>
        public int decexploittime;
        /// <summary> 占矿受限矿区奖励列表  </summary>
        public List<int> dailyminerewardlist;
        /// <summary> 占矿奖励经验  </summary>
        public List<List<int>> normalrewardlist;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "type":
					return type;
				default:
					return null;
			}
		}
    }
}
