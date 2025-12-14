using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_VirtualFightConfig : HotfixConfigBase
    {
        /// <summary>  纯客户端虚假战斗 * </summary>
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

        /// <summary> FightMakeId  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 己方宠物  </summary>
        private bool isInit_selfpets;
        private List<int> _selfpets;
        public List<int> selfpets
        {
            get
            {
                if (!isInit_selfpets) { isInit_selfpets = true; _selfpets = GetIntList("selfpets"); }
                return _selfpets;
            }
        }

        /// <summary> 敌方宠物  </summary>
        private bool isInit_enemypets;
        private List<int> _enemypets;
        public List<int> enemypets
        {
            get
            {
                if (!isInit_enemypets) { isInit_enemypets = true; _enemypets = GetIntList("enemypets"); }
                return _enemypets;
            }
        }

        /// <summary> 己方等级  </summary>
        private bool isInit_selflevel;
        private int _selflevel;
        public int selflevel
        {
            get
            {
                if (!isInit_selflevel) { isInit_selflevel = true; _selflevel = GetInt("selflevel"); }
                return _selflevel;
            }
        }

        /// <summary> 敌方等级  </summary>
        private bool isInit_enemylevel;
        private int _enemylevel;
        public int enemylevel
        {
            get
            {
                if (!isInit_enemylevel) { isInit_enemylevel = true; _enemylevel = GetInt("enemylevel"); }
                return _enemylevel;
            }
        }

        /// <summary> 敌方名字  </summary>
        private bool isInit_enemyname;
        private int _enemyname;
        public int enemyname
        {
            get
            {
                if (!isInit_enemyname) { isInit_enemyname = true; _enemyname = GetInt("enemyname"); }
                return _enemyname;
            }
        }

        /// <summary> 己方头像  </summary>
        private bool isInit_selfavatar;
        private int _selfavatar;
        public int selfavatar
        {
            get
            {
                if (!isInit_selfavatar) { isInit_selfavatar = true; _selfavatar = GetInt("selfavatar"); }
                return _selfavatar;
            }
        }

        /// <summary> 敌方头像  </summary>
        private bool isInit_enemyavatar;
        private int _enemyavatar;
        public int enemyavatar
        {
            get
            {
                if (!isInit_enemyavatar) { isInit_enemyavatar = true; _enemyavatar = GetInt("enemyavatar"); }
                return _enemyavatar;
            }
        }

        /// <summary> 己方头像框  </summary>
        private bool isInit_selfavatarborder;
        private int _selfavatarborder;
        public int selfavatarborder
        {
            get
            {
                if (!isInit_selfavatarborder) { isInit_selfavatarborder = true; _selfavatarborder = GetInt("selfavatarborder"); }
                return _selfavatarborder;
            }
        }

        /// <summary> 敌方头像框  </summary>
        private bool isInit_enemyavatarborder;
        private int _enemyavatarborder;
        public int enemyavatarborder
        {
            get
            {
                if (!isInit_enemyavatarborder) { isInit_enemyavatarborder = true; _enemyavatarborder = GetInt("enemyavatarborder"); }
                return _enemyavatarborder;
            }
        }

        /// <summary> 随机数  </summary>
        private bool isInit_randomseed;
        private int _randomseed;
        public int randomseed
        {
            get
            {
                if (!isInit_randomseed) { isInit_randomseed = true; _randomseed = GetInt("randomseed"); }
                return _randomseed;
            }
        }

        /// <summary> 操作  </summary>
        private bool isInit_operation;
        private string _operation;
        public string operation
        {
            get
            {
                if (!isInit_operation) { isInit_operation = true; _operation = GetString("operation"); }
                return _operation;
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
