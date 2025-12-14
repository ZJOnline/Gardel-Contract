using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class UISetting : ConfigBase
    {
        /// <summary> UI类名 * </summary>
        public string uiname;
        /// <summary> 是否是常驻UI  </summary>
        public bool permanentui;
        /// <summary> 在Loading时不会被强制关闭  </summary>
        public bool exempthidewhenloading;
        /// <summary>
        ///登录后预加载等级
        ///0-不加载
        ///1-加载依赖AssetBundle
        ///2-实例化并执行初始化逻辑
        /// </summary>
        public int preloadlevel;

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
