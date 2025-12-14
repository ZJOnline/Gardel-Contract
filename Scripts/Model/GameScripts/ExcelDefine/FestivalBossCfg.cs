using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FestivalBossCfg : ConfigBase
    {
        /// <summary> 属性Id * </summary>
        public int petid;
        /// <summary> 特效1  </summary>
        public List<string> effects;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "petid":
					return petid;
				default:
					return null;
			}
		}
    }
}
