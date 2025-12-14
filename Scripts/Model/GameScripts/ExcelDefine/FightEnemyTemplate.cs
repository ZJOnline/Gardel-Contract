using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightEnemyTemplate : ConfigBase
    {
        /// <summary> 模板Id * </summary>
        public int id;
        /// <summary> 时间  </summary>
        public List<float> time;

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
