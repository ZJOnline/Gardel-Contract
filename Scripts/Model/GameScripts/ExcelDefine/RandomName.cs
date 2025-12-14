using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RandomName : ConfigBase
    {
        /// <summary> 位置 * </summary>
        public int pos;
        /// <summary> 客户端名字字符串ID  </summary>
        public List<int> clientnamestrid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pos":
					return pos;
				default:
					return null;
			}
		}
    }
}
