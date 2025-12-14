using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetUpProperties : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 属性类型  </summary>
        public string type;
        /// <summary> 当前星级  </summary>
        public int lvl;
        /// <summary> 宠物id  </summary>
        public int petbookid;
        /// <summary> 属性类型,属性值*10000  </summary>
        public List<List<int>> property;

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
