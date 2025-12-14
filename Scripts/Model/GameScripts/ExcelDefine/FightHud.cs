using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightHud : ConfigBase
    {
        /// <summary> 飘字类型*10 + 飘字方类型 * </summary>
        public int type;
        /// <summary> 初始位置偏移  </summary>
        public float offsety;
        /// <summary> 文字组合样式  </summary>
        public int textstyle;
        /// <summary> 动画样式  </summary>
        public int animationstyle;
        /// <summary> 队列  </summary>
        public int queueindex;
        /// <summary> 文字  </summary>
        public string word;
        /// <summary> 文字英文版  </summary>
        public string worden;
        /// <summary> 文字繁体版  </summary>
        public string wordt;
        /// <summary> 符号  </summary>
        public string sign;
        /// <summary> 数字  </summary>
        public string value;
        /// <summary> 克制  </summary>
        public string restraint;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "type":
					return type;
				default:
					return null;
			}
		}
    }
}
