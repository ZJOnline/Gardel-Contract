using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightEffect : ConfigBase
    {
        /// <summary> 战斗特效Id * </summary>
        public int id;
        /// <summary> 特效名称  </summary>
        public string name;
        /// <summary> 特效挂点  </summary>
        public int point;
        /// <summary> 特效持续时间  </summary>
        public float duration;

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
