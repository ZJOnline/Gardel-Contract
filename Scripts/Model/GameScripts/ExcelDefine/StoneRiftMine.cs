using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftMine : ConfigBase
    {
        /// <summary> 矿id * </summary>
        public int id;
        /// <summary> 矿类型(1:普通矿2：高级矿)  </summary>
        public int type;
        /// <summary> 单位时间产出  </summary>
        public List<List<int>> output;
        /// <summary> 解锁条件  </summary>
        public int unlockcondition;
        /// <summary> 解锁条件文字配置  </summary>
        public int unlockdesc;
        /// <summary> 矿显示资源  </summary>
        public string resname;
        /// <summary> 矿名字  </summary>
        public int name;
        /// <summary> 解锁消耗  </summary>
        public List<int> unlockconsume;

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
