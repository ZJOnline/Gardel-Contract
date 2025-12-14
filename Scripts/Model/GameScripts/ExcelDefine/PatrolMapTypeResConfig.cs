using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PatrolMapTypeResConfig : ConfigBase
    {
        /// <summary> 枚举类型 * </summary>
        public int id;
        /// <summary> 图片资源  </summary>
        public string icon;
        /// <summary> 名字  </summary>
        public int name;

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
