using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetTypeCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int pettype;
        /// <summary> 属性背景预制  </summary>
        public string propertybgprefab;
        /// <summary> 预览背景展示  </summary>
        public string viewbgprefab;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pettype":
					return pettype;
				default:
					return null;
			}
		}
    }
}
