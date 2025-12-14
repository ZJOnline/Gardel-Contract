using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RuneTreasure : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 钥匙价格  </summary>
        public List<int> keyprice;
        /// <summary> 每日任务  </summary>
        public List<int> dailymission;
        /// <summary> 单次抽奖消耗  </summary>
        public List<int> drawprice;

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
