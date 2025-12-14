using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightEffectSkin : ConfigBase
    {
        /// <summary> 特效名 * </summary>
        public string effectname;
        /// <summary> 特效皮肤后缀  </summary>
        public List<int> postfix;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "effectname":
					return effectname;
				default:
					return null;
			}
		}
    }
}
