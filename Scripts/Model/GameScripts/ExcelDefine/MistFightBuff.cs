using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistFightBuff : ConfigBase
    {
        /// <summary> BuffId * </summary>
        public int id;
        /// <summary> 特效名  </summary>
        public string effectname;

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
