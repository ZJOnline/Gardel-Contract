using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DailySignIn : ConfigBase
    {
        /// <summary> 累积签到天数 * </summary>
        public int cumusignindays;
        /// <summary> 奖励  </summary>
        public List<List<int>> signinreward;
        /// <summary> 模板ID  </summary>
        public int templateid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "cumusignindays":
					return cumusignindays;
				default:
					return null;
			}
		}
    }
}
