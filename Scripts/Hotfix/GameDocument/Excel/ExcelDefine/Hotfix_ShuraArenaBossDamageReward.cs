using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShuraArenaBossDamageReward : HotfixConfigBase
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

        /// <summary> 伤害阈值（低位包含）  </summary>
        private bool isInit_damagel;
        private int _damagel;
        public int damagel
        {
            get
            {
                if (!isInit_damagel) { isInit_damagel = true; _damagel = GetInt("damagel"); }
                return _damagel;
            }
        }

        /// <summary> 伤害阈值（高位不包含）  </summary>
        private bool isInit_damageh;
        private int _damageh;
        public int damageh
        {
            get
            {
                if (!isInit_damageh) { isInit_damageh = true; _damageh = GetInt("damageh"); }
                return _damageh;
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
