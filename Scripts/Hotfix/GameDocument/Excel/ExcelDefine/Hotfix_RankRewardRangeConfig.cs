using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RankRewardRangeConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 范围1  </summary>
        private bool isInit_rangemin;
        private int _rangemin;
        public int rangemin
        {
            get
            {
                if (!isInit_rangemin) { isInit_rangemin = true; _rangemin = GetInt("rangemin"); }
                return _rangemin;
            }
        }

        /// <summary> 范围2  </summary>
        private bool isInit_rangemax;
        private int _rangemax;
        public int rangemax
        {
            get
            {
                if (!isInit_rangemax) { isInit_rangemax = true; _rangemax = GetInt("rangemax"); }
                return _rangemax;
            }
        }

        /// <summary> 奖励  </summary>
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
