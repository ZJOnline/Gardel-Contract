using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class AllTeamConfig : ConfigBase
    {
        /// <summary> 队伍编号 * </summary>
        public int teamtype;
        /// <summary> 队伍名字  </summary>
        public int name;
        /// <summary> 包含的小队编号  </summary>
        public List<int> teamnumbers;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "teamtype":
					return teamtype;
				default:
					return null;
			}
		}
    }
}
