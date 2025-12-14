using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaTaskAward : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 任务ID  </summary>
        public int missionid;
        /// <summary> 道场ID  </summary>
        public int sceneid;
        /// <summary> 进度  </summary>
        public int plan;
        /// <summary> 前端展示积分  </summary>
        public int show;
        /// <summary> 奖励  </summary>
        public List<List<int>> award;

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
