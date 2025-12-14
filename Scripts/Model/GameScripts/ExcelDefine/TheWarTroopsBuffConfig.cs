using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarTroopsBuffConfig : ConfigBase
    {
        /// <summary> 加成组序号  </summary>
        public int group;
        /// <summary> 宠物品质  </summary>
        public int petquality;
        /// <summary> 公共buff  </summary>
        public int commonbuff;
        /// <summary> 种族buff  </summary>
        public List<List<int>> racebufflist;
        /// <summary> 远征比产出加成千分比  </summary>
        public int wargoldplus;
        /// <summary> 圣水产出加成千分比  </summary>
        public int holywaterplus;
        /// <summary> 开门资源产出加成千分比  </summary>
        public int dpplus;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
