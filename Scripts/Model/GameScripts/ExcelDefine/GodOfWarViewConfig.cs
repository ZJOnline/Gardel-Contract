using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GodOfWarViewConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 丰碑名  </summary>
        public int listname;
        /// <summary> 界面标题文本  </summary>
        public int titletext;
        /// <summary> 界面引用文本  </summary>
        public int quotetext;
        /// <summary> 界面说明文本  </summary>
        public int explanationtext;
        /// <summary> 分页标签  </summary>
        public List<int> pages;
        /// <summary> 信息模板  </summary>
        public int texttemplate;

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
