using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightMakeBuff : ConfigBase
    {
        /// <summary> FightMakeId(注意，只可用于PVE) * </summary>
        public int id;
        /// <summary> 己方Buff  </summary>
        public List<int> selfbuffs;
        /// <summary> 敌方Buff  </summary>
        public List<int> enemybuffs;
        /// <summary> 描述  </summary>
        public int desc;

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
