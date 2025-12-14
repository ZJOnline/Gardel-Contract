using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetGemConfigLeve : ConfigBase
    {
        /// <summary> 宝石精炼等级 * </summary>
        public int lv;
        /// <summary> 精炼消耗  </summary>
        public List<List<int>> uplvconsume;
        /// <summary> 宝石出售  </summary>
        public List<List<int>> gemsale;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lv":
					return lv;
				default:
					return null;
			}
		}
    }
}
