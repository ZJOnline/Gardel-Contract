using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaWinTask : HotfixConfigBase
    {
        /// <summary> id(类型+道场+连胜次数) * </summary>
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

        /// <summary> 连胜次数  </summary>
        private bool isInit_winning;
        private int _winning;
        public int winning
        {
            get
            {
                if (!isInit_winning) { isInit_winning = true; _winning = GetInt("winning"); }
                return _winning;
            }
        }

        /// <summary> 道场  </summary>
        private bool isInit_sceneid;
        private int _sceneid;
        public int sceneid
        {
            get
            {
                if (!isInit_sceneid) { isInit_sceneid = true; _sceneid = GetInt("sceneid"); }
                return _sceneid;
            }
        }

        /// <summary> 类型(1每天，2每周)  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 固定奖励(RewardId)  </summary>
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

        /// <summary> 擂主十连特效1  </summary>
        private bool isInit_deftenvfx1;
        private string _deftenvfx1;
        public string deftenvfx1
        {
            get
            {
                if (!isInit_deftenvfx1) { isInit_deftenvfx1 = true; _deftenvfx1 = GetString("deftenvfx1"); }
                return _deftenvfx1;
            }
        }

        /// <summary> 擂主十连特效2  </summary>
        private bool isInit_deftenvfx2;
        private string _deftenvfx2;
        public string deftenvfx2
        {
            get
            {
                if (!isInit_deftenvfx2) { isInit_deftenvfx2 = true; _deftenvfx2 = GetString("deftenvfx2"); }
                return _deftenvfx2;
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
