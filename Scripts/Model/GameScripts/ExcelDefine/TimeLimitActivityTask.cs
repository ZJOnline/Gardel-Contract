using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TimeLimitActivityTask : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 任务类型  </summary>
        public int missiontype;
        /// <summary> 任务目标次数  </summary>
        public int targetcount;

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
