using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneBlessCfg : ConfigBase
    {
        /// <summary> 祝福总评级 * </summary>
        public int lvl;
        /// <summary> 评级tag（文字表的id）  </summary>
        public int tag;
        /// <summary> 评级图标  </summary>
        public string icon;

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
