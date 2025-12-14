using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetGemNameIconConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public string id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 图标  </summary>
        public string icon;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 通用宝石图标  </summary>
        public string universalicon;
        /// <summary> 通用宝石名字  </summary>
        public int universalname;
        /// <summary> 通用宝石描述  </summary>
        public int universaldesc;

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
