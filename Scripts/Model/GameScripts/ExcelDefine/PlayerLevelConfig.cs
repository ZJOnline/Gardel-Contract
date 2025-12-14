using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PlayerLevelConfig : ConfigBase
    {
        /// <summary> 等级 * </summary>
        public int level;
        /// <summary> 经验  </summary>
        public int experience;
        /// <summary> 迷雾森林每日奖励道具限制数量  </summary>
        public List<List<int>> mistdailyrewardlimit;
        /// <summary> 迷雾森林每次Pve战斗奖励道具id  </summary>
        public int mistbattlerewarditemid;
        /// <summary> 巅峰之路竞猜消耗  </summary>
        public List<int> gloryroadquizconsume;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "level":
					return level;
				default:
					return null;
			}
		}
    }
}
