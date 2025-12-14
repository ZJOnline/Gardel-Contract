using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistUnitTypeConfig : ConfigBase
    {
        /// <summary> 迷雾森林单位枚举 * </summary>
        public int unittype;
        /// <summary> 单位名称  </summary>
        public int unitname;
        /// <summary> 品质  </summary>
        public int unitquality;
        /// <summary> 自动气泡Id  </summary>
        public int mistunitwordid;
        /// <summary> 是否显示名字板  </summary>
        public bool usenameplate;
        /// <summary> 是否有触碰逻辑  </summary>
        public bool canbetouched;
        /// <summary> 站立不动时才触发Touch事件  </summary>
        public bool isstandtouch;
        /// <summary> 是否可移动  </summary>
        public bool ismovable;
        /// <summary> 头顶是否显示消耗体力  </summary>
        public bool isshowstamina;
        /// <summary> 小地图icon  </summary>
        public string minimapicon;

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
