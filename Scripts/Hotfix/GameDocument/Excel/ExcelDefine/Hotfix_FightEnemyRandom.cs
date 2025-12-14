using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightEnemyRandom : HotfixConfigBase
    {
        /// <summary> FightMakeId * </summary>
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

        /// <summary> 模板Id(FightEnemyTemplate)  </summary>
        private bool isInit_templateid;
        private int _templateid;
        public int templateid
        {
            get
            {
                if (!isInit_templateid) { isInit_templateid = true; _templateid = GetInt("templateid"); }
                return _templateid;
            }
        }

        /// <summary> 等级   </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_rarity;
        private int _rarity;
        public int rarity
        {
            get
            {
                if (!isInit_rarity) { isInit_rarity = true; _rarity = GetInt("rarity"); }
                return _rarity;
            }
        }

        /// <summary> 进化等级  </summary>
        private bool isInit_evolution;
        private int _evolution;
        public int evolution
        {
            get
            {
                if (!isInit_evolution) { isInit_evolution = true; _evolution = GetInt("evolution"); }
                return _evolution;
            }
        }

        /// <summary> 生成阵容  </summary>
        private bool isInit_enemy;
        private List<int> _enemy;
        public List<int> enemy
        {
            get
            {
                if (!isInit_enemy) { isInit_enemy = true; _enemy = GetIntList("enemy"); }
                return _enemy;
            }
        }

        /// <summary> Boss位置  </summary>
        private bool isInit_bossindex;
        private int _bossindex;
        public int bossindex
        {
            get
            {
                if (!isInit_bossindex) { isInit_bossindex = true; _bossindex = GetInt("bossindex"); }
                return _bossindex;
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
