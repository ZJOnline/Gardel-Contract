using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_VirtualFightPet : HotfixConfigBase
    {
        /// <summary> 纯客户端战斗宠物Id * </summary>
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

        /// <summary> 对应宠物配置  </summary>
        private bool isInit_petcfgid;
        private int _petcfgid;
        public int petcfgid
        {
            get
            {
                if (!isInit_petcfgid) { isInit_petcfgid = true; _petcfgid = GetInt("petcfgid"); }
                return _petcfgid;
            }
        }

        /// <summary>
        ///上阵时间+上阵坐标
        ///{时间,x坐标,z坐标}
        /// </summary>
        private bool isInit_triggerparam;
        private List<float> _triggerparam;
        public List<float> triggerparam
        {
            get
            {
                if (!isInit_triggerparam) { isInit_triggerparam = true; _triggerparam = GetFloatList("triggerparam"); }
                return _triggerparam;
            }
        }

        /// <summary>
        ///上阵朝向
        ///0:自动（己方朝右，敌方朝左）
        ///1：朝右
        ///2：朝左
        /// </summary>
        private bool isInit_facedir;
        private int _facedir;
        public int facedir
        {
            get
            {
                if (!isInit_facedir) { isInit_facedir = true; _facedir = GetInt("facedir"); }
                return _facedir;
            }
        }

        /// <summary> 属性  </summary>
        private bool isInit_properties;
        private List<List<int>> _properties;
        public List<List<int>> properties
        {
            get
            {
                if (!isInit_properties) { isInit_properties = true; _properties = GetIntList2("properties"); }
                return _properties;
            }
        }

        /// <summary> 技能  </summary>
        private bool isInit_skills;
        private List<int> _skills;
        public List<int> skills
        {
            get
            {
                if (!isInit_skills) { isInit_skills = true; _skills = GetIntList("skills"); }
                return _skills;
            }
        }

        /// <summary> 等级  </summary>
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

        /// <summary> 宠物范围半径  </summary>
        private bool isInit_rangeradias;
        private float _rangeradias;
        public float rangeradias
        {
            get
            {
                if (!isInit_rangeradias) { isInit_rangeradias = true; _rangeradias = GetFloat("rangeradias"); }
                return _rangeradias;
            }
        }

        /// <summary> 宠物受击点高度  </summary>
        private bool isInit_hitpos;
        private float _hitpos;
        public float hitpos
        {
            get
            {
                if (!isInit_hitpos) { isInit_hitpos = true; _hitpos = GetFloat("hitpos"); }
                return _hitpos;
            }
        }

        /// <summary> 出生配置Id  </summary>
        private bool isInit_bornid;
        private int _bornid;
        public int bornid
        {
            get
            {
                if (!isInit_bornid) { isInit_bornid = true; _bornid = GetInt("bornid"); }
                return _bornid;
            }
        }

        /// <summary> 死亡配置Id  </summary>
        private bool isInit_deathid;
        private int _deathid;
        public int deathid
        {
            get
            {
                if (!isInit_deathid) { isInit_deathid = true; _deathid = GetInt("deathid"); }
                return _deathid;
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
