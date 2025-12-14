using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShuraArenaCustomConfig : HotfixConfigBase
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

        /// <summary> 挑战位fightmakeid  </summary>
        private bool isInit_custom;
        private int _custom;
        public int custom
        {
            get
            {
                if (!isInit_custom) { isInit_custom = true; _custom = GetInt("custom"); }
                return _custom;
            }
        }

        /// <summary> 头像框  </summary>
        private bool isInit_avatar;
        private int _avatar;
        public int avatar
        {
            get
            {
                if (!isInit_avatar) { isInit_avatar = true; _avatar = GetInt("avatar"); }
                return _avatar;
            }
        }

        /// <summary> 每日结算奖励  </summary>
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

        /// <summary> buff加成  </summary>
        private bool isInit_buff;
        private int _buff;
        public int buff
        {
            get
            {
                if (!isInit_buff) { isInit_buff = true; _buff = GetInt("buff"); }
                return _buff;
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
