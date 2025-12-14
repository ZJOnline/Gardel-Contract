using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NewBeeGiftCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 标题  </summary>
        public string titleicon;
        /// <summary> 购买消耗  </summary>
        public List<int> consume;
        /// <summary> 奖励  </summary>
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
