using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TitleSytemConfig : ConfigBase
    {
        /// <summary> 段位 * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 标识背景图片  </summary>
        public string bg;
        /// <summary> 标识渐变上层颜色  </summary>
        public string topcolor;
        /// <summary> 标识渐变下层颜色  </summary>
        public string bottomcolor;
        /// <summary> 标识描边颜色  </summary>
        public string outlinecolor;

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
