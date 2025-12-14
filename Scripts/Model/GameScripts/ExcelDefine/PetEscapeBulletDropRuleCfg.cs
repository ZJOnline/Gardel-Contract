using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetEscapeBulletDropRuleCfg : ConfigBase
    {
        /// <summary> 点位id * </summary>
        public int id;
        /// <summary> 权重  </summary>
        public List<List<int>> dropweight;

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
