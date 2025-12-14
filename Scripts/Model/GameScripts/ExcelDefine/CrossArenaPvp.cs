using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaPvp : ConfigBase
    {
        /// <summary> 唯一标识,不要去改 * </summary>
        public int id;
        /// <summary> 彩头  </summary>
        public List<List<int>> consume;
        /// <summary> 战力区间(按照玩家战力的百分比分子,左为最小,右为最大)  </summary>
        public List<int> powerlimit;
        /// <summary> 等级区间(按照玩家等级的百分比分子,左为最小,右为最大)  </summary>
        public List<int> levellimit;
        /// <summary> 最大禁用宠物限制数量  </summary>
        public int blackpetnum;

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
