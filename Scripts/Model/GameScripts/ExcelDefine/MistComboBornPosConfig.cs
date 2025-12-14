using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistComboBornPosConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 中心点坐标  </summary>
        public List<int> centerpos;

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
