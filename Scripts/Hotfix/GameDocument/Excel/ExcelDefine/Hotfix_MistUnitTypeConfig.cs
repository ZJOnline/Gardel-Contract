using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistUnitTypeConfig : HotfixConfigBase
    {
        /// <summary> 迷雾森林单位枚举 * </summary>
        private bool isInit_unittype;
        private int _unittype;
        public int unittype
        {
            get
            {
                if (!isInit_unittype) { isInit_unittype = true; _unittype = GetInt("unittype"); }
                return _unittype;
            }
        }

        /// <summary> 单位名称  </summary>
        private bool isInit_unitname;
        private int _unitname;
        public int unitname
        {
            get
            {
                if (!isInit_unitname) { isInit_unitname = true; _unitname = GetInt("unitname"); }
                return _unitname;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_unitquality;
        private int _unitquality;
        public int unitquality
        {
            get
            {
                if (!isInit_unitquality) { isInit_unitquality = true; _unitquality = GetInt("unitquality"); }
                return _unitquality;
            }
        }

        /// <summary> 自动气泡Id  </summary>
        private bool isInit_mistunitwordid;
        private int _mistunitwordid;
        public int mistunitwordid
        {
            get
            {
                if (!isInit_mistunitwordid) { isInit_mistunitwordid = true; _mistunitwordid = GetInt("mistunitwordid"); }
                return _mistunitwordid;
            }
        }

        /// <summary> 是否显示名字板  </summary>
        private bool isInit_usenameplate;
        private bool _usenameplate;
        public bool usenameplate
        {
            get
            {
                if (!isInit_usenameplate) { isInit_usenameplate = true; _usenameplate = GetBool("usenameplate"); }
                return _usenameplate;
            }
        }

        /// <summary> 是否有触碰逻辑  </summary>
        private bool isInit_canbetouched;
        private bool _canbetouched;
        public bool canbetouched
        {
            get
            {
                if (!isInit_canbetouched) { isInit_canbetouched = true; _canbetouched = GetBool("canbetouched"); }
                return _canbetouched;
            }
        }

        /// <summary> 站立不动时才触发Touch事件  </summary>
        private bool isInit_isstandtouch;
        private bool _isstandtouch;
        public bool isstandtouch
        {
            get
            {
                if (!isInit_isstandtouch) { isInit_isstandtouch = true; _isstandtouch = GetBool("isstandtouch"); }
                return _isstandtouch;
            }
        }

        /// <summary> 是否可移动  </summary>
        private bool isInit_ismovable;
        private bool _ismovable;
        public bool ismovable
        {
            get
            {
                if (!isInit_ismovable) { isInit_ismovable = true; _ismovable = GetBool("ismovable"); }
                return _ismovable;
            }
        }

        /// <summary> 头顶是否显示消耗体力  </summary>
        private bool isInit_isshowstamina;
        private bool _isshowstamina;
        public bool isshowstamina
        {
            get
            {
                if (!isInit_isshowstamina) { isInit_isshowstamina = true; _isshowstamina = GetBool("isshowstamina"); }
                return _isshowstamina;
            }
        }

        /// <summary> 小地图icon  </summary>
        private bool isInit_minimapicon;
        private string _minimapicon;
        public string minimapicon
        {
            get
            {
                if (!isInit_minimapicon) { isInit_minimapicon = true; _minimapicon = GetString("minimapicon"); }
                return _minimapicon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "unittype":
					return unittype;
				default:
					return null;
			}
		}
    }
}
