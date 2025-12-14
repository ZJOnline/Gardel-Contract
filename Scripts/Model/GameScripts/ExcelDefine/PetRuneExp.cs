using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneExp : ConfigBase
    {
        /// <summary> 等级  </summary>
        public int runelvl;
        /// <summary> 符文部位  </summary>
        public int runetype;
        /// <summary> 下级需求经验  </summary>
        public int nextlvlexp;
        /// <summary> 累计经验  </summary>
        public int accumexp;
        /// <summary> 新增词条  </summary>
        public int newproperties;
        /// <summary> 稀有度  </summary>
        public int rarity;
        /// <summary> 符文对应基础属性  </summary>
        public List<List<int>> baseproperties;
        /// <summary> 符文副属性  </summary>
        public List<List<int>> exbaseproperties;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
