using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_UISetting : HotfixConfigBase
    {
        /// <summary> UI类名 * </summary>
        private bool isInit_uiname;
        private string _uiname;
        public string uiname
        {
            get
            {
                if (!isInit_uiname) { isInit_uiname = true; _uiname = GetString("uiname"); }
                return _uiname;
            }
        }

        /// <summary> 是否是常驻UI  </summary>
        private bool isInit_permanentui;
        private bool _permanentui;
        public bool permanentui
        {
            get
            {
                if (!isInit_permanentui) { isInit_permanentui = true; _permanentui = GetBool("permanentui"); }
                return _permanentui;
            }
        }

        /// <summary> 在Loading时不会被强制关闭  </summary>
        private bool isInit_exempthidewhenloading;
        private bool _exempthidewhenloading;
        public bool exempthidewhenloading
        {
            get
            {
                if (!isInit_exempthidewhenloading) { isInit_exempthidewhenloading = true; _exempthidewhenloading = GetBool("exempthidewhenloading"); }
                return _exempthidewhenloading;
            }
        }

        /// <summary>
        ///登录后预加载等级
        ///0-不加载
        ///1-加载依赖AssetBundle
        ///2-实例化并执行初始化逻辑
        /// </summary>
        private bool isInit_preloadlevel;
        private int _preloadlevel;
        public int preloadlevel
        {
            get
            {
                if (!isInit_preloadlevel) { isInit_preloadlevel = true; _preloadlevel = GetInt("preloadlevel"); }
                return _preloadlevel;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "uiname":
					return uiname;
				default:
					return null;
			}
		}
    }
}
