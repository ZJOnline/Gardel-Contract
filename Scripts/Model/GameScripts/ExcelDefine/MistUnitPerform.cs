using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistUnitPerform : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 动作名  </summary>
        public string animationname;
        /// <summary> 动作播放时间  </summary>
        public float animationtime;
        /// <summary> 特效  </summary>
        public string effectname;
        /// <summary> 特效播放时间  </summary>
        public float effecttime;
        /// <summary> 特效持续时间  </summary>
        public float effectduration;
        /// <summary> 隐藏时间  </summary>
        public float hidetime;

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
