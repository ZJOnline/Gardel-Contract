using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetMissionDescription : ConfigBase
    {
        /// <summary> 委托描述ID * </summary>
        public int id;
        /// <summary> 委托描述内容  </summary>
        public int stringsourceid;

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
