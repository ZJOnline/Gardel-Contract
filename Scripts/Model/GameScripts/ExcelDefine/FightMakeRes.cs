using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightMakeRes : ConfigBase
    {
        /// <summary> 副本id * </summary>
        public int id;
        /// <summary> 显示  </summary>
        public string headicon;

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
