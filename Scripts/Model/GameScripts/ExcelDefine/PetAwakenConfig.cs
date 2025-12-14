using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetAwakenConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 觉醒类型  </summary>
        public int awaketype;
        /// <summary> 宠物定位  </summary>
        public int orientation;
        /// <summary> 觉醒等级  </summary>
        public int uplvl;
        /// <summary> 宠物等级  </summary>
        public int petlvl;
        /// <summary> 累计属性变化  </summary>
        public List<List<int>> properties;
        /// <summary> 当前升级经验  </summary>
        public int needexp;
        /// <summary> 累积经验  </summary>
        public int cumuexp;
        /// <summary> 千分比展示  </summary>
        public List<List<int>> addpercentage;
        /// <summary> 总觉醒升级消耗  </summary>
        public List<List<int>> upconsume;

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
