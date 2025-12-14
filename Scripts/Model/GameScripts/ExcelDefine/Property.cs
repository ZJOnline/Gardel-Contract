using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Property : ConfigBase
    {
        /// <summary> 属性Id * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 真实战斗属性  </summary>
        public List<List<int>> attribute;
        /// <summary> icon  </summary>
        public string icon;
        /// <summary> 详细名字  </summary>
        public int namedetails;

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
