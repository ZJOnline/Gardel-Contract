using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightMapConfig : ConfigBase
    {
        /// <summary> 战斗地图Id * </summary>
        public int id;
        /// <summary> 己方基地Id  </summary>
        public int selfbasementid;
        /// <summary> 敌方基地Id  </summary>
        public int enemybasementid;
        /// <summary> 背景音乐  </summary>
        public int audioid;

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
