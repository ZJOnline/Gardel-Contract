using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetLvlGroupUpConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 攻防血成长系数  </summary>
        public List<List<int>> factor;
        /// <summary> 怪物攻防血成长系数  </summary>
        public List<List<int>> monsterfactor;
        /// <summary> 其他属性成长系数  </summary>
        public List<List<int>> otherfactors;
        /// <summary> 怪物其他属性成长系数  </summary>
        public List<List<int>> monsterotherfactors;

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
