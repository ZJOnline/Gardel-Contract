using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightEnemyFix : ConfigBase
    {
        /// <summary> FightMakeId * </summary>
        public int id;
        /// <summary> 敌方阵容  </summary>
        public List<List<float>> enemy;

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
