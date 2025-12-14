using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneProperties : ConfigBase
    {
        /// <summary> 符文id * </summary>
        public int runeid;
        /// <summary> 套装中文名  </summary>
        public int runename;
        /// <summary> 中文  </summary>
        public string severname;
        /// <summary> 稀有度  </summary>
        public int runerarity;
        /// <summary> 装备位置  </summary>
        public int runetype;
        /// <summary> 基础属性  </summary>
        public List<List<int>> baseproperties;
        /// <summary> 生成时获得随机附加属性条数{最小，最大}  </summary>
        public List<int> expropertiesrange;
        /// <summary> 附加属性  </summary>
        public List<List<int>> exproperties;
        /// <summary> 所属套装  </summary>
        public int runesuit;
        /// <summary> 资源图标  </summary>
        public string runeicon;
        /// <summary> 提示  </summary>
        public int desc;
        /// <summary> 符文角标  </summary>
        public string cornermarker;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "runeid":
					return runeid;
				default:
					return null;
			}
		}
    }
}
