using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MatchArenaLT : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 连胜BUFF  </summary>
        public List<int> winbuff;
        /// <summary> 任务Id  </summary>
        public List<int> missionlist;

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
