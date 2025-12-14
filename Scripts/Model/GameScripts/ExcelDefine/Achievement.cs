using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Achievement : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 成就类型  </summary>
        public int type;
        /// <summary> 额外条件  </summary>
        public int addtiomcondition;
        /// <summary> 达成目标  </summary>
        public List<List<int>> targetcount;
        /// <summary> 成就名称  </summary>
        public int name;
        /// <summary> 成就描述  </summary>
        public int desc;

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
