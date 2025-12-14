using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaHonor : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 大类  </summary>
        public int bigtype;
        /// <summary> 参数  </summary>
        public int parm;
        /// <summary> 奖励  </summary>
        public List<List<int>> award;
        /// <summary> 任务系统里的任务类型  </summary>
        public int missiontype;
        /// <summary> 详情  </summary>
        public int desc;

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
