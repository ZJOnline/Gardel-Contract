using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistCommonBox : ConfigBase
    {
        /// <summary> 序号（ImageId） * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 名字色值  </summary>
        public string namecolor;
        /// <summary> 宝箱预制件名字  </summary>
        public string prefabname;
        /// <summary> 复活倒计时特效（底）  </summary>
        public string reborncdbottomeffect;
        /// <summary> 复活倒计时特效（顶）  </summary>
        public string reborncdtopeffect;
        /// <summary> 地图上的小图标  </summary>
        public string miniicon;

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
