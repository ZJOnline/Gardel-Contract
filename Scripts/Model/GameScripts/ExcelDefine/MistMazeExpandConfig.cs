using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistMazeExpandConfig : ConfigBase
    {
        /// <summary> ID * </summary>
        public int id;
        /// <summary> 层数  </summary>
        public int level;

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
