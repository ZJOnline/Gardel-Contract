using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneRiftScience : HotfixConfigBase
    {
        /// <summary> 科技id * </summary>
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

        /// <summary> 功能枚举  </summary>
        private bool isInit_function;
        private int _function;
        public int function
        {
            get
            {
                if (!isInit_function) { isInit_function = true; _function = GetInt("function"); }
                return _function;
            }
        }

        /// <summary> 等级参数  </summary>
        private bool isInit_levelprams;
        private List<int> _levelprams;
        public List<int> levelprams
        {
            get
            {
                if (!isInit_levelprams) { isInit_levelprams = true; _levelprams = GetIntList("levelprams"); }
                return _levelprams;
            }
        }

        /// <summary> 科技提升效果描述1  </summary>
        private bool isInit_skillupdesc1;
        private int _skillupdesc1;
        public int skillupdesc1
        {
            get
            {
                if (!isInit_skillupdesc1) { isInit_skillupdesc1 = true; _skillupdesc1 = GetInt("skillupdesc1"); }
                return _skillupdesc1;
            }
        }

        /// <summary> 每级系数展示1  </summary>
        private bool isInit_skillupparm1;
        private List<List<string>> _skillupparm1;
        public List<List<string>> skillupparm1
        {
            get
            {
                if (!isInit_skillupparm1) { isInit_skillupparm1 = true; _skillupparm1 = GetStringList2("skillupparm1"); }
                return _skillupparm1;
            }
        }

        /// <summary> 科技提升效果描述2  </summary>
        private bool isInit_skillupdesc2;
        private int _skillupdesc2;
        public int skillupdesc2
        {
            get
            {
                if (!isInit_skillupdesc2) { isInit_skillupdesc2 = true; _skillupdesc2 = GetInt("skillupdesc2"); }
                return _skillupdesc2;
            }
        }

        /// <summary> 每级系数展示2  </summary>
        private bool isInit_skillupparm2;
        private List<List<string>> _skillupparm2;
        public List<List<string>> skillupparm2
        {
            get
            {
                if (!isInit_skillupparm2) { isInit_skillupparm2 = true; _skillupparm2 = GetStringList2("skillupparm2"); }
                return _skillupparm2;
            }
        }

        /// <summary> 科技提升效果描述2  </summary>
        private bool isInit_skillupdesc3;
        private int _skillupdesc3;
        public int skillupdesc3
        {
            get
            {
                if (!isInit_skillupdesc3) { isInit_skillupdesc3 = true; _skillupdesc3 = GetInt("skillupdesc3"); }
                return _skillupdesc3;
            }
        }

        /// <summary> 每级系数展示2  </summary>
        private bool isInit_skillupparm3;
        private List<List<string>> _skillupparm3;
        public List<List<string>> skillupparm3
        {
            get
            {
                if (!isInit_skillupparm3) { isInit_skillupparm3 = true; _skillupparm3 = GetStringList2("skillupparm3"); }
                return _skillupparm3;
            }
        }

        /// <summary> 当前科技最高等级  </summary>
        private bool isInit_maxlevel;
        private int _maxlevel;
        public int maxlevel
        {
            get
            {
                if (!isInit_maxlevel) { isInit_maxlevel = true; _maxlevel = GetInt("maxlevel"); }
                return _maxlevel;
            }
        }

        /// <summary> 前置科技id和等级  </summary>
        private bool isInit_prveinfo;
        private List<int> _prveinfo;
        public List<int> prveinfo
        {
            get
            {
                if (!isInit_prveinfo) { isInit_prveinfo = true; _prveinfo = GetIntList("prveinfo"); }
                return _prveinfo;
            }
        }

        /// <summary> 解锁升级消耗  </summary>
        private bool isInit_studyconsume;
        private List<int> _studyconsume;
        public List<int> studyconsume
        {
            get
            {
                if (!isInit_studyconsume) { isInit_studyconsume = true; _studyconsume = GetIntList("studyconsume"); }
                return _studyconsume;
            }
        }

        /// <summary> 科技树位置坐标  </summary>
        private bool isInit_pos;
        private List<int> _pos;
        public List<int> pos
        {
            get
            {
                if (!isInit_pos) { isInit_pos = true; _pos = GetIntList("pos"); }
                return _pos;
            }
        }

        /// <summary> 科技树技能名称  </summary>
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

        /// <summary> 功能介绍  </summary>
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

        /// <summary> 科技资源  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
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
