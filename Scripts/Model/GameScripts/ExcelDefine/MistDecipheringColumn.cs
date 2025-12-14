using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistDecipheringColumn : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 点亮特效  </summary>
        public string lighteffect;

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
