using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RewardTypeConfig : ConfigBase
    {
        /// <summary> RewardTypeEnum * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary>   </summary>
        public string icon;
        /// <summary> 配置“TipConfig”里的id  </summary>
        public string tipid;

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
