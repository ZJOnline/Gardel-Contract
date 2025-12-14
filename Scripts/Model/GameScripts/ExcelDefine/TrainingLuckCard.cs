using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingLuckCard : ConfigBase
    {
        /// <summary> 类型 * </summary>
        public int id;
        /// <summary> 1次消耗  </summary>
        public List<int> cost1;
        /// <summary> 3次消耗  </summary>
        public List<int> cost3;
        /// <summary> 描述  </summary>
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
