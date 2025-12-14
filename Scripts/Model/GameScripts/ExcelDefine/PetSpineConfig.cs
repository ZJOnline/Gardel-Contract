using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetSpineConfig : ConfigBase
    {
        /// <summary> Spine资源名 * </summary>
        public int id;
        /// <summary> 特效  </summary>
        public List<string> effects;
        /// <summary> 特效皮肤Id  </summary>
        public int effectskinid;
        /// <summary> UI中偏移  </summary>
        public List<float> uioffset;
        /// <summary> UI中缩放比例  </summary>
        public float uiscale;
        /// <summary> 战斗场景缩放比例  </summary>
        public float scenescale;
        /// <summary> 特效缩放比例  </summary>
        public float effectscale;
        /// <summary> 宠物范围半径  </summary>
        public float rangeradias;
        /// <summary> 宠物受击点高度  </summary>
        public float hitpos;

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
