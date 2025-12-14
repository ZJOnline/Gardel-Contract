using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarDropItemConfig : ConfigBase
    {
        /// <summary> 道具掉落组id * </summary>
        public int id;
        /// <summary> 掉落池描述  </summary>
        public int dropdescrib;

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
