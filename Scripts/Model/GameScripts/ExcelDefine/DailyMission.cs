using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DailyMission : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 任务描述  </summary>
        public int missiondesc;
        /// <summary> 描述2  </summary>
        public int desc2;
        /// <summary> 任务类型  </summary>
        public int missiontype;
        /// <summary> 任务目标次数  </summary>
        public int targetcount;
        /// <summary> 任务完成奖励  </summary>
        public List<List<int>> finishreward;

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
