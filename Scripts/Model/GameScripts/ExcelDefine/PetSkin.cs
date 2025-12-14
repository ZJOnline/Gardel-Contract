using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkin : ConfigBase
    {
        /// <summary> 标识 * </summary>
        public int key;
        /// <summary> 宠物模型Id  </summary>
        public int spineid;
        /// <summary> 显示头像  </summary>
        public string headicon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
