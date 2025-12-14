using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class HadesWorshipConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 供奉消耗  </summary>
        public List<int> consume;
        /// <summary> 供奉返还(以消耗的类型和ID为奖励）  </summary>
        public List<List<int>> returnrewards;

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
