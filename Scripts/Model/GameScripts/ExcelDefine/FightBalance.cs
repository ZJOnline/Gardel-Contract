using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightBalance : ConfigBase
    {
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 高战力/低战力  </summary>
        public float ratio;
        /// <summary> 高战力效果加成  </summary>
        public List<List<float>> ability;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
