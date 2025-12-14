using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TargetRes : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 功能名称  </summary>
        public int functionname;
        /// <summary> 功能图片  </summary>
        public string res;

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
