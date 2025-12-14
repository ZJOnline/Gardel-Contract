using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TeamNumberConfig : ConfigBase
    {
        /// <summary> 小队编号 * </summary>
        public int teamnum;
        /// <summary> 小队名字  </summary>
        public int teamname;
        /// <summary>   </summary>
        public int teamtypenum;
        /// <summary>   </summary>
        public List<int> battlesubtypeenum;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "teamnum":
					return teamnum;
				default:
					return null;
			}
		}
    }
}
