using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrazyDuelDan : ConfigBase
    {
        /// <summary> dan * </summary>
        public int dan;
        /// <summary> buff库  </summary>
        public List<int> buffpool;
        /// <summary> buff数  </summary>
        public int buffnum;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "dan":
					return dan;
				default:
					return null;
			}
		}
    }
}
