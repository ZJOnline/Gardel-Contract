using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShuraArenaConfig : ConfigBase
    {
        /// <summary> 层数 * </summary>
        public int id;
        /// <summary> 展示玩家人数  </summary>
        public int showsize;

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
