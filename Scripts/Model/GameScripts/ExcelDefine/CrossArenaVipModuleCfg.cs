using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaVipModuleCfg : ConfigBase
    {
        /// <summary> 特权模块id  </summary>
        public int id;
        /// <summary> 特权等级  </summary>
        public int viplvl;
        /// <summary> 特权图标  </summary>
        public string icon;
        /// <summary> 特权模板名字  </summary>
        public int modulename;
        /// <summary> 描述  </summary>
        public int desc;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
