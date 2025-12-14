using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetBornConfig : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 出生状态持续时间  </summary>
        public float outtime;
        /// <summary> 出生动作  </summary>
        public string actionname;
        /// <summary> 出生特效Id（一定要配特效时间)  </summary>
        public int fxid;
        /// <summary> 生存时间  </summary>
        public float lifetime;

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
