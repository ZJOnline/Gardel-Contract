using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StringResRandom : ConfigBase
    {
        /// <summary> 随机组ID * </summary>
        public int groupid;
        /// <summary> 随机字符串ID集合  </summary>
        public List<int> randomstring;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "groupid":
					return groupid;
				default:
					return null;
			}
		}
    }
}
