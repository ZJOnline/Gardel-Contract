using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightHudFont : ConfigBase
    {
        /// <summary> 图片名 * </summary>
        public string pic;
        /// <summary> 编码  </summary>
        public int code;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pic":
					return pic;
				default:
					return null;
			}
		}
    }
}
