using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistBusinessManReward : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 完成奖励  </summary>
        public List<List<int>> finishreward;
        /// <summary> 失败保底奖励  </summary>
        public List<List<int>> failedreward;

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
