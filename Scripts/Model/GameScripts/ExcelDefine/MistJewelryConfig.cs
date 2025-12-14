using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistJewelryConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 消耗体力  </summary>
        public int needstamina;
        /// <summary> 怪物预制件  </summary>
        public string monsterprefab;
        /// <summary> 怪物名称  </summary>
        public int monstername;
        /// <summary> 描述  </summary>
        public int monsterdesc;
        /// <summary> 挑战奖励  </summary>
        public List<List<int>> reward;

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
