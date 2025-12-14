using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MineGiftBaseCfg : ConfigBase
    {
        /// <summary> 配置id * </summary>
        public int cfgid;
        /// <summary> 生存时间  </summary>
        public int existtime;
        /// <summary> 效果持续时间  </summary>
        public int effecttime;
        /// <summary> 效果类型  </summary>
        public int effecttype;
        /// <summary> 图标资源  </summary>
        public string iconres;
        /// <summary> 效果名称  </summary>
        public int effectname;
        /// <summary> 效果描述  </summary>
        public int effectdes;
        /// <summary> 地图形象Prefab  </summary>
        public string mapprefab;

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
