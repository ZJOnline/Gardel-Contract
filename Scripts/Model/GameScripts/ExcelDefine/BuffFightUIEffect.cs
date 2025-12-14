using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuffFightUIEffect : ConfigBase
    {
        /// <summary> BuffId * </summary>
        public int id;
        /// <summary> UI特效名  </summary>
        public string effect;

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
