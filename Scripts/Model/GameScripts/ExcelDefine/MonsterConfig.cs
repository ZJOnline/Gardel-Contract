using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MonsterConfig : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 对应宠物配置  </summary>
        public int petcfgid;
        /// <summary> 属性  </summary>
        public List<List<int>> properties;
        /// <summary> 技能  </summary>
        public List<int> skill;
        /// <summary> Buff  </summary>
        public List<int> buff;
        /// <summary> 比例  </summary>
        public float scale;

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
