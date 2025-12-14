using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneProperties : HotfixConfigBase
    {
        /// <summary> 符文id * </summary>
        private bool isInit_runeid;
        private int _runeid;
        public int runeid
        {
            get
            {
                if (!isInit_runeid) { isInit_runeid = true; _runeid = GetInt("runeid"); }
                return _runeid;
            }
        }

        /// <summary> 套装中文名  </summary>
        private bool isInit_runename;
        private int _runename;
        public int runename
        {
            get
            {
                if (!isInit_runename) { isInit_runename = true; _runename = GetInt("runename"); }
                return _runename;
            }
        }

        /// <summary> 中文  </summary>
        private bool isInit_severname;
        private string _severname;
        public string severname
        {
            get
            {
                if (!isInit_severname) { isInit_severname = true; _severname = GetString("severname"); }
                return _severname;
            }
        }

        /// <summary> 稀有度  </summary>
        private bool isInit_runerarity;
        private int _runerarity;
        public int runerarity
        {
            get
            {
                if (!isInit_runerarity) { isInit_runerarity = true; _runerarity = GetInt("runerarity"); }
                return _runerarity;
            }
        }

        /// <summary> 装备位置  </summary>
        private bool isInit_runetype;
        private int _runetype;
        public int runetype
        {
            get
            {
                if (!isInit_runetype) { isInit_runetype = true; _runetype = GetInt("runetype"); }
                return _runetype;
            }
        }

        /// <summary> 基础属性  </summary>
        private bool isInit_baseproperties;
        private List<List<int>> _baseproperties;
        public List<List<int>> baseproperties
        {
            get
            {
                if (!isInit_baseproperties) { isInit_baseproperties = true; _baseproperties = GetIntList2("baseproperties"); }
                return _baseproperties;
            }
        }

        /// <summary> 生成时获得随机附加属性条数{最小，最大}  </summary>
        private bool isInit_expropertiesrange;
        private List<int> _expropertiesrange;
        public List<int> expropertiesrange
        {
            get
            {
                if (!isInit_expropertiesrange) { isInit_expropertiesrange = true; _expropertiesrange = GetIntList("expropertiesrange"); }
                return _expropertiesrange;
            }
        }

        /// <summary> 附加属性  </summary>
        private bool isInit_exproperties;
        private List<List<int>> _exproperties;
        public List<List<int>> exproperties
        {
            get
            {
                if (!isInit_exproperties) { isInit_exproperties = true; _exproperties = GetIntList2("exproperties"); }
                return _exproperties;
            }
        }

        /// <summary> 所属套装  </summary>
        private bool isInit_runesuit;
        private int _runesuit;
        public int runesuit
        {
            get
            {
                if (!isInit_runesuit) { isInit_runesuit = true; _runesuit = GetInt("runesuit"); }
                return _runesuit;
            }
        }

        /// <summary> 资源图标  </summary>
        private bool isInit_runeicon;
        private string _runeicon;
        public string runeicon
        {
            get
            {
                if (!isInit_runeicon) { isInit_runeicon = true; _runeicon = GetString("runeicon"); }
                return _runeicon;
            }
        }

        /// <summary> 提示  </summary>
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

        /// <summary> 符文角标  </summary>
        private bool isInit_cornermarker;
        private string _cornermarker;
        public string cornermarker
        {
            get
            {
                if (!isInit_cornermarker) { isInit_cornermarker = true; _cornermarker = GetString("cornermarker"); }
                return _cornermarker;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "runeid":
					return runeid;
				default:
					return null;
			}
		}
    }
}
