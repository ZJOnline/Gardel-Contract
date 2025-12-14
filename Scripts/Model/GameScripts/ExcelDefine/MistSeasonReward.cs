using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistSeasonReward : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 奖励名次  </summary>
        public List<int> rewardrank;
        /// <summary> 全区奖励id  </summary>
        public int allzonerewardid;
        /// <summary> 全服奖励id  </summary>
        public int allserverrewardid;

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
