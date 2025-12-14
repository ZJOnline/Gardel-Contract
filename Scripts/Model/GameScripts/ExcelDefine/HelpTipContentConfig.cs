using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class HelpTipContentConfig : ConfigBase
    {
        /// <summary> 唯一标识 * </summary>
        public int id;
        /// <summary> 元素分级（类型）  </summary>
        public int level;
        /// <summary> 图片名  </summary>
        public string pictureid;
        /// <summary> 图片大小  </summary>
        public List<int> picturesize;
        /// <summary> 字体大小  </summary>
        public int fontsize;
        /// <summary> 元素内行间距  </summary>
        public float fontinlinespacing;
        /// <summary> 元素间行间距  </summary>
        public int rowspacint;
        /// <summary> 是否有前缀icon  </summary>
        public int prefix;
        /// <summary> 文本ID  </summary>
        public int textcontent;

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
