using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetCollectLvCfg : ConfigBase
    {
        /// <summary> 图鉴等级 * </summary>
        public int lv;
        /// <summary> 下一级所需经验  </summary>
        public int upexp;
        /// <summary> 提供总属性  </summary>
        public List<List<int>> offerproperty;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lv":
					return lv;
				default:
					return null;
			}
		}
    }
}
