using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistVirtualMapConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int unitid;
        /// <summary> 位置  </summary>
        public List<int> pos;
        /// <summary> 出生延时(秒)  </summary>
        public int delayborntime;
        /// <summary> 类型(MistUnitTypeEnum)  </summary>
        public int unittype;
        /// <summary> 朝向  </summary>
        public List<int> toward;
        /// <summary> 属性  </summary>
        public List<List<long>> properties;
        /// <summary> 触发属性  </summary>
        public List<List<int>> triggerprop;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "unitid":
					return unitid;
				default:
					return null;
			}
		}
    }
}
