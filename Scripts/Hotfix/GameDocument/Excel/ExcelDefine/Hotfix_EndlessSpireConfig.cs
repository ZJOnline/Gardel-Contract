using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_EndlessSpireConfig : HotfixConfigBase
    {
        /// <summary> 塔层ID * </summary>
        private bool isInit_spirelv;
        private int _spirelv;
        public int spirelv
        {
            get
            {
                if (!isInit_spirelv) { isInit_spirelv = true; _spirelv = GetInt("spirelv"); }
                return _spirelv;
            }
        }

        /// <summary> 怪物阵容ID  </summary>
        private bool isInit_monsterteamid;
        private int _monsterteamid;
        public int monsterteamid
        {
            get
            {
                if (!isInit_monsterteamid) { isInit_monsterteamid = true; _monsterteamid = GetInt("monsterteamid"); }
                return _monsterteamid;
            }
        }

        /// <summary> 该层楼的皮肤预制  </summary>
        private bool isInit_skinprefab;
        private int _skinprefab;
        public int skinprefab
        {
            get
            {
                if (!isInit_skinprefab) { isInit_skinprefab = true; _skinprefab = GetInt("skinprefab"); }
                return _skinprefab;
            }
        }

        /// <summary> 等级限制  </summary>
        private bool isInit_lvlimit;
        private int _lvlimit;
        public int lvlimit
        {
            get
            {
                if (!isInit_lvlimit) { isInit_lvlimit = true; _lvlimit = GetInt("lvlimit"); }
                return _lvlimit;
            }
        }

        /// <summary> 跳过需要的层数  </summary>
        private bool isInit_jumpbattlelvl;
        private int _jumpbattlelvl;
        public int jumpbattlelvl
        {
            get
            {
                if (!isInit_jumpbattlelvl) { isInit_jumpbattlelvl = true; _jumpbattlelvl = GetInt("jumpbattlelvl"); }
                return _jumpbattlelvl;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "spirelv":
					return spirelv;
				default:
					return null;
			}
		}
    }
}
