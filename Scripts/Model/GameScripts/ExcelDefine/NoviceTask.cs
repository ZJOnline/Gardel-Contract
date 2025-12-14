using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NoviceTask : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 开放领取  </summary>
        public int openday;
        /// <summary> 任务可完成期限  </summary>
        public int closeday;
        /// <summary> 展示结束时间  </summary>
        public int enddisplay;
        /// <summary> 任务名称  </summary>
        public int missionname;
        /// <summary> 任务描述  </summary>
        public int missiondesc;
        /// <summary> 任务类型  </summary>
        public int missiontype;
        /// <summary> 任务目标次数  </summary>
        public int targetcount;
        /// <summary> 任务完成奖励  </summary>
        public List<List<int>> finishreward;
        /// <summary> 任务完成积分奖励  </summary>
        public int pointreward;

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
