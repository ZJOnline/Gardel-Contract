using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistDynamicBtn : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 按钮文字  </summary>
        public int btnword;
        /// <summary> 按钮图片名  </summary>
        public string btnimg;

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
