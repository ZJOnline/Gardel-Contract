using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneMineLevel : ConfigBase
    {
        /// <summary> level * </summary>
        public int level;
        /// <summary> 提升效率(千分之)  </summary>
        public List<List<int>> improveefficiency;
        /// <summary> 升级消耗  </summary>
        public List<List<int>> upconsume;
        /// <summary> 生产次数上限  </summary>
        public List<List<int>> producetime;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "level":
					return level;
				default:
					return null;
			}
		}
    }
}
