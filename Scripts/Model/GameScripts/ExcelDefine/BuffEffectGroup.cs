using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuffEffectGroup : ConfigBase
    {
        /// <summary> 唯一标识 * </summary>
        public int id;
        /// <summary> 特效名  </summary>
        public string effectname;
        /// <summary> 特效挂点  </summary>
        public int effectpoint;
        /// <summary> 是否是多层特效  </summary>
        public bool isseries;
        /// <summary> 多层特效时，最顶层是否有特效  </summary>
        public bool hasmaxstackeffect;
        /// <summary> 材质效果  </summary>
        public int style;
        /// <summary> 特效组  </summary>
        public int group;
        /// <summary> 特效优先级  </summary>
        public int priority;
        /// <summary> 战斗通用飘字  </summary>
        public int fighthud;
        /// <summary> 链状特效  </summary>
        public string lineeffectname;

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
