using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PlanConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 计划类型  </summary>
        public int type;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 功能  </summary>
        public int features;
        /// <summary> 子类型  </summary>
        public int subtype;
        /// <summary> 时间  </summary>
        public string showtime;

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
