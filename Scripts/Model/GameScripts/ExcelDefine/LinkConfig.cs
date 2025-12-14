using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class LinkConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 需要宠物  </summary>
        public List<int> needpet;
        /// <summary> 增加buff  </summary>
        public List<int> bufflist;
        /// <summary> 增加的固定战力  </summary>
        public List<int> fixfight;
        /// <summary> 等级战力系数  </summary>
        public List<int> lvlfightfactor;
        /// <summary> 描述  </summary>
        public int name;
        /// <summary> 背景图  </summary>
        public string bgicon;
        /// <summary> 人物图  </summary>
        public List<string> peticons;
        /// <summary> 人物位置  </summary>
        public List<List<float>> petpos;
        /// <summary> 缩略图  </summary>
        public string thumbnail;
        /// <summary> 解锁条件提示  </summary>
        public int unlocktip;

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
