using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetTransfer : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 转化的目标宠物Id  </summary>
        public int targetpetid;
        /// <summary> 转化概率  </summary>
        public int odds;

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
