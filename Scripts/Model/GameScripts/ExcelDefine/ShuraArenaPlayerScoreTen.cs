using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShuraArenaPlayerScoreTen : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> areaId  </summary>
        public int areaid;
        /// <summary> section  </summary>
        public List<int> section;
        /// <summary> dailyReward  </summary>
        public List<List<int>> dailyreward;
        /// <summary> weeklyReward  </summary>
        public List<List<int>> weeklyreward;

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
