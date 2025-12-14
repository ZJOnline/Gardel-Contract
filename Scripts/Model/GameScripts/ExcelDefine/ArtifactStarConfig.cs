using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArtifactStarConfig : ConfigBase
    {
        /// <summary> 神器星级配置ID * </summary>
        public int key;
        /// <summary> 升星消耗  </summary>
        public List<int> upconsume;
        /// <summary> 提供属性  </summary>
        public List<List<int>> increaseproperty;
        /// <summary> 星级技能描述(总览)  </summary>
        public int skill_desc_total;
        /// <summary> 星级技能描述(分级)  </summary>
        public int skill_desc_lvl;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
