using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftAchievement : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> missionId  </summary>
        public int missionid;
        /// <summary> 奖励  </summary>
        public List<List<int>> reward;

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
