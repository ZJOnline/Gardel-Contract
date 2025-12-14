using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class SummonConfig : ConfigBase
    {
        /// <summary> 召唤物Id * </summary>
        public int id;
        /// <summary> Spine资源Id  </summary>
        public int spineid;
        /// <summary> 缩放比例  </summary>
        public float scale;
        /// <summary> 技能方案  </summary>
        public int skillcase;
        /// <summary> 技能列表  </summary>
        public List<int> skilllist;
        /// <summary> 属性方案  </summary>
        public int propertycase;
        /// <summary> 属性  </summary>
        public List<List<int>> inheritproperty;
        /// <summary> 位置方案  </summary>
        public int poscase;
        /// <summary> 位置参数  </summary>
        public List<float> posparam;
        /// <summary> 每个召唤者能召唤的同时存在最大数量  </summary>
        public int maxnum;
        /// <summary> 每个阵营能同时存在的最大数量  </summary>
        public int totalmaxnumbycamp;
        /// <summary> 随召唤者一起死亡  </summary>
        public int followownerdeath;
        /// <summary> 出生配置  </summary>
        public int bornid;
        /// <summary> 死亡配置  </summary>
        public int deathid;
        /// <summary> 是否可移动  </summary>
        public int canpath;
        /// <summary> 是否可被技能选中  </summary>
        public int isselectable;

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
