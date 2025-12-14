using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneSuitProperties : ConfigBase
    {
        /// <summary> 套装ID * </summary>
        public int suitid;
        /// <summary> 套装名  </summary>
        public int suitname;
        /// <summary> 套装品质  </summary>
        public int suitrarity;
        /// <summary> 套装属性  </summary>
        public List<List<int>> suitproperties;
        /// <summary> buffID  </summary>
        public List<List<int>> buffid;
        /// <summary> 战力加成  </summary>
        public List<List<int>> fightadd;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "suitid":
					return suitid;
				default:
					return null;
			}
		}
    }
}
