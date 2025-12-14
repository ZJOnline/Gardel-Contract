using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarTargetConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 任务描述  </summary>
        public int missiondesc;
        /// <summary> 任务类型  </summary>
        public int missiontype;
        /// <summary> 额外条件  </summary>
        public int addtion;
        /// <summary> 任务目标次数  </summary>
        public int targetcount;
        /// <summary> 任务完成普通奖励  </summary>
        public List<List<int>> finishnormalreward;
        /// <summary> 任务完成远征奖励  </summary>
        public List<List<int>> finishwarreward;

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
