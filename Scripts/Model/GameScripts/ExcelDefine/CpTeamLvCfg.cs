using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CpTeamLvCfg : ConfigBase
    {
        /// <summary> 等级区间id * </summary>
        public int id;
        /// <summary> 等级下限  </summary>
        public int levell;
        /// <summary> 等级上限  </summary>
        public int levelh;
        /// <summary> 区间名字  </summary>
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
