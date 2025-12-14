using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FarmMineAward : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 矿类型  </summary>
        public int minetype;
        /// <summary> 品质  </summary>
        public int quality;
        /// <summary> 产出道具  </summary>
        public List<int> reward;
        /// <summary> 产量/每小时  </summary>
        public float rewardvue;
        /// <summary> 宠物ID  </summary>
        public int petid;
        /// <summary> 宠物加成万分比  </summary>
        public int petadd;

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
