using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaLvTask : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 任务描述  </summary>
        public int desc;
        /// <summary>                         </summary>
        public int type;
        /// <summary> 奖励  </summary>
        public List<List<int>> reward;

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
