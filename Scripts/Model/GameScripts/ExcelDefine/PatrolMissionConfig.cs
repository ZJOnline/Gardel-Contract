using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PatrolMissionConfig : ConfigBase
    {
        /// <summary> Mission表id * </summary>
        public int missionid;
        /// <summary> 限时(分)  </summary>
        public int limittime;
        /// <summary> 奖励提高千分比  </summary>
        public int rewarduprate;
        /// <summary> 任务介绍  </summary>
        public int introduce;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "missionid":
					return missionid;
				default:
					return null;
			}
		}
    }
}
