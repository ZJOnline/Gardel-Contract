using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaCpDifficultyConfig : ConfigBase
    {
        /// <summary> 难度等级 * </summary>
        public int lvl;
        /// <summary> 图片资源  </summary>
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
