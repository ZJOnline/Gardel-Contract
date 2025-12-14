using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillLevelConfig : HotfixConfigBase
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

        /// <summary> 解锁等级  </summary>
        private bool isInit_unlocklvl;
        private int _unlocklvl;
        public int unlocklvl
        {
            get
            {
                if (!isInit_unlocklvl) { isInit_unlocklvl = true; _unlocklvl = GetInt("unlocklvl"); }
                return _unlocklvl;
            }
        }

        /// <summary> 解锁进化等级  </summary>
        private bool isInit_unlockevolution;
        private int _unlockevolution;
        public int unlockevolution
        {
            get
            {
                if (!isInit_unlockevolution) { isInit_unlockevolution = true; _unlockevolution = GetInt("unlockevolution"); }
                return _unlockevolution;
            }
        }

        /// <summary> 上场时技能cd  </summary>
        private bool isInit_initcd;
        private int _initcd;
        public int initcd
        {
            get
            {
                if (!isInit_initcd) { isInit_initcd = true; _initcd = GetInt("initcd"); }
                return _initcd;
            }
        }

        /// <summary> 技能使用后cd  </summary>
        private bool isInit_cd;
        private int _cd;
        public int cd
        {
            get
            {
                if (!isInit_cd) { isInit_cd = true; _cd = GetInt("cd"); }
                return _cd;
            }
        }

        /// <summary> 时停时长  </summary>
        private bool isInit_freezetimeduration;
        private Fix64 _freezetimeduration;
        public Fix64 freezetimeduration
        {
            get
            {
                if (!isInit_freezetimeduration) { isInit_freezetimeduration = true; _freezetimeduration = GetFix64("freezetimeduration"); }
                return _freezetimeduration;
            }
        }

        /// <summary> 命中效果生效概率  </summary>
        private bool isInit_abilityrate;
        private List<int> _abilityrate;
        public List<int> abilityrate
        {
            get
            {
                if (!isInit_abilityrate) { isInit_abilityrate = true; _abilityrate = GetIntList("abilityrate"); }
                return _abilityrate;
            }
        }

        /// <summary> 技能命中效果列表  </summary>
        private bool isInit_abilitylist;
        private List<List<float>> _abilitylist;
        public List<List<float>> abilitylist
        {
            get
            {
                if (!isInit_abilitylist) { isInit_abilitylist = true; _abilitylist = GetFloatList2("abilitylist"); }
                return _abilitylist;
            }
        }

        /// <summary> 技能命中目标减少大招cd  </summary>
        private bool isInit_reduceultimateskillcd;
        private Fix64 _reduceultimateskillcd;
        public Fix64 reduceultimateskillcd
        {
            get
            {
                if (!isInit_reduceultimateskillcd) { isInit_reduceultimateskillcd = true; _reduceultimateskillcd = GetFix64("reduceultimateskillcd"); }
                return _reduceultimateskillcd;
            }
        }

        /// <summary> 初始自带技能效果  </summary>
        private bool isInit_initskilleffect;
        private List<List<float>> _initskilleffect;
        public List<List<float>> initskilleffect
        {
            get
            {
                if (!isInit_initskilleffect) { isInit_initskilleffect = true; _initskilleffect = GetFloatList2("initskilleffect"); }
                return _initskilleffect;
            }
        }

        /// <summary> 技能选择阵营，仅用于入场技能、玩家技能拖动到战场上施放前，改变相同阵营宠物材质效果  </summary>
        private bool isInit_targetcamptype;
        private int _targetcamptype;
        public int targetcamptype
        {
            get
            {
                if (!isInit_targetcamptype) { isInit_targetcamptype = true; _targetcamptype = GetInt("targetcamptype"); }
                return _targetcamptype;
            }
        }

        /// <summary> 技能描述参数  </summary>
        private bool isInit_nextdescparam;
        private List<float> _nextdescparam;
        public List<float> nextdescparam
        {
            get
            {
                if (!isInit_nextdescparam) { isInit_nextdescparam = true; _nextdescparam = GetFloatList("nextdescparam"); }
                return _nextdescparam;
            }
        }

        /// <summary> 技能描述  </summary>
        private bool isInit_nextdesc;
        private int _nextdesc;
        public int nextdesc
        {
            get
            {
                if (!isInit_nextdesc) { isInit_nextdesc = true; _nextdesc = GetInt("nextdesc"); }
                return _nextdesc;
            }
        }

        /// <summary> 技能描述参数  </summary>
        private bool isInit_descparam;
        private List<float> _descparam;
        public List<float> descparam
        {
            get
            {
                if (!isInit_descparam) { isInit_descparam = true; _descparam = GetFloatList("descparam"); }
                return _descparam;
            }
        }

        /// <summary> 技能描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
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
