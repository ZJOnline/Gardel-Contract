using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneBlessRateCfg : ConfigBase
    {
        /// <summary> 祝福评级率 * </summary>
        public int lvl;
        /// <summary> 评级tag（文字表的id）  </summary>
        public int tag;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lvl":
					return lvl;
				default:
					return null;
			}
		}
    }
}
