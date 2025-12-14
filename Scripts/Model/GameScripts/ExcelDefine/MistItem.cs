using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistItem : ConfigBase
    {
        /// <summary> 道具ID * </summary>
        public int itemid;
        /// <summary> 道具品质  </summary>
        public int quality;
        /// <summary> 道具特效资源  </summary>
        public string effectname;
        /// <summary> 道具图标资源  </summary>
        public string iconres;
        /// <summary> 道具名称  </summary>
        public int itemname;
        /// <summary> 道具描述  </summary>
        public int itemdes;
        /// <summary> 道具价格  </summary>
        public List<int> itemprice;
        /// <summary> 是否可在商店购买  </summary>
        public bool isshopitem;
        /// <summary> 使用道具成功时播放音效  </summary>
        public int usingsound;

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
