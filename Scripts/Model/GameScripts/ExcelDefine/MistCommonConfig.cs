using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistCommonConfig : ConfigBase
    {
        /// <summary> 层数 * </summary>
        public int mistlevel;
        /// <summary> 玩家等级区间  </summary>
        public List<int> entrancelevelsection;
        /// <summary> 修正等级  </summary>
        public int reviselevel;
        /// <summary> boss活动排名奖励  </summary>
        public List<List<int>> bossactivityrankreward;
        /// <summary> 点金台配置  </summary>
        public List<int> alchemylist;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mistlevel":
					return mistlevel;
				default:
					return null;
			}
		}
    }
}
