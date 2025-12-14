using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MatchArenaConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 匹配赛每日开启时间段  </summary>
        public List<List<int>> matchtimescope;
        /// <summary> 排位赛每日开启时间段  </summary>
        public List<List<int>> timescope;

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
