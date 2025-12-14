using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ScratchLotteryParams : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 长度  </summary>
        public int length;
        /// <summary> 宽度  </summary>
        public int width;
        /// <summary> 刮奖消耗  </summary>
        public List<int> consume;
        /// <summary> 阶段性奖励  </summary>
        public List<List<int>> progressreward;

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
