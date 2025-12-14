using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistTimeLimitMission : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 每日开始时间  </summary>
        public int startmin;
        /// <summary> 每日结束时间  </summary>
        public int endmin;
        /// <summary> 任务列表  </summary>
        public List<int> missionlist;
        /// <summary> 活动名称  </summary>
        public int activityname;
        /// <summary> 活动描述  </summary>
        public int activitydes;
        /// <summary> 活动展示奖励  </summary>
        public int displayrewards;
        /// <summary> 活动类型  </summary>
        public int activitytype;
        /// <summary> 对应迷雾森林开放层数  </summary>
        public List<int> openlevel;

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
