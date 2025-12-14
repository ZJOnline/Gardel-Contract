using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetEvolveCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 下一级消耗  </summary>
        public List<List<int>> upconsume;
        /// <summary> 增加战力  </summary>
        public int addability;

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
