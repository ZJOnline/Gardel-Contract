using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistBox : ConfigBase
    {
        /// <summary> 宝箱奖励Id * </summary>
        public int rewardid;
        /// <summary> 宝箱名字  </summary>
        public int boxname;
        /// <summary> 宝箱地图资源  </summary>
        public string boxeffectprefab;
        /// <summary> 品质  </summary>
        public int qualitylevel;
        /// <summary> 小地图显示图片  </summary>
        public string miniicon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "rewardid":
					return rewardid;
				default:
					return null;
			}
		}
    }
}
