using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_SummonConfig : HotfixConfigBase
    {
        /// <summary> 召唤物Id * </summary>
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

        /// <summary> Spine资源Id  </summary>
        private bool isInit_spineid;
        private int _spineid;
        public int spineid
        {
            get
            {
                if (!isInit_spineid) { isInit_spineid = true; _spineid = GetInt("spineid"); }
                return _spineid;
            }
        }

        /// <summary> 缩放比例  </summary>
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

        /// <summary> 技能方案  </summary>
        private bool isInit_skillcase;
        private int _skillcase;
        public int skillcase
        {
            get
            {
                if (!isInit_skillcase) { isInit_skillcase = true; _skillcase = GetInt("skillcase"); }
                return _skillcase;
            }
        }

        /// <summary> 技能列表  </summary>
        private bool isInit_skilllist;
        private List<int> _skilllist;
        public List<int> skilllist
        {
            get
            {
                if (!isInit_skilllist) { isInit_skilllist = true; _skilllist = GetIntList("skilllist"); }
                return _skilllist;
            }
        }

        /// <summary> 属性方案  </summary>
        private bool isInit_propertycase;
        private int _propertycase;
        public int propertycase
        {
            get
            {
                if (!isInit_propertycase) { isInit_propertycase = true; _propertycase = GetInt("propertycase"); }
                return _propertycase;
            }
        }

        /// <summary> 属性  </summary>
        private bool isInit_inheritproperty;
        private List<List<int>> _inheritproperty;
        public List<List<int>> inheritproperty
        {
            get
            {
                if (!isInit_inheritproperty) { isInit_inheritproperty = true; _inheritproperty = GetIntList2("inheritproperty"); }
                return _inheritproperty;
            }
        }

        /// <summary> 位置方案  </summary>
        private bool isInit_poscase;
        private int _poscase;
        public int poscase
        {
            get
            {
                if (!isInit_poscase) { isInit_poscase = true; _poscase = GetInt("poscase"); }
                return _poscase;
            }
        }

        /// <summary> 位置参数  </summary>
        private bool isInit_posparam;
        private List<float> _posparam;
        public List<float> posparam
        {
            get
            {
                if (!isInit_posparam) { isInit_posparam = true; _posparam = GetFloatList("posparam"); }
                return _posparam;
            }
        }

        /// <summary> 每个召唤者能召唤的同时存在最大数量  </summary>
        private bool isInit_maxnum;
        private int _maxnum;
        public int maxnum
        {
            get
            {
                if (!isInit_maxnum) { isInit_maxnum = true; _maxnum = GetInt("maxnum"); }
                return _maxnum;
            }
        }

        /// <summary> 每个阵营能同时存在的最大数量  </summary>
        private bool isInit_totalmaxnumbycamp;
        private int _totalmaxnumbycamp;
        public int totalmaxnumbycamp
        {
            get
            {
                if (!isInit_totalmaxnumbycamp) { isInit_totalmaxnumbycamp = true; _totalmaxnumbycamp = GetInt("totalmaxnumbycamp"); }
                return _totalmaxnumbycamp;
            }
        }

        /// <summary> 随召唤者一起死亡  </summary>
        private bool isInit_followownerdeath;
        private int _followownerdeath;
        public int followownerdeath
        {
            get
            {
                if (!isInit_followownerdeath) { isInit_followownerdeath = true; _followownerdeath = GetInt("followownerdeath"); }
                return _followownerdeath;
            }
        }

        /// <summary> 出生配置  </summary>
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

        /// <summary> 死亡配置  </summary>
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

        /// <summary> 是否可移动  </summary>
        private bool isInit_canpath;
        private int _canpath;
        public int canpath
        {
            get
            {
                if (!isInit_canpath) { isInit_canpath = true; _canpath = GetInt("canpath"); }
                return _canpath;
            }
        }

        /// <summary> 是否可被技能选中  </summary>
        private bool isInit_isselectable;
        private int _isselectable;
        public int isselectable
        {
            get
            {
                if (!isInit_isselectable) { isInit_isselectable = true; _isselectable = GetInt("isselectable"); }
                return _isselectable;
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
