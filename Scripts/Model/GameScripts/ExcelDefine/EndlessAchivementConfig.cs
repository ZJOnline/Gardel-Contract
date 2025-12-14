using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class EndlessAchivementConfig : ConfigBase
    {
        /// <summary> 阶段ID * </summary>
        public int stepid;
        /// <summary> 起始层数  </summary>
        public int startlayer;
        /// <summary> 阶段差  </summary>
        public int layergap;
        /// <summary> 节点奖励  </summary>
        public List<int> rewardlist;
        /// <summary> 最终节点关联神器ID  </summary>
        public int artifactid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "stepid":
					return stepid;
				default:
					return null;
			}
		}
    }
}
