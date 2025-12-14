using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneKindCfg : ConfigBase
    {
        /// <summary> 符文种类 * </summary>
        public int runekind;
        /// <summary> 符文套装id  </summary>
        public List<int> suitids;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "runekind":
					return runekind;
				default:
					return null;
			}
		}
    }
}
