using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CpTeamRewardCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 分数  </summary>
        public int needscore;
        /// <summary> 固定奖励  </summary>
        public List<List<int>> rewards;
        /// <summary> 道场等级  </summary>
        public int scenceid;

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
