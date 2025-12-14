using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PlotAffect : ConfigBase
    {
        /// <summary> NodeId * </summary>
        public int id;
        /// <summary>  影响node的剧情id  </summary>
        public int plotid;
        /// <summary> 新NodeId  </summary>
        public int newnodeid;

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
