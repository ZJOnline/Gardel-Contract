using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CumuSignIn : HotfixConfigBase
    {
        /// <summary> 天数 * </summary>
        private bool isInit_days;
        private int _days;
        public int days
        {
            get
            {
                if (!isInit_days) { isInit_days = true; _days = GetInt("days"); }
                return _days;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_rewards;
        private List<List<int>> _rewards;
        public List<List<int>> rewards
        {
            get
            {
                if (!isInit_rewards) { isInit_rewards = true; _rewards = GetIntList2("rewards"); }
                return _rewards;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "days":
					return days;
				default:
					return null;
			}
		}
    }
}
