using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillTriggerConfig : ConfigBase
    {
        /// <summary> 技能触发器id * </summary>
        public int id;
        /// <summary> 触发概率  </summary>
        public int odds;
        /// <summary> 最大触发次数  </summary>
        public int maxtimes;
        /// <summary> 触发冷却  </summary>
        public float cd;
        /// <summary> 触发条件  </summary>
        public List<int> condition;
        /// <summary> 触发效果类型  </summary>
        public int triggertype;
        /// <summary> 触发效果参数  </summary>
        public List<List<float>> triggerparam;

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
