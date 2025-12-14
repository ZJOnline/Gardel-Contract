using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NewbeeConfig : ConfigBase
    {
        /// <summary> 引导步骤 * </summary>
        public int step;
        /// <summary> 是否是起头引导步骤  </summary>
        public bool isheadstep;
        /// <summary> 引导Prefab  </summary>
        public string prefabname;
        /// <summary> 引导步骤后置 -1表示已完结  </summary>
        public int nextstep;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "step":
					return step;
				default:
					return null;
			}
		}
    }
}
