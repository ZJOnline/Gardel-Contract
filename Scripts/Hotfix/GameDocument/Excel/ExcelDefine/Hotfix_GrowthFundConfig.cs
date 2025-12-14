using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GrowthFundConfig : HotfixConfigBase
    {
        /// <summary> 成长基金id * </summary>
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

        /// <summary> 玩家达成等级  </summary>
        private bool isInit_targetplayerlv;
        private int _targetplayerlv;
        public int targetplayerlv
        {
            get
            {
                if (!isInit_targetplayerlv) { isInit_targetplayerlv = true; _targetplayerlv = GetInt("targetplayerlv"); }
                return _targetplayerlv;
            }
        }

        /// <summary> 奖励(Reward表ID)  </summary>
        private bool isInit_reward;
        private int _reward;
        public int reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetInt("reward"); }
                return _reward;
            }
        }

        /// <summary> 任务  </summary>
        private bool isInit_describ;
        private int _describ;
        public int describ
        {
            get
            {
                if (!isInit_describ) { isInit_describ = true; _describ = GetInt("describ"); }
                return _describ;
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
