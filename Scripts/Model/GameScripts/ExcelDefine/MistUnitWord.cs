using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistUnitWord : ConfigBase
    {
        /// <summary> 气泡组Id * </summary>
        public int id;
        /// <summary> 气泡文字Id  </summary>
        public List<int> words;
        /// <summary> 持续时间  </summary>
        public float duration;
        /// <summary> 间隔时间  </summary>
        public float interval;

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
