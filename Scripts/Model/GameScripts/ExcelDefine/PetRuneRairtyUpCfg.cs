using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneRairtyUpCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 符文种类  </summary>
        public int runekind;
        /// <summary> 升级前的符文品质  </summary>
        public int rairty;
        /// <summary> 升级消耗  </summary>
        public List<List<int>> consumes;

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
