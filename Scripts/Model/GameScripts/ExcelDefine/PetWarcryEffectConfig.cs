using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetWarcryEffectConfig : ConfigBase
    {
        /// <summary> ID * </summary>
        public int skillid;
        /// <summary> 特效资源名  </summary>
        public string effectres;
        /// <summary> 特效速度  </summary>
        public float effectspeed;
        /// <summary> 动画名  </summary>
        public string animationname;
        /// <summary> 持续时间(s)  </summary>
        public float duration;
        /// <summary> 文字图片  </summary>
        public string wordimg;
        /// <summary> 文字图片X坐标  </summary>
        public float wordposx;
        /// <summary> 文字图片Y坐标  </summary>
        public float wordposy;
        /// <summary> 文字出现时间  </summary>
        public float wordappeartime;
        /// <summary> 文字持续时间  </summary>
        public float wordduration;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "skillid":
					return skillid;
				default:
					return null;
			}
		}
    }
}
