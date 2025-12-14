using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarGridStationConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 组号(用于编辑器指定驻扎配置)  </summary>
        public int group;
        /// <summary> 品质  </summary>
        public int quality;
        /// <summary> 远征币加成千分比  </summary>
        public int wargoldplus;
        /// <summary> 圣水加成千分比  </summary>
        public int holywaterplus;
        /// <summary> 开门资源加成千分比  </summary>
        public int dpplus;
        /// <summary> 种族Buff千分比文本参数  </summary>
        public List<List<int>> racebuffplusparam;
        /// <summary> Buff描述文本  </summary>
        public int buffdescrib;
        /// <summary> Buff千分比文本参数  </summary>
        public int buffplusparam;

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
