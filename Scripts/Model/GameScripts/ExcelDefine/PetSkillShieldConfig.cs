using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillShieldConfig : ConfigBase
    {
        /// <summary> 技能护盾id * </summary>
        public int id;
        /// <summary> 护盾持续时间  </summary>
        public float duration;
        /// <summary> 护盾特效(FightEffect)  </summary>
        public int fxid;
        /// <summary> 护盾吸收伤害比例  </summary>
        public float reducerate;
        /// <summary> 转化成生命比例  </summary>
        public float converthprate;
        /// <summary> 护盾初始血量类型  </summary>
        public int inithptype;
        /// <summary> 护盾初始血量比例  </summary>
        public float inithprate;
        /// <summary> 护盾被打爆效果  </summary>
        public List<List<float>> brokeneffect;
        /// <summary> 护盾时间到效果  </summary>
        public List<List<float>> timeouteffect;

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
