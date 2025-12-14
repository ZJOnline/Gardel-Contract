using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PatrolBuffDetail : ConfigBase
    {
        /// <summary> 对应战斗buffConfig * </summary>
        public int buffid;
        /// <summary> 己方/敌方效果  </summary>
        public int buffcamp;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "buffid":
					return buffid;
				default:
					return null;
			}
		}
    }
}
