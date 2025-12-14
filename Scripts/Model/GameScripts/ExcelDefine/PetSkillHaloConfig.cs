using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillHaloConfig : ConfigBase
    {
        /// <summary> 技能光环id * </summary>
        public int id;
        /// <summary> 光环类型  </summary>
        public int type;
        /// <summary> 目标对象  </summary>
        public int campmask;
        /// <summary> 目标条件  </summary>
        public List<List<int>> targetcondition;
        /// <summary> 范围  </summary>
        public float range;
        /// <summary>
        ///最大目标数量,0为无限制
        ///（只对光环类型0生效）
        /// </summary>
        public int maxtargetnum;
        /// <summary> 效果  </summary>
        public List<List<float>> skilleffect;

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
