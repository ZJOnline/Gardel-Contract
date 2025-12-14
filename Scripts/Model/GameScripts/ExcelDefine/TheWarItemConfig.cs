using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarItemConfig : ConfigBase
    {
        /// <summary> 道具Id * </summary>
        public int itemid;
        /// <summary> 道具装备位置  </summary>
        public int posdefine;
        /// <summary> 道具职业限定  </summary>
        public int prodefine;
        /// <summary> 道具品质  </summary>
        public int quality;
        /// <summary> 合成配方  </summary>
        public List<List<int>> composite;
        /// <summary> 装备价值  </summary>
        public int price;
        /// <summary> 图标资源  </summary>
        public string icon;
        /// <summary> 装备名字  </summary>
        public int name;
        /// <summary> 战斗Buff 附加ID  </summary>
        public int buffid;
        /// <summary> 装备描述  </summary>
        public int describ;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "itemid":
					return itemid;
				default:
					return null;
			}
		}
    }
}
