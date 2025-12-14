using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Basement : ConfigBase
    {
        /// <summary> 基地Id * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 形象id（PetSpineConfig)  </summary>
        public int spineid;
        /// <summary> 头像Id  </summary>
        public int headid;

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
