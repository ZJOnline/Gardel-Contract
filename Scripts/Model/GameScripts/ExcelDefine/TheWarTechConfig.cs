using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarTechConfig : ConfigBase
    {
        /// <summary> ID主键 * </summary>
        public int id;
        /// <summary> 职业  </summary>
        public int race;
        /// <summary> 科技等级  </summary>
        public int level;
        /// <summary> 科技附加BuffId  </summary>
        public List<int> basebuffid;
        /// <summary> 科技提供技能  </summary>
        public List<List<int>> skilllist;
        /// <summary> 科技指定要装备的道具质量  </summary>
        public int needquality;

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
