using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MineGiftBaseCfg : HotfixConfigBase
    {
        /// <summary> 配置id * </summary>
        private bool isInit_cfgid;
        private int _cfgid;
        public int cfgid
        {
            get
            {
                if (!isInit_cfgid) { isInit_cfgid = true; _cfgid = GetInt("cfgid"); }
                return _cfgid;
            }
        }

        /// <summary> 生存时间  </summary>
        private bool isInit_existtime;
        private int _existtime;
        public int existtime
        {
            get
            {
                if (!isInit_existtime) { isInit_existtime = true; _existtime = GetInt("existtime"); }
                return _existtime;
            }
        }

        /// <summary> 效果持续时间  </summary>
        private bool isInit_effecttime;
        private int _effecttime;
        public int effecttime
        {
            get
            {
                if (!isInit_effecttime) { isInit_effecttime = true; _effecttime = GetInt("effecttime"); }
                return _effecttime;
            }
        }

        /// <summary> 效果类型  </summary>
        private bool isInit_effecttype;
        private int _effecttype;
        public int effecttype
        {
            get
            {
                if (!isInit_effecttype) { isInit_effecttype = true; _effecttype = GetInt("effecttype"); }
                return _effecttype;
            }
        }

        /// <summary> 图标资源  </summary>
        private bool isInit_iconres;
        private string _iconres;
        public string iconres
        {
            get
            {
                if (!isInit_iconres) { isInit_iconres = true; _iconres = GetString("iconres"); }
                return _iconres;
            }
        }

        /// <summary> 效果名称  </summary>
        private bool isInit_effectname;
        private int _effectname;
        public int effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetInt("effectname"); }
                return _effectname;
            }
        }

        /// <summary> 效果描述  </summary>
        private bool isInit_effectdes;
        private int _effectdes;
        public int effectdes
        {
            get
            {
                if (!isInit_effectdes) { isInit_effectdes = true; _effectdes = GetInt("effectdes"); }
                return _effectdes;
            }
        }

        /// <summary> 地图形象Prefab  </summary>
        private bool isInit_mapprefab;
        private string _mapprefab;
        public string mapprefab
        {
            get
            {
                if (!isInit_mapprefab) { isInit_mapprefab = true; _mapprefab = GetString("mapprefab"); }
                return _mapprefab;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "cfgid":
					return cfgid;
				default:
					return null;
			}
		}
    }
}
