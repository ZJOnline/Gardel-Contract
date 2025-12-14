using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrazyDuelReward : HotfixConfigBase
    {
        /// <summary> id * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 积分下限  </summary>
        private bool isInit_lowerlimit;
        private int _lowerlimit;
        public int lowerlimit
        {
            get
            {
                if (!isInit_lowerlimit) { isInit_lowerlimit = true; _lowerlimit = GetInt("lowerlimit"); }
                return _lowerlimit;
            }
        }

        /// <summary> 积分上限  </summary>
        private bool isInit_upperlimit;
        private int _upperlimit;
        public int upperlimit
        {
            get
            {
                if (!isInit_upperlimit) { isInit_upperlimit = true; _upperlimit = GetInt("upperlimit"); }
                return _upperlimit;
            }
        }

        /// <summary> 固定奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
            }
        }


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
