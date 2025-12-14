using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetResonanceCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 共鸣等级  </summary>
        public int level;
        /// <summary> 共鸣所属id  </summary>
        public int groupid;
        /// <summary> 需要宠物  </summary>
        public List<List<int>> needpet;
        /// <summary> 增加buff  </summary>
        public List<int> bufflist;
        /// <summary> 描述  </summary>
        public int tip;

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
