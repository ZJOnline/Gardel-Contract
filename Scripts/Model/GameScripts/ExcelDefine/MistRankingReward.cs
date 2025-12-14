using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistRankingReward : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 排名类型  </summary>
        public int type;
        /// <summary> 奖励名次  </summary>
        public List<int> rewardrank;
        /// <summary> 奖励id  </summary>
        public int rewardid;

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
