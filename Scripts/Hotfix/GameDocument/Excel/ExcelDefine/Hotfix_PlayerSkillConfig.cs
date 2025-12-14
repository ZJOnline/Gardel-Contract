using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PlayerSkillConfig : HotfixConfigBase
    {
        /// <summary> 技能id,技能等级 * </summary>
        private bool isInit_key;
        private string _key;
        public string key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetString("key"); }
                return _key;
            }
        }

        /// <summary> 升级类型  </summary>
        private bool isInit_uptype;
        private int _uptype;
        public int uptype
        {
            get
            {
                if (!isInit_uptype) { isInit_uptype = true; _uptype = GetInt("uptype"); }
                return _uptype;
            }
        }

        /// <summary>   </summary>
        private bool isInit_playerlv;
        private int _playerlv;
        public int playerlv
        {
            get
            {
                if (!isInit_playerlv) { isInit_playerlv = true; _playerlv = GetInt("playerlv"); }
                return _playerlv;
            }
        }

        /// <summary> 技能id  </summary>
        private bool isInit_skillid;
        private int _skillid;
        public int skillid
        {
            get
            {
                if (!isInit_skillid) { isInit_skillid = true; _skillid = GetInt("skillid"); }
                return _skillid;
            }
        }

        /// <summary> 技能等级  </summary>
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

        /// <summary> 升级消耗  </summary>
        private bool isInit_upconsume;
        private List<int> _upconsume;
        public List<int> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 升级后增加属性  </summary>
        private bool isInit_increaseproperty;
        private List<List<int>> _increaseproperty;
        public List<List<int>> increaseproperty
        {
            get
            {
                if (!isInit_increaseproperty) { isInit_increaseproperty = true; _increaseproperty = GetIntList2("increaseproperty"); }
                return _increaseproperty;
            }
        }

        /// <summary> 额外触发属性  </summary>
        private bool isInit_extraproperty;
        private List<List<int>> _extraproperty;
        public List<List<int>> extraproperty
        {
            get
            {
                if (!isInit_extraproperty) { isInit_extraproperty = true; _extraproperty = GetIntList2("extraproperty"); }
                return _extraproperty;
            }
        }

        /// <summary> 累计增加属性  </summary>
        private bool isInit_cumuproperty;
        private List<List<int>> _cumuproperty;
        public List<List<int>> cumuproperty
        {
            get
            {
                if (!isInit_cumuproperty) { isInit_cumuproperty = true; _cumuproperty = GetIntList2("cumuproperty"); }
                return _cumuproperty;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
