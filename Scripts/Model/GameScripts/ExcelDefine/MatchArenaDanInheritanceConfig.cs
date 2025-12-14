using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MatchArenaDanInheritanceConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int curdan;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "curdan":
					return curdan;
				default:
					return null;
			}
		}
    }
}
