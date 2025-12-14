using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetBagConfig : ConfigBase
    {
        /// <summary> 当前扩充次数 * </summary>
        public int enlargetime;
        /// <summary> 宠物背包扩充消耗道具  </summary>
        public List<int> petbagconsume;
        /// <summary> 道具背包单次扩充数量  </summary>
        public int petbagenlarge;
        /// <summary> 符文背包扩充消耗道具  </summary>
        public List<int> petrunebagconsume;
        /// <summary> 符文背包单次扩充数量  </summary>
        public int petrunebagenlarge;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "enlargetime":
					return enlargetime;
				default:
					return null;
			}
		}
    }
}
