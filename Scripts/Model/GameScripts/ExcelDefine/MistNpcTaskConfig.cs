using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistNpcTaskConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 任务目标  </summary>
        public int targetcount;
        /// <summary> 任务完成奖励  </summary>
        public List<List<int>> finishrewrad;
        /// <summary> 任务描述  </summary>
        public int desc;
        /// <summary> 任务目标描述  </summary>
        public int targetdesc;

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
