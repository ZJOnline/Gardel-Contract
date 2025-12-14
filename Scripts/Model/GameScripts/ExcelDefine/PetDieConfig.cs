using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetDieConfig : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 消失时间  </summary>
        public float outtime;
        /// <summary> 死亡动作  </summary>
        public string actionname;
        /// <summary> 死亡特效Id（一定要配特效时间)  </summary>
        public int fxid;
        /// <summary> 材质效果  </summary>
        public int mattype;
        /// <summary> 材质开始变化时间  </summary>
        public float matbegintime;
        /// <summary> 材质变化时长  </summary>
        public float matduration;
        /// <summary> 死亡技能ID  </summary>
        public int skillid;
        /// <summary> 技能持续时间  </summary>
        public float skillduration;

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
