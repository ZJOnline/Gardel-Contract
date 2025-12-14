using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class WinningStreakConfig : ConfigBase
    {
        /// <summary> 获胜数量 * </summary>
        public int wincount;
        /// <summary> 连胜名字  </summary>
        public int name;
        /// <summary> 连胜图标  </summary>
        public string icon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "wincount":
					return wincount;
				default:
					return null;
			}
		}
    }
}
