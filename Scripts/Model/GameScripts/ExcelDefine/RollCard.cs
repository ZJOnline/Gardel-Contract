using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RollCard : ConfigBase
    {
        /// <summary> 唯一标识 * </summary>
        public int id;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 卡池名字  </summary>
        public int name;
        /// <summary> 单抽消耗  </summary>
        public List<int> cost1;
        /// <summary> 十连消耗  </summary>
        public List<int> cost10;
        /// <summary> 单抽消耗2  </summary>
        public List<int> othercost1;
        /// <summary> 十连消耗2  </summary>
        public List<int> othercost10;
        /// <summary> 保底信息  </summary>
        public List<int> luckpool;
        /// <summary> 卡池展示的魔灵  </summary>
        public List<int> showmodel;
        /// <summary> 魔灵模型位置  </summary>
        public List<List<int>> modelposition;
        /// <summary> 卡池类型  </summary>
        public int enumcardpool;
        /// <summary> 概率信息  </summary>
        public List<List<int>> probabilitydesc;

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
