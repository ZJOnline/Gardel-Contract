using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RankRewardTargetConfig : HotfixConfigBase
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

        /// <summary> 目标描述  </summary>
        private bool isInit_targetdes;
        private int _targetdes;
        public int targetdes
        {
            get
            {
                if (!isInit_targetdes) { isInit_targetdes = true; _targetdes = GetInt("targetdes"); }
                return _targetdes;
            }
        }

        /// <summary> 目标值  </summary>
        private bool isInit_targetvalue;
        private int _targetvalue;
        public int targetvalue
        {
            get
            {
                if (!isInit_targetvalue) { isInit_targetvalue = true; _targetvalue = GetInt("targetvalue"); }
                return _targetvalue;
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
