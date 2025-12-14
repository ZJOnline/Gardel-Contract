using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ActivityBossGrowth : ConfigBase
    {
        /// <summary> buff层数 * </summary>
        public int id;
        /// <summary> 当前层增加属性  </summary>
        public List<List<float>> addattribute;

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
