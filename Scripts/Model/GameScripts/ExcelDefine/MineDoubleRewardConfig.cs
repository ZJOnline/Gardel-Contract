using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MineDoubleRewardConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 奖励开启时间  </summary>
        public int startime;
        /// <summary> 奖励关闭时间  </summary>
        public int endtime;
        /// <summary> 额外奖励千分比  </summary>
        public int extrarewardrate;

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
