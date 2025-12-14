using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneUpConsume : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int key;
        /// <summary> 符文id  </summary>
        public int runeid;
        /// <summary> 符文等级  </summary>
        public int runelvl;
        /// <summary> 升级消耗  </summary>
        public List<int> consume;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
