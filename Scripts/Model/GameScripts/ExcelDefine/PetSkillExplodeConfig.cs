using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSkillExplodeConfig : ConfigBase
    {
        /// <summary> 技能爆炸id * </summary>
        public int id;
        /// <summary> 目标阵营  </summary>
        public int camp;
        /// <summary> 半径  </summary>
        public float radius;
        /// <summary> 是否命中爆炸中心目标  </summary>
        public bool ishitcentertarget;
        /// <summary> 是忽略基地  </summary>
        public bool isignorbasement;
        /// <summary> 技能效果  </summary>
        public List<List<float>> skilleffect;
        /// <summary> 特效Id(FightEffect配置)  </summary>
        public int fxid;
        /// <summary> 受击特效  </summary>
        public int hitfxid;
        /// <summary> 音效Id  </summary>
        public int audioid;
        /// <summary> 额外参数  </summary>
        public List<float> extendparam;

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
