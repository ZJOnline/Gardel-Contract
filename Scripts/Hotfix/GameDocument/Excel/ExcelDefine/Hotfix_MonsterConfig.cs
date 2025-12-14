using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MonsterConfig : HotfixConfigBase
    {
        /// <summary> Id * </summary>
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

        /// <summary> 名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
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
        private bool isInit_skill;
        private List<int> _skill;
        public List<int> skill
        {
            get
            {
                if (!isInit_skill) { isInit_skill = true; _skill = GetIntList("skill"); }
                return _skill;
            }
        }

        /// <summary> Buff  </summary>
        private bool isInit_buff;
        private List<int> _buff;
        public List<int> buff
        {
            get
            {
                if (!isInit_buff) { isInit_buff = true; _buff = GetIntList("buff"); }
                return _buff;
            }
        }

        /// <summary> 比例  </summary>
        private bool isInit_scale;
        private float _scale;
        public float scale
        {
            get
            {
                if (!isInit_scale) { isInit_scale = true; _scale = GetFloat("scale"); }
                return _scale;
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
