using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetClassConfig : ConfigBase
    {
        /// <summary> 职业序号 * </summary>
        public int petclass;
        /// <summary> 图标名  </summary>
        public string icon;
        /// <summary> 名字id  </summary>
        public int name;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "petclass":
					return petclass;
				default:
					return null;
			}
		}
    }
}
