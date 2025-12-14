using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistTimeLimitActivity : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 开始时间  </summary>
        public string starttime;
        /// <summary> 结束时间  </summary>
        public string endtime;
        /// <summary> 活动名称  </summary>
        public int activityname;
        /// <summary> 活动描述  </summary>
        public int activitydes;
        /// <summary> 活动类型  </summary>
        public int activitytype;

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
