using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightMakeStar : ConfigBase
    {
        /// <summary> 副本id * </summary>
        public int id;
        /// <summary> 评星条件  </summary>
        public List<int> starcondition;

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
