using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NewTitleSytemConfig : ConfigBase
    {
        /// <summary> 称号id * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 小预制  </summary>
        public string samllprefab;
        /// <summary> 大预制  </summary>
        public string bigprefab;
        /// <summary> item图标  </summary>
        public string itemicon;
        /// <summary> 增加的属性  </summary>
        public List<List<int>> addproperty;
        /// <summary> 限时时长(单位秒)  </summary>
        public int limittime;
        /// <summary> 描述  </summary>
        public int tip;
        /// <summary> 来源提示  </summary>
        public int sourcetip;
        /// <summary> 品质  </summary>
        public int quality;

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
