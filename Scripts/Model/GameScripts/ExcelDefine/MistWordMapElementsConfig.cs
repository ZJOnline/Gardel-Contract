using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistWordMapElementsConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 物品名称  </summary>
        public int name;
        /// <summary> 物品品质  </summary>
        public int quality;
        /// <summary> 资源名称  </summary>
        public string icon;
        /// <summary> 物品描述  </summary>
        public int desc_tips;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
