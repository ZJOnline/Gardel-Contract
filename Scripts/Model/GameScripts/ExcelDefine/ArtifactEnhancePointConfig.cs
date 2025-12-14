using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArtifactEnhancePointConfig : ConfigBase
    {
        /// <summary> 神器ID * </summary>
        public int key;
        /// <summary> 强化点ID  </summary>
        public int id;
        /// <summary> 强化点等级  </summary>
        public int level;
        /// <summary> 升级消耗  </summary>
        public List<int> upconsume;
        /// <summary> 提供属性  </summary>
        public List<List<int>> increaseproperty;
        /// <summary> 是否是天赋  </summary>
        public bool istalent;
        /// <summary> 强化所需玩家等级  </summary>
        public int needplayerlv;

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
